using System;

// 유효한 손 타격의 충전을 관리한다.
public sealed class Fever : IReadOnlyFever
{
    private readonly FeverSpec _spec;

    public Fever(FeverSpec spec)
    {
        // 기획 값이 빠졌거나 충전 횟수가 잘못되면 상태를 만들 수 없다.
        if (spec == null)
        {
            throw new ArgumentNullException(nameof(spec), "피버 기획 값이 없습니다.");
        }

        if (spec.RequiredClicks <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(spec), "필요한 클릭 수는 0보다 커야 합니다.");
        }

        // 지속 시간과 대미지 배수는 각각 허용 범위의 유한한 값이어야 한다.
        if (!(spec.DurationSeconds > 0f) || float.IsInfinity(spec.DurationSeconds))
        {
            throw new ArgumentOutOfRangeException(nameof(spec), "지속 시간은 0보다 큰 유한한 값이어야 합니다.");
        }

        if (!(spec.DamageMultiplier > 1f) || float.IsInfinity(spec.DamageMultiplier))
        {
            throw new ArgumentOutOfRangeException(nameof(spec), "대미지 배수는 1보다 큰 유한한 값이어야 합니다.");
        }

        // 검증한 값을 충전 상태에서 사용한다.
        _spec = spec;
    }

    public int ChargedCount { get; private set; }
    public bool IsActive => RemainingSeconds > 0f;
    public float RemainingSeconds { get; private set; }
    public float DamageMultiplier => IsActive ? _spec.DamageMultiplier : 1f;
    public float GaugeRatio => IsActive ? RemainingSeconds / _spec.DurationSeconds : (float)ChargedCount / _spec.RequiredClicks;
    public string PercentText => IsActive ? "MAX!" : (ChargedCount * 100L / _spec.RequiredClicks) + "%";

    public bool TryCharge()
    {
        // 이미 가득 찼으면 현재 충전량을 유지한다.
        if (ChargedCount >= _spec.RequiredClicks)
        {
            return false;
        }

        // 손 타격 한 번을 충전량에 더한다.
        ChargedCount++;
        // 필요한 충전량에 닿으면 피버의 남은 시간을 채운다.
        if (ChargedCount == _spec.RequiredClicks)
        {
            RemainingSeconds = _spec.DurationSeconds;
        }

        return true;
    }

    public bool Tick(float seconds)
    {
        // 활성 상태에서 양의 유한한 경과 시간만 반영한다.
        if (!IsActive || !(seconds > 0f) || float.IsInfinity(seconds))
        {
            return false;
        }

        // 경과 시간을 차감하고, 종료 프레임에서 충전량을 비운다.
        float remainingSeconds = Math.Max(0f, RemainingSeconds - seconds);
        if (remainingSeconds == RemainingSeconds)
        {
            return false;
        }

        RemainingSeconds = remainingSeconds;
        if (!IsActive)
        {
            ChargedCount = 0;
        }

        return true;
    }
}
