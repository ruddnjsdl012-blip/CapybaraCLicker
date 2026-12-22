namespace CitrusFarm.Infrastructure
{
    // 가입과 로그인 요청의 본문.
    public class AccountBody
    {
        public string Email { get; }

        public string Password { get; }

        public AccountBody(string email, string password)
        {
            // 보낼 값을 담는다.
            Email = email;
            Password = password;
        }
    }

    // 토큰 갱신 요청의 본문.
    public class RefreshBody
    {
        public string RefreshToken { get; }

        public RefreshBody(string refreshToken)
        {
            // 보낼 값을 담는다.
            RefreshToken = refreshToken;
        }
    }

    // 로그인하거나 갱신했을 때 받는 토큰.
    public class SessionDto
    {
        public string Email { get; set; }

        public string AccessToken { get; set; }

        public string RefreshToken { get; set; }
    }

    // 서버가 실패를 알릴 때의 본문.
    public class ErrorDto
    {
        public string Code { get; set; }

        public string Message { get; set; }
    }

    // 서버가 켜져 있는지 물었을 때의 답.
    public class HealthDto
    {
        public string Status { get; set; }

        public string Store { get; set; }
    }
}
