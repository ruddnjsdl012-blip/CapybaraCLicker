using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CitrusFarm.Domain;
using CitrusFarm.Infrastructure;
using Cysharp.Threading.Tasks;
using NUnit.Framework;

namespace CitrusFarm.Tests
{
    // 서버 없이 재시도, 토큰 갱신, 저장 충돌 처리를 확인하는 테스트.
    public class ApiClientTests
    {
        private const string SessionJson = "{\"email\":\"a@b.com\",\"access_token\":\"new\",\"refresh_token\":\"r2\",\"expires_in\":3600}";
        private const string OkJson = "{\"status\":\"ok\"}";

        private FakeTransport _transport;
        private AuthSession _session;
        private List<double> _delays;
        private ApiClient _client;

        [SetUp]
        public void SetUp()
        {
            // 기다리지 않고 기다릴 시간만 적어 두는 클라이언트를 만든다.
            _transport = new FakeTransport();
            _session = new AuthSession();
            _session.Start("a@b.com", "old", "r1");
            _delays = new List<double>();
            var retryPolicy = new RetryPolicy(new FixedRandom(0), 3, (time, token) =>
            {
                _delays.Add(time.TotalSeconds);
                return UniTask.CompletedTask;
            });
            _client = new ApiClient(_transport, _session, retryPolicy);
        }

        [Test]
        public void Get_RetriesTemporaryFailureWithGrowingDelay()
        {
            _transport.Enqueue(0, "");
            _transport.Enqueue(503, "");
            _transport.Enqueue(200, OkJson);

            Result<HealthDto> result = Run(_client.GetAsync<HealthDto>("/x", CancellationToken.None));

            Assert.That(result.IsSuccess, Is.True);
            Assert.That(_delays, Is.EqualTo(new[] { 0.5, 1.0 }));
        }

        [Test]
        public void Get_GivesUpAfterThreeAttempts()
        {
            Result<HealthDto> result = Run(_client.GetAsync<HealthDto>("/x", CancellationToken.None));

            Assert.That(result.Reason, Is.EqualTo(FailReason.Network));
            Assert.That(_transport.Calls, Has.Count.EqualTo(3));
        }

        [Test]
        public void Post_WithoutRetryIsSentOnce()
        {
            Run(_client.PostAsync<HealthDto>("/x", new RewardBody("a"), false, CancellationToken.None));
            Assert.That(_transport.Calls, Has.Count.EqualTo(1));
        }

        [Test]
        public void ExpiredToken_IsRefreshedAndRequestIsSentAgain()
        {
            _transport.Enqueue(401, "{\"code\":\"unauthorized\",\"message\":\"\"}");
            _transport.Enqueue(200, SessionJson);
            _transport.Enqueue(200, OkJson);

            Result<HealthDto> result = Run(_client.GetAsync<HealthDto>("/x", CancellationToken.None));

            Assert.That(result.IsSuccess, Is.True);
            Assert.That(_transport.Calls.Select(call => call.Path), Is.EqualTo(new[] { "/x", "/citrus/auth/refresh", "/x" }));
            Assert.That(_transport.Calls[1].Body, Is.EqualTo("{\"refresh_token\":\"r1\"}"));
            Assert.That(_transport.Calls[2].AccessToken, Is.EqualTo("new"));
        }

        [Test]
        public void ExpiredRefreshToken_EndsAsUnauthorized()
        {
            _transport.Enqueue(401, "{\"code\":\"unauthorized\",\"message\":\"\"}");
            _transport.Enqueue(401, "{\"code\":\"unauthorized\",\"message\":\"\"}");

            Result<HealthDto> result = Run(_client.GetAsync<HealthDto>("/x", CancellationToken.None));

            Assert.That(result.Reason, Is.EqualTo(FailReason.Unauthorized));
            Assert.That(_transport.Calls, Has.Count.EqualTo(2));
        }

        [Test]
        public void ManyExpiredRequests_RefreshOnlyOnce()
        {
            // 세 요청이 함께 만료되도록 답을 붙잡아 둔다.
            _transport.IsHeld = true;
            UniTask<Result<HealthDto>>[] tasks =
            {
                _client.GetAsync<HealthDto>("/a", CancellationToken.None),
                _client.GetAsync<HealthDto>("/b", CancellationToken.None),
                _client.GetAsync<HealthDto>("/c", CancellationToken.None),
            };
            _transport.Respond = call => call.Path == "/citrus/auth/refresh"
                ? new HttpReply(200, SessionJson)
                : call.AccessToken == "new" ? new HttpReply(200, OkJson) : new HttpReply(401, "{}");

            // 붙잡아 둔 답을 풀 때마다 다음 요청이 이어진다.
            while (_transport.HasHeld)
            {
                _transport.ReleaseAll();
            }

            Assert.That(tasks.Select(task => Run(task).IsSuccess), Is.All.True);
            Assert.That(_transport.Calls.Count(call => call.Path == "/citrus/auth/refresh"), Is.EqualTo(1));
        }

        [Test]
        public void ServerError_KeepsCodeAndMessage()
        {
            _transport.Enqueue(400, "{\"code\":\"email_exists\",\"message\":\"이미 가입한 이메일입니다.\"}");
            Result<string> result = Run(new ServerAuthService(_client, _session).RegisterAsync("a@b.com", "secret12", CancellationToken.None));

            Assert.That(result.Code, Is.EqualTo("email_exists"));
            Assert.That(result.Message, Is.EqualTo("이미 가입한 이메일입니다."));
        }

