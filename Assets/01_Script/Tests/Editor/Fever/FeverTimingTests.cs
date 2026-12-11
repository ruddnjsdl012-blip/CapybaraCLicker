using NUnit.Framework;

// 피버의 경과 시간, 종료와 재충전을 확인한다.
public class FeverTimingTests
{
    private const int RequiredClicks = 30;
    private const float DurationSeconds = 10f;
    private const float DamageMultiplier = 2f;

    [Test]
    public void 비활성_상태에서_시간이_흘러도_충전값은_그대로다()
    {
        // 준비: 발동 전 게이지를 다섯 칸 채운다.
        Fever fever = CreateFever(5);

        // 실행과 확인: 경과 시간은 대기 중인 게이지에 영향을 주지 않는다.
        Assert.That(fever.Tick(3f), Is.False);
        Assert.That(fever.IsActive, Is.False);
        Assert.That(fever.ChargedCount, Is.EqualTo(5));
        Assert.That(fever.GaugeRatio, Is.EqualTo(5f / RequiredClicks));
    }

    [Test]
    public void 피버_발동_후_3초가_흐르면_7초가_남는다()
    {
        // 준비: 게이지를 가득 채워 피버를 발동한다.
        Fever fever = CreateFever(RequiredClicks);

        // 실행과 확인: 시간과 비율만 줄고 활성 표시와 배수는 유지된다.
        Assert.That(fever.Tick(3f), Is.True);
        Assert.That(fever.IsActive, Is.True);
        Assert.That(fever.RemainingSeconds, Is.EqualTo(7f));
        Assert.That(fever.GaugeRatio, Is.EqualTo(0.7f).Within(0.00001f));
        Assert.That(fever.DamageMultiplier, Is.EqualTo(DamageMultiplier));
        Assert.That(fever.PercentText, Is.EqualTo("MAX!"));
    }

    [Test]
    public void 활성_상태에서_충전을_시도해도_남은_시간과_비율은_그대로다()
    {
        // 준비: 피버 발동 후 3초를 흘려보낸다.
        Fever fever = CreateFever(RequiredClicks);
        fever.Tick(3f);

        // 실행과 확인: 충전 시도는 실패하고 7초와 비율 0.7을 유지한다.
        Assert.That(fever.TryCharge(), Is.False);
        Assert.That(fever.RemainingSeconds, Is.EqualTo(7f));
        Assert.That(fever.GaugeRatio, Is.EqualTo(0.7f).Within(0.00001f));
        Assert.That(fever.ChargedCount, Is.EqualTo(RequiredClicks));
    }

    [Test]
    public void 남은_시간과_같은_길이가_흐르면_피버가_초기_상태로_돌아간다()
    {
        // 준비: 발동 후 남은 시간이 1초가 되게 한다.
        Fever fever = CreateFever(RequiredClicks);
        fever.Tick(9f);

        // 실행과 확인: 정확한 종료 경계에서 화면과 전투 상태가 함께 초기화된다.
        Assert.That(fever.Tick(1f), Is.True);
        Assert.That(fever.IsActive, Is.False);
        Assert.That(fever.ChargedCount, Is.Zero);
        Assert.That(fever.RemainingSeconds, Is.Zero);
        Assert.That(fever.GaugeRatio, Is.Zero);
        Assert.That(fever.DamageMultiplier, Is.EqualTo(1f));
        Assert.That(fever.PercentText, Is.EqualTo("0%"));
    }

    [Test]
    public void 남은_시간보다_큰_입력은_시간과_비율을_0에_맞춘다()
    {
        // 준비: 발동 후 남은 시간이 1초가 되게 한다.
        Fever fever = CreateFever(RequiredClicks);
        fever.Tick(9f);

        // 실행과 확인: 2초가 한 번에 흘라도 시간과 비율은 음수가 되지 않는다.
        Assert.That(fever.Tick(2f), Is.True);
        Assert.That(fever.IsActive, Is.False);
        Assert.That(fever.RemainingSeconds, Is.Zero);
        Assert.That(fever.GaugeRatio, Is.Zero);
    }

    [TestCase(0f)]
    [TestCase(-1f)]
    [TestCase(float.NaN)]
    [TestCase(float.PositiveInfinity)]
    [TestCase(float.NegativeInfinity)]
    public void 유효하지_않은_시간은_진행_중인_피버를_바꾸지_않는다(float seconds)
    {
        // 준비: 7초가 남은 활성 상태를 만든다.
        Fever fever = CreateFever(RequiredClicks);
        fever.Tick(3f);

        // 실행과 확인: 잘못된 입력은 활성 상태와 표시를 바꾸지 않는다.
        Assert.That(fever.Tick(seconds), Is.False);
        Assert.That(fever.IsActive, Is.True);
        Assert.That(fever.RemainingSeconds, Is.EqualTo(7f));
        Assert.That(fever.ChargedCount, Is.EqualTo(RequiredClicks));
        Assert.That(fever.GaugeRatio, Is.EqualTo(0.7f).Within(0.00001f));
        Assert.That(fever.DamageMultiplier, Is.EqualTo(DamageMultiplier));
        Assert.That(fever.PercentText, Is.EqualTo("MAX!"));
    }

    [Test]
    public void 피버가_끝난_직후_한_번_충전하면_게이지를_다시_모은다()
    {
        // 준비: 피버를 발동하고 지속 시간을 모두 흘려보낸다.
        Fever fever = CreateFever(RequiredClicks);
        fever.Tick(DurationSeconds);

        // 실행과 확인: 다음 입력으로 새 게이지의 첫 칸을 채운다.
        Assert.That(fever.TryCharge(), Is.True);
        Assert.That(fever.IsActive, Is.False);
        Assert.That(fever.ChargedCount, Is.EqualTo(1));
        Assert.That(fever.GaugeRatio, Is.EqualTo(1f / RequiredClicks));
        Assert.That(fever.PercentText, Is.EqualTo("3%"));
    }

    private static Fever CreateFever(int clicks)
    {
        // 동일한 기획 값으로 필요한 횟수만큼 충전한 상태를 만든다.
        Fever fever = new Fever(new FeverSpec(RequiredClicks, DurationSeconds, DamageMultiplier));
        for (int index = 0; index < clicks; index++)
        {
            fever.TryCharge();
        }

        return fever;
    }
}
