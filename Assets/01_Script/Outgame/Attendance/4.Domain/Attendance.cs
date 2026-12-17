using System;
using System.Collections.Generic;

// 받은 칸 수와 마지막 수령 날짜, 일차별 보상을 들고 하루 한 번의 수령을 판정한다.
public sealed class Attendance : IReadOnlyAttendance
{
    public const int CycleLength = 7;

    // 일차 순서(인덱스 = 일차 - 1)의 보상. SetRewards로 받기 전에는 null이다.
    private Currency[] _rewards;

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

    public void SetRewards(IReadOnlyList<IAttendanceRewardData> rewards)
    {
        // 목록이 없으면 받을 수 없다.
        if (rewards == null)
        {
            throw new ArgumentNullException(nameof(rewards));
        }

        // 항목 수가 한 바퀴의 일차 수와 같아야 한다.
        if (rewards.Count != CycleLength)
        {
            throw new ArgumentException($"출석 보상은 {CycleLength}개여야 합니다(현재 {rewards.Count}개).", nameof(rewards));
        }

        // 칸마다 재화 종류와 수량을 검사하며 일차 순서로 담는다.
        var converted = new Currency[CycleLength];
        for (int i = 0; i < CycleLength; i++)
        {
            IAttendanceRewardData reward = rewards[i];
            if (reward == null)
            {
                throw new ArgumentException($"{i + 1}일차: 보상이 비어 있습니다.", nameof(rewards));
            }

            // 골드와 젬이 아닌 이름은 모르는 보상 종류다.
            if (reward.Type != CurrencyType.Gold && reward.Type != CurrencyType.Gem)
            {
                throw new ArgumentException($"{i + 1}일차: 모르는 보상 종류입니다.", nameof(rewards));
            }

            // 수량은 유한한 양수여야 한다.
            if (!(reward.Amount > 0) || double.IsInfinity(reward.Amount))
            {
                throw new ArgumentException($"{i + 1}일차: 수량은 유한한 양수여야 합니다.", nameof(rewards));
            }

            converted[i] = new Currency(reward.Type, reward.Amount);
        }

        // 모든 칸이 검사를 통과했을 때만 보상을 바꾼다.
        _rewards = converted;
    }

    public Currency GetReward(int day)
    {
        // 보상을 받기 전에는 읽을 수 없다.
        if (_rewards == null)
        {
            throw new InvalidOperationException("출석 보상을 아직 받지 않았습니다.");
        }

        // 일차가 한 바퀴 범위 안에 있는지 검사한다.
        if (day < 1 || day > CycleLength)
        {
            throw new ArgumentOutOfRangeException(nameof(day), day, $"일차는 1~{CycleLength}이어야 합니다.");
        }

        return _rewards[day - 1];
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
