using System;
using NUnit.Framework;

// 피버의 초기 상태, 충전 경계, 잘못된 기획 값 처리를 확인한다.
public class FeverTests
{
    private const int RequiredClicks = 30;
    private const float DurationSeconds = 10f;
    private const float DamageMultiplier = 2f;

    [Test]
    public void 처음_상태의_충전_수는_0_비율은_0_표시_문구는_0퍼센트다()
    {
        // 실행: 정상 기획 값으로 새 피버 상태를 만든다.
        Fever fever = new Fever(new FeverSpec(RequiredClicks, DurationSeconds, DamageMultiplier));

        // 확인: 충전 전에는 모든 표시가 0이다.
        Assert.That(fever.ChargedCount, Is.Zero);
        Assert.That(fever.GaugeRatio, Is.Zero);
        Assert.That(fever.PercentText, Is.EqualTo("0%"));
    }

    [Test]
    public void 첫_충전에_성공하면_충전_수는_1_비율은_1나누기30_문구는_3퍼센트다()
    {
        // 준비: 새 피버 상태를 만든다.
        Fever fever = new Fever(new FeverSpec(RequiredClicks, DurationSeconds, DamageMultiplier));

        // 실행: 한 번 충전한다.
        bool charged = fever.TryCharge();

        // 확인: 한 번 충전된 비율과 정수 문구를 확인한다.
        Assert.That(charged, Is.True);
        Assert.That(fever.ChargedCount, Is.EqualTo(1));
        Assert.That(fever.GaugeRatio, Is.EqualTo(1f / RequiredClicks));
        Assert.That(fever.PercentText, Is.EqualTo("3%"));
    }

    [Test]
    public void 두_번째_충전에_성공하면_충전_수는_2_비율은_2나누기30_문구는_6퍼센트다()
    {
        // 준비: 한 번 충전한 피버 상태를 만든다.
        Fever fever = new Fever(new FeverSpec(RequiredClicks, DurationSeconds, DamageMultiplier));
        fever.TryCharge();

        // 실행: 한 번 더 충전한다.
        bool charged = fever.TryCharge();

        // 확인: 두 번 충전된 비율과 정수 문구를 확인한다.
        Assert.That(charged, Is.True);
        Assert.That(fever.ChargedCount, Is.EqualTo(2));
        Assert.That(fever.GaugeRatio, Is.EqualTo(2f / RequiredClicks));
        Assert.That(fever.PercentText, Is.EqualTo("6%"));
    }

    [Test]
    public void 스물아홉_회_충전_뒤에는_한_번만_성공하며_이후_30과_100퍼센트를_유지한다()
    {
        // 준비: 상한까지 한 번 남은 피버 상태를 만든다.
        Fever fever = new Fever(new FeverSpec(RequiredClicks, DurationSeconds, DamageMultiplier));
        for (int index = 0; index < RequiredClicks - 1; index++)
        {
            fever.TryCharge();
        }

        // 실행: 상한에 도달시킨 뒤 다시 충전한다.
        bool reachedMaximum = fever.TryCharge();
        bool exceededMaximum = fever.TryCharge();

        // 확인: 마지막 충전만 성공하고 이후 표시가 유지된다.
        Assert.That(reachedMaximum, Is.True);
        Assert.That(exceededMaximum, Is.False);
        Assert.That(fever.ChargedCount, Is.EqualTo(RequiredClicks));
        Assert.That(fever.GaugeRatio, Is.EqualTo(1f));
        Assert.That(fever.PercentText, Is.EqualTo("100%"));
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void 필요한_클릭_수가_0_또는_음수면_범위_예외가_발생한다(int requiredClicks)
    {
        // 준비: 클릭 수만 잘못된 기획 값을 만든다.
        FeverSpec spec = new FeverSpec(requiredClicks, DurationSeconds, DamageMultiplier);

        // 실행과 확인: 피버를 만들 때 인자 범위 예외가 발생한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Fever(spec));
    }

    [TestCase(0f)]
    [TestCase(-1f)]
    [TestCase(float.NaN)]
    [TestCase(float.PositiveInfinity)]
    [TestCase(float.NegativeInfinity)]
    public void 지속_시간이_양의_유한한_값이_아니면_범위_예외가_발생한다(float durationSeconds)
    {
        // 준비: 지속 시간만 잘못된 기획 값을 만든다.
        FeverSpec spec = new FeverSpec(RequiredClicks, durationSeconds, DamageMultiplier);

        // 실행과 확인: 피버를 만들 때 인자 범위 예외가 발생한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Fever(spec));
    }

    [TestCase(1f)]
    [TestCase(0f)]
    [TestCase(float.NaN)]
    [TestCase(float.PositiveInfinity)]
    [TestCase(float.NegativeInfinity)]
    public void 배수가_1보다_큰_유한한_값이_아니면_범위_예외가_발생한다(float damageMultiplier)
    {
        // 준비: 배수만 잘못된 기획 값을 만든다.
        FeverSpec spec = new FeverSpec(RequiredClicks, DurationSeconds, damageMultiplier);

        // 실행과 확인: 피버를 만들 때 인자 범위 예외가 발생한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Fever(spec));
    }

    [Test]
    public void 기획_값에_null을_넘기면_널_인자_예외가_발생한다()
    {
        // 실행과 확인: 기획 값이 빠진 상태를 생성자에서 거부한다.
        Assert.Throws<ArgumentNullException>(() => new Fever(null));
    }
}
