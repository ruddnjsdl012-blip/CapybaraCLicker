// 화면에서 피버 충전 상태를 읽는다.
public interface IReadOnlyFever
{
    int ChargedCount { get; }
    bool IsActive { get; }
    float RemainingSeconds { get; }
    float DamageMultiplier { get; }
    float GaugeRatio { get; }
    string PercentText { get; }
}
