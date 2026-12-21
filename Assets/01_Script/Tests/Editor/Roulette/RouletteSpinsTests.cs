using System;
using NUnit.Framework;

// 룰렛의 하루 3회 남은 횟수, 상태 판정, 날짜 경계와 생성자 불변식을 확인한다.
public class RouletteSpinsTests
{
    private static readonly DateTime Today = new DateTime(2026, 3, 5);

    [Test]
    public void 기록_없음_0회_날짜_없음에_오늘을_주면_3을_돌려준다()
    {
        // 준비: 0회, 날짜 없는 기록을 만든다.
        RouletteSpins spins = new RouletteSpins(0, null);

        // 실행: 오늘의 남은 횟수를 묻는다.
        int remaining = spins.GetRemaining(Today);

        // 확인: 하루 3회가 모두 남아 있다.
        Assert.That(remaining, Is.EqualTo(3));
    }

    [Test]
    public void 기록_없음_0회_날짜_없음에_오늘을_주면_Spinnable을_돌려준다()
    {
        // 준비: 0회, 날짜 없는 기록을 만든다.
        RouletteSpins spins = new RouletteSpins(0, null);

        // 실행: 오늘의 상태를 묻는다.
        RouletteStatus status = spins.GetStatus(Today);

        // 확인: 돌릴 수 있는 상태다.
        Assert.That(status, Is.EqualTo(RouletteStatus.Spinnable));
    }

    [Test]
    public void 오늘_2회를_쓴_기록에_오늘을_주면_1을_돌려준다()
    {
        // 준비: 오늘 2회를 쓴 기록을 만든다.
        RouletteSpins spins = new RouletteSpins(2, Today);

        // 실행: 오늘의 남은 횟수를 묻는다.
        int remaining = spins.GetRemaining(Today);

        // 확인: 3에서 사용 횟수 2를 뺀 1이 남는다.
        Assert.That(remaining, Is.EqualTo(1));
    }

    [Test]
    public void 인자_없이_만들면_UsedCount_0_LastSpinDate_null인_기록_없는_상태다()
    {
        // 실행: 인자 없이 기록을 만든다.
        RouletteSpins spins = new RouletteSpins();

        // 확인: 0회, 날짜 없는 기록 없는 상태다.
        Assert.That(spins.UsedCount, Is.EqualTo(0));
        Assert.That(spins.LastSpinDate, Is.Null);
    }

    [TestCase(0, null)]
    [TestCase(1, 0)]
    [TestCase(3, 0)]
    public void IsValidState_0회_날짜_없음_1회_오늘_3회_오늘이면_각각_true를_돌려준다(int usedCount, int? dayOffset)
    {
        // 준비: 날짜가 있는 경우는 오늘로 정한다.
        DateTime? lastSpinDate = dayOffset.HasValue ? Today.AddDays(dayOffset.Value) : null;

        // 실행: 생성자가 받는 상태인지 묻는다.
        bool isValid = RouletteSpins.IsValidState(usedCount, lastSpinDate);

        // 확인: 올바른 조합이다.
        Assert.That(isValid, Is.True);
    }

    [Test]
    public void 오늘_3회를_쓴_기록에_오늘을_주면_0이다()
    {
        // 준비: 오늘 3회를 모두 쓴 기록을 만든다.
        RouletteSpins spins = new RouletteSpins(3, Today);

        // 실행: 오늘의 남은 횟수를 묻는다.
        int remaining = spins.GetRemaining(Today);

        // 확인: 남은 횟수가 없다.
        Assert.That(remaining, Is.EqualTo(0));
    }

    [Test]
    public void 오늘_3회를_쓴_기록에_오늘을_주면_NoSpinsLeft다()
    {
        // 준비: 오늘 3회를 모두 쓴 기록을 만든다.
        RouletteSpins spins = new RouletteSpins(3, Today);

        // 실행: 오늘의 상태를 묻는다.
        RouletteStatus status = spins.GetStatus(Today);

        // 확인: 오늘은 더 돌릴 수 없다.
        Assert.That(status, Is.EqualTo(RouletteStatus.NoSpinsLeft));
    }

