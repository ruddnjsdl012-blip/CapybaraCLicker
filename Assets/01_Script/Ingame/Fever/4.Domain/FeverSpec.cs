// 피버 기획 값을 담는다.
public sealed class FeverSpec
{
    public FeverSpec(int requiredClicks, float durationSeconds, float damageMultiplier)
    {
        // 설정에서 읽은 클릭 수, 지속 시간과 배수를 보관한다.
        RequiredClicks = requiredClicks;
        DurationSeconds = durationSeconds;
        DamageMultiplier = damageMultiplier;
    }

    public int RequiredClicks { get; }
    public float DurationSeconds { get; }
    public float DamageMultiplier { get; }
}
