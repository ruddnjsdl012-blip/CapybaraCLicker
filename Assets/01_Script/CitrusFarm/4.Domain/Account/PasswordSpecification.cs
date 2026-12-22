namespace CitrusFarm.Domain
{
    // 비밀번호 길이가 맞는지 확인하는 명세.
    public class PasswordSpecification : ISpecification<string>
    {
        private const int MinLength = 6;
        private const int MaxLength = 72;

        public string ErrorMessage => $"비밀번호는 {MinLength}자 이상 {MaxLength}자 이하로 적어 주세요.";

        public bool IsSatisfiedBy(string value)
        {
            // 서버의 규칙과 같은 길이인지 본다.
            return value != null && value.Length >= MinLength && value.Length <= MaxLength;
        }
    }
}