    [Test]
    public void 오늘_2회를_쓴_기록_남은_1에_오늘을_주면_Spinnable이다()
    {
        // 준비: 오늘 2회를 쓴 기록을 만든다.
        RouletteSpins spins = new RouletteSpins(2, Today);

        // 실행: 오늘의 상태를 묻는다.
        RouletteStatus status = spins.GetStatus(Today);

        // 확인: 1회가 남아 돌릴 수 있다.
        Assert.That(status, Is.EqualTo(RouletteStatus.Spinnable));
    }

    [Test]
    public void 어제_3회를_쓴_기록에_오늘을_주면_3이다()
    {
        // 준비: 어제 3회를 모두 쓴 기록을 만든다.
        RouletteSpins spins = new RouletteSpins(3, Today.AddDays(-1));

        // 실행: 오늘의 남은 횟수를 묻는다.
        int remaining = spins.GetRemaining(Today);

        // 확인: 날짜가 바뀌어 3회가 다시 남는다.
        Assert.That(remaining, Is.EqualTo(3));
    }

    [Test]
    public void 어제_3회를_쓴_기록에_오늘을_주면_Spinnable이다()
    {
        // 준비: 어제 3회를 모두 쓴 기록을 만든다.
        RouletteSpins spins = new RouletteSpins(3, Today.AddDays(-1));

        // 실행: 오늘의 상태를 묻는다.
        RouletteStatus status = spins.GetStatus(Today);

        // 확인: 날짜가 바뀌어 돌릴 수 있다.
        Assert.That(status, Is.EqualTo(RouletteStatus.Spinnable));
    }

    [Test]
    public void 마지막_날짜가_내일이고_1회인_기록에_오늘을_주면_0이다()
    {
        // 준비: 마지막 날짜가 내일이고 1회인 기록을 만든다.
        RouletteSpins spins = new RouletteSpins(1, Today.AddDays(1));

        // 실행: 오늘의 남은 횟수를 묻는다.
        int remaining = spins.GetRemaining(Today);

        // 확인: 미래 날짜라 남은 횟수가 없다.
        Assert.That(remaining, Is.EqualTo(0));
    }

    [Test]
    public void 마지막_날짜가_내일이고_1회인_기록에_오늘을_주면_BlockedFutureDate다()
    {
        // 준비: 마지막 날짜가 내일이고 1회인 기록을 만든다.
        RouletteSpins spins = new RouletteSpins(1, Today.AddDays(1));

        // 실행: 오늘의 상태를 묻는다.
        RouletteStatus status = spins.GetStatus(Today);

        // 확인: 시계를 되돌린 상태로 막는다.
        Assert.That(status, Is.EqualTo(RouletteStatus.BlockedFutureDate));
    }

    [Test]
    public void 마지막_날짜가_내일이고_3회인_기록에_오늘을_주면_NoSpinsLeft가_아니라_BlockedFutureDate다()
    {
        // 준비: 마지막 날짜가 내일이고 3회인 기록을 만든다.
        RouletteSpins spins = new RouletteSpins(3, Today.AddDays(1));

        // 실행: 오늘의 상태를 묻는다.
        RouletteStatus status = spins.GetStatus(Today);

        // 확인: 미래 날짜를 횟수보다 먼저 본다.
        Assert.That(status, Is.EqualTo(RouletteStatus.BlockedFutureDate));
    }

