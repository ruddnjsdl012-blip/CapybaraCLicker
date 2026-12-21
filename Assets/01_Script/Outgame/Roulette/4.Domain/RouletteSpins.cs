using System;

// 오늘 쓴 횟수와 마지막으로 돌린 날짜를 들고 하루 3회의 남은 횟수와 상태를 판정한다.
public sealed class RouletteSpins : IReadOnlyRouletteSpins
{
    public const int SpinsPerDay = 3;

    public int UsedCount { get; private set; }
    public DateTime? LastSpinDate { get; private set; }

    // 0~3회이고, 0회일 때만 날짜가 없는 상태만 받는다. 날짜의 시각은 버린다.
    public RouletteSpins(int usedCount = 0, DateTime? lastSpinDate = null)
    {
        // 사용 횟수 범위를 먼저 보고, 그다음 횟수와 날짜의 조합을 본다.
        if (!IsValidState(usedCount, lastSpinDate))
        {
            if (usedCount < 0 || usedCount > SpinsPerDay)
            {
                throw new ArgumentOutOfRangeException(nameof(usedCount), usedCount, $"사용 횟수는 0~{SpinsPerDay}이어야 합니다.");
            }

            throw new ArgumentException("룰렛 사용 횟수와 마지막으로 돌린 날짜의 조합이 올바르지 않습니다.");
        }

        // 날짜의 시각은 버리고 날짜만 담는다.
        UsedCount = usedCount;
        LastSpinDate = lastSpinDate?.Date;
    }

    // 생성자가 받는 상태인지 예외 없이 알려 준다. 저장소가 깨진 값을 가릴 때 쓴다.
    public static bool IsValidState(int usedCount, DateTime? lastSpinDate)
    {
        // 사용 횟수가 0~3이고, 0회일 때만 날짜가 비어 있다.
        return usedCount >= 0 && usedCount <= SpinsPerDay && (usedCount == 0) == !lastSpinDate.HasValue;
    }

    // 마지막 날짜가 오늘이면 3 - 사용 횟수, 과거이거나 없으면 3, 미래면 0.
    public int GetRemaining(DateTime today)
    {
        // 돌린 적이 없거나 마지막 날짜가 지난날이면 하루 횟수가 모두 남는다.
        if (!LastSpinDate.HasValue || LastSpinDate.Value < today.Date)
        {
            return SpinsPerDay;
        }

        // 마지막 날짜가 오늘보다 뒤면 시계를 되돌린 것으로 보고 남은 횟수를 0으로 둔다.
        if (LastSpinDate.Value > today.Date)
        {
            return 0;
        }

        // 오늘 돌렸으면 하루 횟수에서 쓴 횟수를 뺀다.
        return SpinsPerDay - UsedCount;
    }

    // 미래 날짜면 BlockedFutureDate, 남은 횟수가 0이면 NoSpinsLeft, 아니면 Spinnable.
    public RouletteStatus GetStatus(DateTime today)
    {
        // 미래 날짜는 사용 횟수보다 먼저 본다.
        if (LastSpinDate > today.Date)
        {
            return RouletteStatus.BlockedFutureDate;
        }

        // 남은 횟수로 돌릴 수 있는지 정한다.
        return GetRemaining(today) == 0 ? RouletteStatus.NoSpinsLeft : RouletteStatus.Spinnable;
    }
}
