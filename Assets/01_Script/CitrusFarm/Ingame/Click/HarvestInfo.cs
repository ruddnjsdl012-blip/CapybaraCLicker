using UnityEngine;

namespace CitrusFarm
{
    // 귤을 딴 양과 누른 자리를 묶어 연출에 넘기는 값.
    public readonly struct HarvestInfo
    {
        public double Amount { get; }

        public Vector2 Position { get; }

        // 신들린 손이 켜져 있어 더 크게 보여 줄지.
        public bool IsPowerful { get; }

        public HarvestInfo(double amount, Vector2 position, bool isPowerful)
        {
            // 만든 뒤에는 바뀌지 않는다.
            Amount = amount;
            Position = position;
            IsPowerful = isPowerful;
        }
    }
}