        [Test]
        public void HtmlErrorPage_DoesNotThrow()
        {
            _transport.Enqueue(500, "<html>oops</html>");
            Result<HealthDto> result = Run(_client.GetAsync<HealthDto>("/x", CancellationToken.None));
            Assert.That(result.Reason, Is.EqualTo(FailReason.Server));
        }

        [Test]
        public void Save_WritesSnakeCaseButKeepsBuildingIds()
        {
            _transport.Enqueue(200, "{\"revision\":4}");
            var save = new FarmSave { RunEarned = 5, Chapter = Chapter.ColdWave };
            save.Buildings["duckHouse"] = 2;

            Result<int> result = Run(new ServerFarmSaveRepository(_client).SaveAsync(save, 3, CancellationToken.None));

            Assert.That(result.Value, Is.EqualTo(4));
            Assert.That(_transport.Calls[0].Body, Does.Contain("\"revision\":3").And.Contain("\"run_earned\":5.0"));
            Assert.That(_transport.Calls[0].Body, Does.Contain("\"duckHouse\":2").And.Contain("\"chapter\":3"));
        }

        [Test]
        public void Save_WhoseReplyWasLost_IsNotConflict()
        {
            // 첫 저장은 됐지만 답을 잃어 재시도했고, 서버는 이미 바뀐 번호라 거절한다.
            _transport.Enqueue(0, "");
            _transport.Enqueue(409, "{\"code\":\"save_conflict\",\"message\":\"\"}");
            _transport.Enqueue(200, "{\"save\":{\"clicks\":9,\"lifetime_earned\":50.5,\"run_seconds\":7},\"revision\":4,\"offline_seconds\":1}");
            var save = new FarmSave { Clicks = 9, LifetimeEarned = 50.5, RunSeconds = 7 };

            Result<int> result = Run(new ServerFarmSaveRepository(_client).SaveAsync(save, 3, CancellationToken.None));

            Assert.That(result.IsSuccess, Is.True);
            Assert.That(result.Value, Is.EqualTo(4));
        }

        [Test]
        public void Save_FromAnotherDevice_IsConflict()
        {
            _transport.Enqueue(409, "{\"code\":\"save_conflict\",\"message\":\"\"}");
            _transport.Enqueue(200, "{\"save\":{\"clicks\":500,\"lifetime_earned\":999},\"revision\":4,\"offline_seconds\":1}");

            Result<int> result = Run(new ServerFarmSaveRepository(_client).SaveAsync(new FarmSave { Clicks = 9 }, 3, CancellationToken.None));

            Assert.That(result.Reason, Is.EqualTo(FailReason.Conflict));
        }

        [Test]
        public void NewPlayer_GetsEmptyFarm()
        {
            _transport.Enqueue(200, "{\"save\":null,\"revision\":0,\"offline_seconds\":0}");
            Result<PlayerSnapshot> result = Run(new ServerFarmSaveRepository(_client).LoadAsync(CancellationToken.None));
            Assert.That(result.Value.Save.Tangerines, Is.EqualTo(0));
        }

        [TestCase("click_ratio", ResearchKind.ClickRatio)]
        [TestCase("yuzu_duration", ResearchKind.YuzuDuration)]
        public void Kind_IsReadFromServerText(string text, ResearchKind expected)
        {
            Assert.That(KindParser.Parse<ResearchKind>(text), Is.EqualTo(expected));
        }

        [TestCase("magic")]
        [TestCase("1")]
        [TestCase("")]
        [TestCase(null)]
        public void UnknownKind_IsRejected(string text)
        {
            Assert.Throws<ArgumentException>(() => KindParser.Parse<ResearchKind>(text));
        }

        private static T Run<T>(UniTask<T> task)
        {
            // 가짜 통신은 바로 끝나므로 기다리지 않고 결과를 꺼낸다.
            Assert.That(task.Status.IsCompleted(), Is.True, "작업이 끝나지 않았다.");
            return task.GetAwaiter().GetResult();
        }
    }

    // 정해 둔 답을 차례로 돌려주는 가짜 통신. 답이 없으면 연결 실패로 답한다.
    public class FakeTransport : IHttpTransport
    {
        private readonly Queue<HttpReply> _replies = new Queue<HttpReply>();
        private readonly List<(HttpCall Call, UniTaskCompletionSource<HttpReply> Source)> _held = new List<(HttpCall, UniTaskCompletionSource<HttpReply>)>();

        public List<HttpCall> Calls { get; } = new List<HttpCall>();

        public Func<HttpCall, HttpReply> Respond { get; set; }

        public bool IsHeld { get; set; }

        public bool HasHeld => _held.Count > 0;

        public void Enqueue(long statusCode, string body)
        {
            // 다음 요청에 줄 답을 넣는다.
            _replies.Enqueue(new HttpReply(statusCode, body));
        }

        public UniTask<HttpReply> SendAsync(HttpCall call, CancellationToken cancellationToken)
        {
            // 보낸 요청을 적어 두고, 붙잡는 중이면 나중에 답한다.
            Calls.Add(call);
            if (IsHeld)
            {
                var source = new UniTaskCompletionSource<HttpReply>();
                _held.Add((call, source));
                return source.Task;
            }

            return UniTask.FromResult(_replies.Count > 0 ? _replies.Dequeue() : new HttpReply(0, ""));
        }

        public void ReleaseAll()
        {
            // 지금 붙잡은 요청에만 답한다. 답을 받은 쪽이 새로 보낸 요청은 다음 차례에 답한다.
            var waiting = new List<(HttpCall Call, UniTaskCompletionSource<HttpReply> Source)>(_held);
            _held.Clear();
            foreach ((HttpCall call, UniTaskCompletionSource<HttpReply> source) in waiting)
            {
                source.TrySetResult(Respond(call));
            }
        }
    }
}
