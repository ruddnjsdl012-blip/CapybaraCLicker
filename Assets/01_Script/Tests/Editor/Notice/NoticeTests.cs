using NUnit.Framework;

// 테이블의 값으로 공지를 만드는 규칙을 확인한다.
public class NoticeTests
{
    [TestCase("Notice", NoticeType.Notice)]
    [TestCase("Event", NoticeType.Event)]
    [TestCase("Update", NoticeType.Update)]
    public void 종류_글자를_같은_이름의_공지_종류로_바꾼다(string type, NoticeType expected)
    {
        // 실행: 테이블의 글자로 공지를 만든다.
        Notice notice = new Notice(1, type, "제목", "내용");

        // 확인: 글자와 이름이 같은 종류가 된다.
        Assert.That(notice.Type, Is.EqualTo(expected));
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("event")]
    [TestCase("1")]
    [TestCase("Reward")]
    public void 모르는_종류_글자는_일반_공지로_본다(string type)
    {
        // 실행: 비었거나 약속에 없는 글자로 공지를 만든다.
        Notice notice = new Notice(1, type, "제목", "내용");

        // 확인: 예외 없이 일반 공지가 된다.
        Assert.That(notice.Type, Is.EqualTo(NoticeType.Notice));
    }

    [Test]
    public void 번호와_제목과_내용을_그대로_담는다()
    {
        // 실행: 공지를 만든다.
        Notice notice = new Notice(3, "Event", "귤 축제", "귤을 두 배로 드립니다.");

        // 확인: 넣은 값이 그대로 나온다.
        Assert.That(notice.Id, Is.EqualTo(3));
        Assert.That(notice.Title, Is.EqualTo("귤 축제"));
        Assert.That(notice.Description, Is.EqualTo("귤을 두 배로 드립니다."));
    }

    [Test]
    public void 제목과_내용이_비어_있으면_빈_글자로_담는다()
    {
        // 실행: 테이블에서 값이 비어 null로 온 공지를 만든다.
        Notice notice = new Notice(1, "Notice", null, null);

        // 확인: 화면에 그대로 넣을 수 있는 빈 글자가 된다.
        Assert.That(notice.Title, Is.Empty);
        Assert.That(notice.Description, Is.Empty);
    }
}
