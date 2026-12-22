using System;
using System.Collections.Generic;
using System.Threading;
using CitrusFarm.Domain;
using CitrusFarm.Infrastructure;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace CitrusFarm
{
    // 로그인한 계정과 서버에서 받은 데이터를 농장 씬까지 들고 가는 싱글톤. 서버 구현을 고르는 유일한 자리다.
    public class FarmSession : SingletonBehaviour<FarmSession>
    {
        // 무료 서버는 쉬다가 깨어나는 데 오래 걸려 넉넉히 기다린다.
        private const int WakeTimeoutSeconds = 60;

        [SerializeField] private ServerConfigSO _serverConfig;

        private ApiClient _client;
        private ISpecRepository _specRepository;
        private INoticeRepository _noticeRepository;
        private IAuthService _auth;

        // 로그인한 이메일. 로그인하지 않았으면 빈 글자다.
        public string Email { get; private set; } = string.Empty;

        public IFarmSaveRepository SaveRepository { get; private set; }

        public IDailyRepository DailyRepository { get; private set; }

        public FarmSpecs Specs { get; private set; }

        public PlayerSnapshot Player { get; private set; }

        // 받지 못했으면 null이다. 창을 열 때 다시 받는다.
        public DailyStatus Daily { get; private set; }

        public IReadOnlyList<Notice> Notices { get; private set; } = Array.Empty<Notice>();

        // 농장 씬을 시작할 데이터가 모두 있는지.
        public bool IsReady => Specs != null && Player != null;

        protected override void OnAwake()
        {
            // 씬이 바뀌어도 남기고, 인터페이스 뒤에 숨길 실제 구현을 여기서 만든다.
            DontDestroyOnLoad(gameObject);
            var session = new AuthSession();
            var transport = new UnityWebRequestTransport(_serverConfig.BaseUrl);
            _client = new ApiClient(transport, session, new RetryPolicy(new SystemRandom()));
            _auth = new ServerAuthService(_client, session);
            SaveRepository = new ServerFarmSaveRepository(_client);
            DailyRepository = new ServerDailyRepository(_client);
            _specRepository = new ServerSpecRepository(_client);
            _noticeRepository = new ServerNoticeRepository(_client);
        }

        public async UniTask<bool> WakeServerAsync(CancellationToken cancellationToken)
        {
            // 서버가 켜져 있는지 물어 쉬고 있던 서버를 깨운다.
            Result<HealthDto> result = await _client.GetAsync<HealthDto>("/citrus/health", cancellationToken, WakeTimeoutSeconds);
            return result.IsSuccess;
        }

        // 새 계정이면 가입하고, 아니면 로그인한다. 성공하면 이메일을 담는다.
        public async UniTask<Result<string>> SignInAsync(string email, string password, bool isNewAccount, CancellationToken cancellationToken)
        {
            // 어느 쪽이든 성공하면 바로 로그인한 상태가 된다.
            Result<string> result = isNewAccount
                ? await _auth.RegisterAsync(email, password, cancellationToken)
                : await _auth.LogInAsync(email, password, cancellationToken);
            if (result.IsSuccess)
            {
                Email = result.Value;
            }

            return result;
        }

        // 농장을 시작하는 데 필요한 데이터를 한꺼번에 받는다. 성공하면 true를 담는다.
        public async UniTask<Result<bool>> LoadFarmAsync(Action<float> onProgress, CancellationToken cancellationToken)
        {
            // 하나가 끝날 때마다 진행률을 한 칸씩 올린다.
            int finished = 0;
            async UniTask<T> Track<T>(UniTask<T> task)
            {
                T value = await task;
                finished++;
                onProgress?.Invoke(finished / 4f);
                return value;
            }

            // 서로 기다릴 필요가 없는 네 요청을 동시에 보낸다.
            (Result<FarmSpecs> specs, Result<PlayerSnapshot> player, Result<DailyStatus> daily, Result<IReadOnlyList<Notice>> notices) = await UniTask.WhenAll(
                Track(_specRepository.LoadAsync(cancellationToken)),
                Track(SaveRepository.LoadAsync(cancellationToken)),
                Track(DailyRepository.LoadAsync(cancellationToken)),
                Track(_noticeRepository.LoadAsync(cancellationToken)));

            // 기획 값과 진행 데이터는 꼭 있어야 한다.
            if (!specs.IsSuccess)
            {
                return specs.CastFail<bool>();
            }

            if (!player.IsSuccess)
            {
                return player.CastFail<bool>();
            }

            // 출석과 공지는 없어도 게임을 할 수 있으므로 실패해도 시작한다.
            Specs = specs.Value;
            Player = player.Value;
            Daily = daily.IsSuccess ? daily.Value : null;
            Notices = notices.IsSuccess ? notices.Value : Array.Empty<Notice>();
            return Result<bool>.Success(true);
        }

        public async UniTask<bool> ReloadNoticesAsync(CancellationToken cancellationToken)
        {
            // 처음에 공지를 못 받았을 때 다시 받는다.
            Result<IReadOnlyList<Notice>> result = await _noticeRepository.LoadAsync(cancellationToken);
            if (result.IsSuccess)
            {
                Notices = result.Value;
            }

            return result.IsSuccess;
        }

        public void LogOut()
        {
            // 토큰과 받은 데이터를 모두 비워 다음 계정과 섞이지 않게 한다.
            _auth.LogOut();
            Email = string.Empty;
            Specs = null;
            Player = null;
            Daily = null;
            Notices = Array.Empty<Notice>();
        }
    }
}
