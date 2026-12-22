using System.Threading;
using CitrusFarm.Domain;
using Cysharp.Threading.Tasks;

namespace CitrusFarm.Infrastructure
{
    // 게임 서버로 가입하고 로그인하는 인증 서비스.
    public class ServerAuthService : IAuthService
    {
        private readonly ApiClient _client;
        private readonly AuthSession _session;

        public ServerAuthService(ApiClient client, AuthSession session)
        {
            // 요청을 보낼 클라이언트와 토큰을 담을 곳을 받아 둔다.
            _client = client;
            _session = session;
        }

        public UniTask<Result<string>> RegisterAsync(string email, string password, CancellationToken cancellationToken)
        {
            // 가입하면 서버가 로그인까지 해서 토큰을 준다.
            return StartAsync("/citrus/auth/register", email, password, cancellationToken);
        }

        public UniTask<Result<string>> LogInAsync(string email, string password, CancellationToken cancellationToken)
        {
            // 이미 있는 계정으로 로그인한다.
            return StartAsync("/citrus/auth/login", email, password, cancellationToken);
        }

        public void LogOut()
        {
            // 토큰을 비워 다음 요청부터 로그인하지 않은 상태가 되게 한다.
            _session.Clear();
        }

        private async UniTask<Result<string>> StartAsync(string path, string email, string password, CancellationToken cancellationToken)
        {
            // 남아 있는 토큰이 섞이지 않게 비우고, 가입이 두 번 되지 않게 재시도하지 않는다.
            _session.Clear();
            Result<SessionDto> result = await _client.PostAsync<SessionDto>(path, new AccountBody(email, password), false, cancellationToken);
            if (!result.IsSuccess)
            {
                return result.CastFail<string>();
            }

            // 받은 토큰으로 로그인한 상태를 시작한다.
            SessionDto session = result.Value;
            _session.Start(session.Email, session.AccessToken, session.RefreshToken);
            return Result<string>.Success(session.Email);
        }
    }
}
