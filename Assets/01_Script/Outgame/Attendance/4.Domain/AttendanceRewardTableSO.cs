using System;
using UnityEngine;

// 일차별 보상 값을 들고 항목 수와 값의 규칙을 검사한다.
public sealed class AttendanceRewardTableSO : ScriptableObject
{
    [SerializeField] private AttendanceReward[] _rewards;

    public void Validate()
    {
        // 표에는 한 바퀴의 보상이 모두 있어야 한다.
        if (_rewards == null || _rewards.Length != Attendance.CycleLength)
        {
            throw new InvalidOperationException($"출석 보상 표에는 {Attendance.CycleLength}개 항목이 필요합니다.");
        }

        // 골드나 젬을 양수로만 지급한다.
        for (int i = 0; i < _rewards.Length; i++)
        {
            AttendanceReward reward = _rewards[i];
            if ((reward.Type != CurrencyType.Gold && reward.Type != CurrencyType.Gem) || reward.Amount <= 0)
            {
                throw new InvalidOperationException($"출석 {i + 1}일차의 보상은 양수인 골드 또는 젬이어야 합니다.");
            }
        }
    }

    public Currency GetReward(int day)
    {
        // 일차는 1부터 시작한다.
        AttendanceReward reward = _rewards[day - 1];
        return new Currency(reward.Type, reward.Amount);
    }
}
