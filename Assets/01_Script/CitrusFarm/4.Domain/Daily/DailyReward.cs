using System;

namespace CitrusFarm.Domain
{
    // 출석이나 룰렛의 보상 하나를 나타내는 값 객체.
    public class DailyReward
    {
        // 아직 생산이 거의 없는 새 농장도 받는 1분당 최소 귤.
        private const double MinimumPerMinute = 100;

        public RewardKind Kind { get; }

        public double Amount { get; }

        public string Label { get; }

        public DailyReward(RewardKind kind, double amount, string label)
        {
            // 값이 말이 되는지 확인하며 담는다.
            Kind = kind;
            Amount = Guard.Positive(amount, nameof(amount));
            Label = Guard.NotEmpty(label, nameof(label));
        }

        // 지금 농장에서 받을 재화. 대풍년은 재화가 아니므로 0이다.
        public Currency ToCurrency(double perSecond)
        {
            // 종류에 맞는 재화로 바꾼다.
            switch (Kind)
            {
                case RewardKind.Minutes:
                    return Currency.Tangerines(Math.Floor(Math.Max(perSecond * 60, MinimumPerMinute) * Amount));
                case RewardKind.Seed:
                    return Currency.Seeds(Math.Floor(Amount));
                default:
                    return Currency.Tangerines(0);
            }
        }
    }
}
