namespace CitrusFarm.Infrastructure
{
    // 서버에 보낼 요청 하나.
    public readonly struct HttpCall
    {
        public string Method { get; }

        public string Path { get; }

        // JSON 본문. 없으면 null이다.
        public string Body { get; }

        // 로그인한 요청에만 싣는 토큰. 없으면 null이다.
        public string AccessToken { get; }

        public int TimeoutSeconds { get; }

        public HttpCall(string method, string path, string body, string accessToken, int timeoutSeconds)
        {
            // 만든 뒤에는 바뀌지 않는다.
            Method = method;
            Path = path;
            Body = body;
            AccessToken = accessToken;
            TimeoutSeconds = timeoutSeconds;
        }
    }

    // 서버의 응답 하나. 서버에 닿지 못했으면 상태 코드가 0이다.
    public readonly struct HttpReply
    {
        public long StatusCode { get; }

        public string Body { get; }

        public bool IsSuccess => StatusCode >= 200 && StatusCode < 300;

        // 잠시 뒤 다시 보내면 될 수도 있는 실패인지 본다.
        public bool IsTemporaryFailure => StatusCode == 0 || StatusCode == 502 || StatusCode == 503 || StatusCode == 504;

        public HttpReply(long statusCode, string body)
        {
            // 본문이 없으면 빈 글자로 둔다.
            StatusCode = statusCode;
            Body = body ?? string.Empty;
        }
    }
}
