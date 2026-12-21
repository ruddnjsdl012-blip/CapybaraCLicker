using System;
using UnityEngine;

// 룰렛 한 칸의 재화 종류, 수량, 가중치를 담는다. 수량 0은 꽝, 음수는 벌칙이고 빈 칸 여부를 알려 준다.
[Serializable]
public struct RouletteSlot
{
    [SerializeField] private CurrencyType _type;
    [SerializeField] private double _amount;
    [SerializeField] private double _weight;

    // 직렬화하지 않는다. 표가 모자란 칸을 채울 때만 true다.
    private bool _isEmpty;

    // 빈 칸. 종류 젬, 수량 0, 가중치 0, IsEmpty true.
    public static RouletteSlot Empty => new RouletteSlot(CurrencyType.Gem, 0, 0) { _isEmpty = true };

    public CurrencyType Type => _type;
    public double Amount => _amount;
    public double Weight => _weight;
    public bool IsEmpty => _isEmpty;

    // 값을 검사하지 않고 그대로 담는다. IsEmpty는 false다.
    public RouletteSlot(CurrencyType type, double amount, double weight)
    {
        // 0·음수 수량과 음수 가중치도 고치지 않고 담는다. 보정은 표가 맡는다.
        _type = type;
        _amount = amount;
        _weight = weight;
        _isEmpty = false;
    }
}
