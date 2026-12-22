using System.Threading;
using Cysharp.Threading.Tasks;

namespace CitrusFarm.Domain
{
    // 가입과 로그인을 하는 약속. 성공하면 로그인한 이메일을 돌려준다.
    public interface IAuthService
    {
        UniTask<Result<string>> RegisterAsync(string email, string password, CancellationToken cancellationToken);

        UniTask<Result<string>> LogInAsync(string email, string password, CancellationToken cancellationToken);

        void LogOut();
    }
}