    [Test]
    public void RouletteSpins_3회와_2026_03_05_08_00으로_만들면_LastSpinDate는_2026_03_05_00_00이다()
    {
        // 실행: 시각이 있는 날짜로 기록을 만든다.
        RouletteSpins spins = new RouletteSpins(3, new DateTime(2026, 3, 5, 8, 0, 0));

        // 확인: 시각을 버리고 날짜만 담는다.
        Assert.That(spins.LastSpinDate, Is.EqualTo(new DateTime(2026, 3, 5, 0, 0, 0)));
    }

    [Test]
    public void 오늘_3회를_쓴_기록에_2026_03_05_23_59_59를_주면_0이다()
    {
        // 준비: 오늘 3회를 모두 쓴 기록을 만든다.
        RouletteSpins spins = new RouletteSpins(3, Today);

        // 실행: 같은 날 23:59:59의 남은 횟수를 묻는다.
        int remaining = spins.GetRemaining(new DateTime(2026, 3, 5, 23, 59, 59));

        // 확인: 시각을 보지 않아 같은 날로 본다.
        Assert.That(remaining, Is.EqualTo(0));
    }

    [Test]
    public void 오늘_3회를_쓴_기록에_2026_03_06_00_00_00을_주면_3이다()
    {
        // 준비: 오늘 3회를 모두 쓴 기록을 만든다.
        RouletteSpins spins = new RouletteSpins(3, Today);

        // 실행: 다음 날 0시의 남은 횟수를 묻는다.
        int remaining = spins.GetRemaining(new DateTime(2026, 3, 6, 0, 0, 0));

        // 확인: 자정에 날짜가 바뀌어 3회가 다시 남는다.
        Assert.That(remaining, Is.EqualTo(3));
    }

    [TestCase(-1)]
    [TestCase(4)]
    public void 사용_횟수가_음수_1_또는_4_날짜는_오늘이면_ParamName이_usedCount인_ArgumentOutOfRangeException을_던진다(int usedCount)
    {
        // 실행과 확인: 0~3 밖의 사용 횟수는 ParamName이 usedCount인 ArgumentOutOfRangeException을 던진다.
        ArgumentOutOfRangeException error = Assert.Throws<ArgumentOutOfRangeException>(() => new RouletteSpins(usedCount, Today));
        Assert.That(error.ParamName, Is.EqualTo("usedCount"));
    }

    [Test]
    public void RouletteSpins_0회인데_날짜가_오늘이면_ArgumentException을_던진다()
    {
        // 실행과 확인: 0회에 날짜가 있는 조합은 ArgumentException을 던진다.
        Assert.Throws<ArgumentException>(() => new RouletteSpins(0, Today));
    }

    [Test]
    public void RouletteSpins_1회인데_날짜가_없으면_ArgumentException을_던진다()
    {
        // 실행과 확인: 1회에 날짜가 없는 조합은 ArgumentException을 던진다.
        Assert.Throws<ArgumentException>(() => new RouletteSpins(1, null));
    }

    [TestCase(-1)]
    [TestCase(4)]
    public void 음수_1회_오늘_4회_오늘이면_false를_돌려준다(int usedCount)
    {
        // 실행: 범위 밖 사용 횟수와 오늘로 상태를 묻는다.
        bool isValid = RouletteSpins.IsValidState(usedCount, Today);

        // 확인: 예외 없이 false를 돌려준다.
        Assert.That(isValid, Is.False);
    }

    [TestCase(0, 0)]
    [TestCase(1, null)]
    public void IsValidState_0회_오늘_1회_날짜_없음이면_false를_돌려준다(int usedCount, int? dayOffset)
    {
        // 준비: 날짜가 있는 경우는 오늘로 정한다.
        DateTime? lastSpinDate = dayOffset.HasValue ? Today.AddDays(dayOffset.Value) : null;

        // 실행: 횟수와 날짜 유무가 맞지 않는 상태를 묻는다.
        bool isValid = RouletteSpins.IsValidState(usedCount, lastSpinDate);

        // 확인: 예외 없이 false를 돌려준다.
        Assert.That(isValid, Is.False);
    }
}
