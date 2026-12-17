using System;
using System.Collections.Generic;
using UnityEngine;

// 일차별 보상 값을 들고 항목 수와 값의 규칙을 검사한다.
[CreateAssetMenu(fileName = "AttendanceRewardTable", menuName = "CapybaraClicker/Attendance Reward Table")]
public sealed class AttendanceRewardTableSO : ScriptableObject
{
    [SerializeField] private AttendanceRewardSpec[] _rewards;

    // Attendance에 넘길 보상 목록. 칸마다 재화 종류와 수량을 담는다.
    public IReadOnlyList<IAttendanceRewardData> Rewards =>
        Array.ConvertAll(_rewards ?? Array.Empty<AttendanceRewardSpec>(), reward => (IAttendanceRewardData)reward);

    public void Validate()
    {
        // 시작할 때 발견한 문제를 한 예외로 알린다.
        IReadOnlyList<string> errors = Validate(this);
        if (errors.Count > 0)
        {
            throw new InvalidOperationException(string.Join("\n", errors));
        }
    }

    public static IReadOnlyList<string> Validate(AttendanceRewardTableSO table)
    {
        // 에셋이 연결되지 않았으면 항목을 읽을 수 없다.
        var errors = new List<string>();
        if (table == null)
        {
            errors.Add("AttendanceRewardTableSO가 연결되지 않았습니다.");
            return errors;
        }

        // 항목 수와 개별 보상에서 찾은 오류를 한 번에 돌려준다.
        AttendanceRewardSpec[] rewards = table._rewards ?? Array.Empty<AttendanceRewardSpec>();
        if (rewards.Length != Attendance.CycleLength)
        {
            errors.Add($"출석 보상 표의 항목 수는 {Attendance.CycleLength}개여야 합니다(현재 {rewards.Length}개).");
        }

        for (int i = 0; i < rewards.Length; i++)
        {
            AddRewardErrors(errors, i + 1, rewards[i]);
        }

        return errors;
    }

    public Currency GetReward(int day)
    {
        // 보상 표에 접근하기 전에 일차가 한 바퀴 범위 안에 있는지 검사한다.
        if (day < 1 || day > Attendance.CycleLength)
        {
            throw new ArgumentOutOfRangeException(nameof(day), day, $"일차는 1~{Attendance.CycleLength}이어야 합니다.");
        }

        AttendanceRewardSpec reward = _rewards[day - 1];
        return new Currency(reward.Type, reward.Amount);
    }

    private static void AddRewardErrors(List<string> errors, int day, AttendanceRewardSpec reward)
    {
        // 수량은 양수이며 유한한 값이어야 한다.
        if (!(reward.Amount > 0) || double.IsInfinity(reward.Amount))
        {
            errors.Add($"{day}일차: 수량은 유한한 양수여야 합니다.");
        }

        // 보상은 골드와 젬으로만 설정한다.
        if (reward.Type != CurrencyType.Gold && reward.Type != CurrencyType.Gem)
        {
            errors.Add($"{day}일차: 보상 종류는 골드나 젬이어야 합니다.");
        }
    }
}
