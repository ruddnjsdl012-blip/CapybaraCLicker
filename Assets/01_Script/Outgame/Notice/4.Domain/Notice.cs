using System;

// 공지 하나의 번호, 종류, 제목, 내용을 담는 불변 클래스.
public class Notice
{
    public long Id { get; }
    public NoticeType Type { get; }
    public string Title { get; }
    public string Description { get; }

    public Notice(long id, string type, string title, string description)
    {
        Id = id;

        // 글자를 같은 이름의 종류로 바꾼다. 모르는 글자 하나 때문에 목록을 못 보는 일이 없게 일반 공지로 본다.
        Type = type != null && Enum.IsDefined(typeof(NoticeType), type)
            ? (NoticeType)Enum.Parse(typeof(NoticeType), type)
            : NoticeType.Notice;

        // 테이블에서 비어 있는 글은 빈 글자로 담는다.
        Title = title ?? string.Empty;
        Description = description ?? string.Empty;
    }
}
