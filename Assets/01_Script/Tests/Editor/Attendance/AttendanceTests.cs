using System;
using NUnit.Framework;

// 출석의 날짜 경계와 7칸 반복 규칙을 확인한다.
public class AttendanceTests
{
    private static readonly DateTime Today = new DateTime(2026, 3, 5);

    [TestCase(0, null, 1, 0)]
    [TestCase(3, 0, null, 3)]
    [TestCase(3, -1, 4, 3)]
    [TestCase(3, 1, 4, 3)]
    [TestCase(2, -3, 3, 2)]
    [TestCase(7, 0, null, 7)]
    [TestCase(7, -1, 1, 0)]
    public void 날짜와_받은_칸으로_표시를_정한다(int count, int? offset, int? claimDay, int checkedCount)
    {
        // 저장된 날짜와 오늘의 수령 가능 칸을 비교한다.
        Attendance attendance = new Attendance(count, offset.HasValue ? Today.AddDays(offset.Value) : null);
        Assert.That(attendance.GetClaimDay(Today), Is.EqualTo(claimDay));
        Assert.That(attendance.GetCheckedCount(Today), Is.EqualTo(checkedCount));
    }

    [TestCase(0, 1)]
    [TestCase(1, 2)]
    [TestCase(6, 7)]
    [TestCase(7, 1)]
    public void 수령하면_다음_칸으로_가고_같은_날은_막는다(int before, int after)
    {
        // 시각은 버리고 날짜만 저장한다.
        Attendance attendance = new Attendance(before, before == 0 ? null : Today.AddDays(-1));
        Assert.That(attendance.TryClaim(Today), Is.True);
        Assert.That(attendance.ClaimedCount, Is.EqualTo(after));
        Assert.That(attendance.LastClaimDate, Is.EqualTo(Today));
        Assert.That(attendance.TryClaim(Today.AddDays(1).AddSeconds(-1)), Is.False);
        Assert.That(attendance.GetCheckedCount(Today), Is.EqualTo(after));
        Assert.That(attendance.GetClaimDay(Today.AddDays(1)), Is.EqualTo(after % Attendance.CycleLength + 1));
    }

    [TestCase(-1, false)]
    [TestCase(8, true)]
    [TestCase(0, true)]
    [TestCase(1, false)]
    public void 어긋난_칸_수와_날짜를_거부한다(int count, bool dated)
    {
        // 상태 생성과 복원에 공통으로 적용하는 규칙을 확인한다.
        Assert.Throws<ArgumentException>(() => new Attendance(count, dated ? Today : null));
    }
}
