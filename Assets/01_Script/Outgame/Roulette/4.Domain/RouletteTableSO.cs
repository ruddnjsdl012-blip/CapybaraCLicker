using System;
using System.Collections.Generic;
using UnityEngine;

// 룰렛 칸 목록을 들고, 데이터 오류를 보정한 6칸과 경고를 맡는 기획 값 표.
[CreateAssetMenu(fileName = "RouletteTable", menuName = "CapybaraClicker/Roulette Table")]
public sealed class RouletteTableSO : ScriptableObject
{
    public const int SlotCount = 6;

    [SerializeField] private RouletteSlot[] _slots;

    // 항상 6칸을 새 목록으로 돌려준다. 앞 6개만 쓰고, 모자라면 Empty로 채우며, 음수 가중치는 0으로 바꾼다.
    public IReadOnlyList<RouletteSlot> GetSlots()
    {
        // 항목이 없으면 빈 배열로 본다.
        RouletteSlot[] entries = _slots ?? Array.Empty<RouletteSlot>();

        // 앞 6개만 같은 순서로 담고, 음수 가중치는 0으로 바꾸며, 모자란 칸은 빈 칸으로 채운다.
        var slots = new RouletteSlot[SlotCount];
        for (int i = 0; i < SlotCount; i++)
        {
            if (i >= entries.Length)
            {
                slots[i] = RouletteSlot.Empty;
                continue;
            }

            RouletteSlot entry = entries[i];
            slots[i] = new RouletteSlot(entry.Type, entry.Amount, entry.Weight < 0 ? 0 : entry.Weight);
        }

        return slots;
    }

    // 데이터 오류마다 Debug.LogWarning을 한 줄씩 남긴다. 정상 데이터면 아무것도 남기지 않는다.
    public void LogWarnings()
    {
        // 항목이 없으면 그 경고 한 줄만 남긴다.
        int count = _slots?.Length ?? 0;
        if (count == 0)
        {
            Debug.LogWarning("룰렛 표에 항목이 없어 돌려도 아무 일도 일어나지 않습니다.");
            return;
        }

        // 항목 수가 6개보다 많거나 적으면 어떻게 쓰는지 알린다.
        if (count > SlotCount)
        {
            Debug.LogWarning($"룰렛 표의 항목이 {count}개라 앞의 {SlotCount}개만 씁니다.");
        }
        else if (count < SlotCount)
        {
            Debug.LogWarning($"룰렛 표의 항목이 {count}개라 {SlotCount - count}칸을 빈 칸으로 둡니다.");
        }

        // 앞 6개 가운데 가중치가 음수인 칸을 칸 번호 순서로 알린다.
        for (int i = 0; i < Math.Min(count, SlotCount); i++)
        {
            if (_slots[i].Weight < 0)
            {
                Debug.LogWarning($"룰렛 {i}번 칸: 가중치가 음수라 0으로 봅니다.");
            }
        }

        // 보정한 가중치를 빈 칸이 아닌 칸끼리 더해 0이면 알린다.
        double weightSum = 0;
        foreach (RouletteSlot slot in GetSlots())
        {
            if (!slot.IsEmpty)
            {
                weightSum += slot.Weight;
            }
        }

        if (weightSum == 0)
        {
            Debug.LogWarning("룰렛 표의 가중치 합이 0이라 빈 칸이 아닌 칸끼리 같은 확률로 뽑습니다.");
        }
    }
}
