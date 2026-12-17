using System;
using UnityEngine;

// 보상 표의 한 칸에 재화 종류와 수량을 담는 기획 값.
[Serializable]
public struct AttendanceRewardSpec : IAttendanceRewardData
{
    [SerializeField] private CurrencyType _type;
    [SerializeField] private double _amount;

    public CurrencyType Type => _type;
    public double Amount => _amount;
}
