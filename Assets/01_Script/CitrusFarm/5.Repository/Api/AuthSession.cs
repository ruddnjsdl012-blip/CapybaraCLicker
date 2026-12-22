namespace CitrusFarm.Infrastructure
{
    // 로그인한 이메일과 토큰 한 쌍. 토큰은 메모리에만 두고 기기에 저장하지 않는다.
    public class AuthSession
    {
        public string Email { get; private set; } = string.Empty;

        public string AccessToken { get; private set; } = string.Empty;

        public string RefreshToken { get; private set; } = string.Empty;

        public bool IsLoggedIn => AccessToken.Length > 0;

        public void Start(string email, string accessToken, string refreshToken)
        {
            // 로그인하거나 토큰을 갱신하면 새 값으로 바꾼다.
            Email = email;
            AccessToken = accessToken;
            RefreshToken = refreshToken;
        }

        public void Clear()
        {
            // 로그아웃하면 모두 비운다.
            Start(string.Empty, string.Empty, string.Empty);
        }
    }
}
