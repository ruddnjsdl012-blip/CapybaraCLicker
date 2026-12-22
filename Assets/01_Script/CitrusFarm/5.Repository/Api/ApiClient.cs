using System.Threading;
using CitrusFarm.Domain;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;

namespace CitrusFarm.Infrastructure
{
    // 서버를 부르는 모든 코드가 거치는 클래스. 재시도, 토큰 갱신, 오류 해석을 한곳에서 맡는다.
    public class ApiClient
    {
        private const int DefaultTimeoutSeconds = 15;
        private const string NetworkMessage = "서버에 연결하지 못했어요. 인터넷 연결을 확인해 주세요.";
        private const string BrokenMessage = "서버의 답을 읽지 못했어요. 잠시 뒤 다시 시도해 주세요.";
        private const string ServerMessage = "서버에 문제가 생겼어요. 잠시 뒤 다시 시도해 주세요.";

        private readonly IHttpTransport _transport;
        private readonly AuthSession _session;
        private readonly RetryPolicy _retryPolicy;

        // 지금 진행 중인 토큰 갱신. 여러 요청이 함께 만료돼도 갱신은 한 번만 한다.
        private UniTaskCompletionSource<bool> _refreshing;

        public ApiClient(IHttpTransport transport, AuthSession session, RetryPolicy retryPolicy)
        {
            // 주고받는 방법, 로그인 정보, 재시도 규칙을 받아 둔다.
            _transport = transport;
            _session = session;
            _retryPolicy = retryPolicy;
        }

        public UniTask<Result<T>> GetAsync<T>(string path, CancellationToken cancellationToken, int timeoutSeconds = DefaultTimeoutSeconds)
        {
            // 읽기는 여러 번 보내도 괜찮으므로 재시도한다.
            return SendAsync<T>("GET", path, null, true, timeoutSeconds, cancellationToken);
        }

        public UniTask<Result<T>> PutAsync<T>(string path, object body, CancellationToken cancellationToken)
        {
            // 저장은 저장 번호로 겹침을 막으므로 재시도해도 안전하다.
            return SendAsync<T>("PUT", path, JsonFormat.Write(body), true, DefaultTimeoutSeconds, cancellationToken);
        }

        public UniTask<Result<T>> PostAsync<T>(string path, object body, bool canRetry, CancellationToken cancellationToken)
        {
            // 다시 보내도 되는 요청인지는 부르는 쪽이 안다.
            return SendAsync<T>("POST", path, JsonFormat.Write(body), canRetry, DefaultTimeoutSeconds, cancellationToken);
        }

        private async UniTask<Result<T>> SendAsync<T>(string method, string path, string body, bool canRetry, int timeoutSeconds, CancellationToken cancellationToken)
        {
            // 어떤 토큰으로 보냈는지 기억해 두고 보낸다.
            string usedToken = _session.AccessToken;
            HttpReply reply = await SendWithRetryAsync(method, path, body, canRetry, timeoutSeconds, cancellationToken);

            // 토큰이 만료됐으면 갱신한 뒤 한 번만 다시 보낸다.
            if (reply.StatusCode == 401 && usedToken.Length > 0 && await RefreshAsync(usedToken, cancellationToken))
            {
                reply = await SendWithRetryAsync(method, path, body, canRetry, timeoutSeconds, cancellationToken);
            }

            return Interpret<T>(reply);
        }

        private async UniTask<HttpReply> SendWithRetryAsync(string method, string path, string body, bool canRetry, int timeoutSeconds, CancellationToken cancellationToken)
        {
            // 잠깐 끊긴 실패면 조금씩 더 기다리며 다시 보낸다.
            int attempts = canRetry ? _retryPolicy.MaxAttempts : 1;
            for (int attempt = 1; ; attempt++)
            {
                var call = new HttpCall(method, path, body, _session.AccessToken, timeoutSeconds);
                HttpReply reply = await _transport.SendAsync(call, cancellationToken);
                if (!reply.IsTemporaryFailure || attempt >= attempts)
                {
                    return reply;
                }

                await _retryPolicy.WaitAsync(attempt, cancellationToken);
            }
        }

        private async UniTask<bool> RefreshAsync(string usedToken, CancellationToken cancellationToken)
        {
            // 기다리는 사이 다른 요청이 이미 갱신했으면 새 토큰을 그대로 쓴다.
            if (_session.AccessToken != usedToken)
            {
                return _session.IsLoggedIn;
            }

            // 다른 요청이 갱신하는 중이면 그 결과를 함께 기다린다.
            if (_refreshing != null)
            {
                return await _refreshing.Task;
            }

            // 갱신 토큰은 한 번만 쓸 수 있으므로 재시도하지 않는다.
            _refreshing = new UniTaskCompletionSource<bool>();
            bool isRefreshed = false;
            try
            {
                string body = JsonFormat.Write(new RefreshBody(_session.RefreshToken));
                var call = new HttpCall("POST", "/citrus/auth/refresh", body, null, DefaultTimeoutSeconds);
                Result<SessionDto> result = Interpret<SessionDto>(await _transport.SendAsync(call, cancellationToken));
                if (result.IsSuccess)
                {
                    _session.Start(result.Value.Email, result.Value.AccessToken, result.Value.RefreshToken);
                    isRefreshed = true;
                }
            }
            finally
            {
                // 취소되거나 실패해도 기다리는 요청들이 멈춰 있지 않게 결과를 알린다.
                UniTaskCompletionSource<bool> finished = _refreshing;
                _refreshing = null;
                finished.TrySetResult(isRefreshed);
            }

            return isRefreshed;
        }

        private static Result<T> Interpret<T>(HttpReply reply)
        {
            // 서버에 닿지 못했으면 네트워크 문제다.
            if (reply.StatusCode == 0)
            {
                return Result<T>.Fail(FailReason.Network, "network", NetworkMessage);
            }

            try
            {
                if (reply.IsSuccess)
                {
                    return Result<T>.Success(JsonFormat.Read<T>(reply.Body));
                }

                // 우리 서버의 오류는 코드와 안내 글을 함께 준다.
                ErrorDto error = JsonFormat.Read<ErrorDto>(reply.Body);
                if (error != null && !string.IsNullOrEmpty(error.Code))
                {
                    return Result<T>.Fail(ToReason(reply.StatusCode), error.Code, error.Message);
                }
            }
            catch (JsonException)
            {
                // 성공인데 읽을 수 없으면 깨진 답이다. 실패는 아래에서 상태 코드로 정한다.
                if (reply.IsSuccess)
                {
                    return Result<T>.Fail(FailReason.Server, "broken_reply", BrokenMessage);
                }
            }

            return Result<T>.Fail(ToReason(reply.StatusCode), "http_" + reply.StatusCode, ServerMessage);
        }

        private static FailReason ToReason(long statusCode)
        {
            // 상태 코드를 게임이 쓰는 이유로 바꾼다.
            switch (statusCode)
            {
                case 401:
                    return FailReason.Unauthorized;
                case 409:
                    return FailReason.Conflict;
                default:
                    return statusCode >= 500 ? FailReason.Server : FailReason.Rejected;
            }
        }
    }
}
