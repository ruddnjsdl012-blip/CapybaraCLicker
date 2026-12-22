using System.Text.RegularExpressions;

namespace CitrusFarm.Domain
{
    // 이메일 모양이 맞는지 확인하는 명세.
    public class EmailSpecification : ISpecification<string>
    {
        // 골뱅이 앞뒤에 글자가 있고 주소에 점이 있어야 한다.
        private const string Pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        private const int MaxLength = 254;

        public string ErrorMessage => "이메일 형식을 확인해 주세요.";

        public bool IsSatisfiedBy(string value)
        {
            // 비어 있거나 너무 길면 정규식을 돌리지 않는다.
            return !string.IsNullOrEmpty(value) && value.Length <= MaxLength && Regex.IsMatch(value, Pattern);
        }
    }
}
