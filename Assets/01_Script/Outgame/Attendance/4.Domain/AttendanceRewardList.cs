using System;
using System.Collections.Generic;
using UnityEngine;

// 서버가 보낸 출석 보상표 JSON을 검사하고 일차별 보상을 들고 있는 값.
public sealed class AttendanceRewardList
{
    // JSON 한 행. JsonUtility가 필드 이름을 JSON 키(day, type, amount)에 맞춰 채운다.
    [Serializable]
    private sealed class RewardRow
    {
        public int day;
        public string type;
        public double amount;
    }

    // JsonUtility는 맨 바깥이 배열인 JSON을 읽지 못하므로 {"rewards": …}로 감싸 이 타입으로 읽는다.
    [Serializable]
    private sealed class RewardRows
    {
        public RewardRow[] rewards;
    }

    // JSON으로 읽을 수 없는 본문에 쓰는 FormatException 메시지.
    private const string UnreadableJsonMessage = "출석 보상표 JSON을 읽을 수 없습니다.";

    // 일차 순서(인덱스 = 일차 - 1)의 보상 7개.
    private readonly Currency[] _rewards;

    // 검사를 마친 보상으로만 만든다. 밖에서는 FromJson으로만 만든다.
    private AttendanceRewardList(Currency[] rewards)
    {
        // 일차 순서로 정리된 보상을 그대로 보관한다.
        _rewards = rewards;
    }

    // JSON 배열을 읽고 검사한다. 하나라도 어기면 FormatException을 던지고 표를 만들지 않는다.
    public static AttendanceRewardList FromJson(string json)
    {
        // 비었거나 공백뿐인 글자는 JSON으로 읽을 수 없다.
        if (string.IsNullOrWhiteSpace(json))
        {
            throw new FormatException(UnreadableJsonMessage);
        }

        // 맨 바깥 배열을 {"rewards": …}로 감싸 JsonUtility로 읽고, 읽지 못하면 원래 예외를 담아 알린다.
        RewardRows rows;
        try
        {
            rows = JsonUtility.FromJson<RewardRows>("{\"rewards\":" + json + "}");
        }
        catch (ArgumentException exception)
        {
            throw new FormatException(UnreadableJsonMessage, exception);
        }

        // 맨 바깥이 배열이 아니면({}, 숫자 등) 행 목록이 비어 있으므로 읽을 수 없는 JSON으로 알린다.
        if (rows.rewards == null)
        {
            throw new FormatException(UnreadableJsonMessage);
        }

        // 항목 수가 한 바퀴의 일차 수와 같아야 한다.
        var errors = new List<string>();
        if (rows.rewards.Length != Attendance.CycleLength)
        {
            errors.Add($"출석 보상표의 항목 수는 {Attendance.CycleLength}개여야 합니다(현재 {rows.rewards.Length}개).");
        }

        // 행마다 일차, 종류, 수량을 검사해 찾은 이유를 모두 모은다.
        var seenDays = new HashSet<int>();
        foreach (RewardRow row in rows.rewards)
        {
            // 일차는 한 바퀴 범위(1~7) 안에 있고 한 번만 있어야 한다.
            if (row.day < 1 || row.day > Attendance.CycleLength)
            {
                errors.Add($"{row.day}일차: 일차는 1~{Attendance.CycleLength}이어야 합니다.");
            }
            else if (!seenDays.Add(row.day))
            {
                errors.Add($"{row.day}일차: 같은 일차가 두 번 이상 있습니다.");
            }

            // 종류는 대소문자까지 정확히 Gold나 Gem이어야 한다.
            if (row.type != nameof(CurrencyType.Gold) && row.type != nameof(CurrencyType.Gem))
            {
                errors.Add($"{row.day}일차: 보상 종류는 Gold나 Gem이어야 합니다(현재 {row.type}).");
            }

            // 수량은 유한한 양수여야 한다.
            if (!(row.amount > 0) || double.IsInfinity(row.amount))
            {
                errors.Add($"{row.day}일차: 수량은 유한한 양수여야 합니다.");
            }
        }

        // 찾은 이유가 있으면 모두 줄바꿈으로 이어 예외 하나로 던지고 표를 만들지 않는다.
        if (errors.Count > 0)
        {
            throw new FormatException(string.Join("\n", errors));
        }

        // 검사를 통과한 행을 행의 순서와 관계없이 일차 자리(인덱스 = 일차 - 1)에 넣는다.
        var rewards = new Currency[Attendance.CycleLength];
        foreach (RewardRow row in rows.rewards)
        {
            CurrencyType type = row.type == nameof(CurrencyType.Gold) ? CurrencyType.Gold : CurrencyType.Gem;
            rewards[row.day - 1] = new Currency(type, row.amount);
        }

        // 일차 순서로 정리한 보상으로 표를 만든다.
        return new AttendanceRewardList(rewards);
    }

    // 1~7일차의 보상을 돌려준다. 범위 밖이면 ArgumentOutOfRangeException을 던진다.
    public Currency GetReward(int day)
    {
        // 보상표에 접근하기 전에 일차가 한 바퀴 범위 안에 있는지 검사한다.
        if (day < 1 || day > Attendance.CycleLength)
        {
            throw new ArgumentOutOfRangeException(nameof(day), day, $"일차는 1~{Attendance.CycleLength}이어야 합니다.");
        }

        // 일차 자리의 보상을 돌려준다.
        return _rewards[day - 1];
    }
}
