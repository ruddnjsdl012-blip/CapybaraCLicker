namespace CitrusFarm.Domain
{
    // 공지의 종류.
    public enum NoticeType
    {
        Notice,
        Event,
        Update,
    }

    // 공지 하나를 나타내는 값 객체.
    public class Notice
    {
        public long Id { get; }

        public NoticeType Type { get; }

        public string Title { get; }

        public string Body { get; }

        // 화면에 적는 날짜. 예: 2026.12.24
        public string Date { get; }

        public Notice(long id, NoticeType type, string title, string body, string date)
        {
            // 제목이 없는 공지는 만들 수 없다.
            Id = id;
            Type = type;
            Title = Guard.NotEmpty(title, nameof(title));
            Body = body ?? string.Empty;
            Date = date ?? string.Empty;
        }
    }
}
