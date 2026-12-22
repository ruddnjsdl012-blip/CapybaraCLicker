using System;
using System.Threading;
using CitrusFarm.Domain;
using Cysharp.Threading.Tasks;

namespace CitrusFarm
{
    // 로그인이나 가입부터 농장 데이터를 받는 데까지 이어서 맡는 유스케이스.
    public class StartFarmUseCase
    {
        private readonly ISpecification<string> _emailSpecification = new EmailSpecification();
        private readonly ISpecification<string> _passwordSpecification = new PasswordSpecification();

        // 보내도 되는지 확인한다. 안 되면 보여 줄 말을 message에 담는다.
        public bool CanExecute(string email, string password, string passwordConfirm, bool isNewAccount, out string message)
        {
            // 서버에 묻기 전에 알 수 있는 실수부터 잡는다.
            if (!_emailSpecification.IsSatisfiedBy(email))
            {
                message = _emailSpecification.ErrorMessage;
                return false;
            }

            if (!_passwordSpecification.IsSatisfiedBy(password))
            {
                message = _passwordSpecification.ErrorMessage;
                return false;
            }

            // 가입할 때만 비밀번호를 한 번 더 확인한다.
            bool isMatched = !isNewAccount || password == passwordConfirm;
            message = isMatched ? string.Empty : "비밀번호가 서로 달라요.";
            return isMatched;
        }

        // 성공하면 농장 씬으로 넘어갈 수 있다. onProgress에는 0부터 1까지의 진행률을 넘긴다.
        public async UniTask<Result<bool>> ExecuteAsync(
            string email, string password, bool isNewAccount, Action<float> onProgress, CancellationToken cancellationToken)
        {
            // 계정부터 확인한다.
            onProgress(0.1f);
            Result<string> account = await FarmSession.Instance.SignInAsync(email, password, isNewAccount, cancellationToken);
            if (!account.IsSuccess)
            {
                return account.CastFail<bool>();
            }

            // 로그인했으면 농장 데이터를 받는다.
            onProgress(0.3f);
            return await FarmSession.Instance.LoadFarmAsync(ratio => onProgress(0.3f + ratio * 0.7f), cancellationToken);
        }
    }
}
