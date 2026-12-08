using System;

// 받은 칸 수와 마지막 수령 날짜를 들고 하루 한 번의 수령을 판정한다.
public sealed class Attendance : IReadOnlyAttendance
{
    public const int CycleLength = 7;

    public int ClaimedCount { get; private set; }
    public DateTime? LastClaimDate { get; private set; }

    public Attendance(int claimedCount = 0, DateTime? lastClaimDate = null)
    {
        // 칸 수가 한 바퀴 범위 안에 있고 날짜와 함께 성립하는 상태만 받는다.
        if (!IsValidState(claimedCount, lastClaimDate))
        {
            if (claimedCount < 0 || claimedCount > CycleLength)
            {
                throw new ArgumentOutOfRangeException(nameof(claimedCount), claimedCount, $"받은 칸 수는 0~{CycleLength}이어야 합니다.");
            }

            throw new ArgumentException("출석 칸 수와 마지막 수령 날짜의 조합이 올바르지 않습니다.");
        }

        ClaimedCount = claimedCount;
        LastClaimDate = lastClaimDate?.Date;
    }

    public static bool IsValidState(int claimedCount, DateTime? lastClaimDate)
    {
        // 받은 칸이 없을 때만 날짜가 비어 있다.
        return claimedCount >= 0 && claimedCount <= CycleLength && (claimedCount == 0) == !lastClaimDate.HasValue;
    }

    public int? GetClaimDay(DateTime today)
    {
        // 같은 날에는 더 받을 수 없고, 한 바퀴를 마치면 1일차로 돌아간다.
        return CanClaim(today) ? ClaimedCount % CycleLength + 1 : null;
    }

    public bool CanClaim(DateTime today)
    {
        // 마지막 수령 날짜와 오늘 날짜만 비교한다.
        return LastClaimDate != today.Date;
    }

    public int GetCheckedCount(DateTime today)
    {
        // 7일차를 받은 날에는 전부 체크하고, 날짜가 바뀌면 비워 보인다.
        return ClaimedCount == CycleLength && LastClaimDate != today.Date ? 0 : ClaimedCount;
    }

    public bool TryClaim(DateTime today)
    {
        // 받을 칸이 있는 경우에만 칸 수와 날짜를 함께 바꾼다.
        int? day = GetClaimDay(today);
        if (!day.HasValue)
        {
            return false;
        }

        ClaimedCount = day.Value;
        LastClaimDate = today.Date;
        return true;
    }
}
