namespace CitrusFarm.Domain
{
    // 서버 작업이 실패한 이유. 화면은 이 값으로 안내할 말과 다음 행동을 정한다.
    public enum FailReason
    {
        None,

        // 서버에 닿지 못했거나 시간이 지났다.
        Network,

        // 로그인이 풀렸다.
        Unauthorized,

        // 다른 곳에서 먼저 바꿨다.
        Conflict,

        // 보낸 값이 잘못됐거나 할 수 없는 일이다.
        Rejected,

        // 서버 안에서 문제가 생겼다.
        Server,
    }

    // 서버 작업의 결과. 성공이면 값을, 실패면 이유와 안내 글을 담는다.
    public readonly struct Result<T>
    {
        public T Value { get; }

        public FailReason Reason { get; }

        // 서버가 알려 준 오류 코드. 예: email_exists
        public string Code { get; }

        public string Message { get; }

        public bool IsSuccess => Reason == FailReason.None;

        private Result(T value, FailReason reason, string code, string message)
        {
            // 만든 뒤에는 바뀌지 않는다.
            Value = value;
            Reason = reason;
            Code = code;
            Message = message;
        }

        public static Result<T> Success(T value)
        {
            // 값이 있는 성공 결과를 만든다.
            return new Result<T>(value, FailReason.None, string.Empty, string.Empty);
        }

        public static Result<T> Fail(FailReason reason, string code, string message)
        {
            // 값이 없는 실패 결과를 만든다.
            return new Result<T>(default, reason, code, message);
        }

        public Result<TOther> CastFail<TOther>()
        {
            // 실패 이유를 그대로 둔 채 값의 종류만 바꾼다.
            return Result<TOther>.Fail(Reason, Code, Message);
        }
    }
}
