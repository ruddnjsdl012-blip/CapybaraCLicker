using System;

namespace CitrusFarm.Domain
{
    // 황금 유자가 언제 나타나고 무엇을 주는지 정하는 규칙.
    public class YuzuRule
    {
        // 귤이 거의 없을 때도 빈손이 되지 않게 더해 주는 양.
        private const double WindfallMinimum = 13;

        private readonly FarmBalance _balance;
        private readonly IRandom _random;

        public YuzuRule(FarmBalance balance, IRandom random)
        {
            // 밸런스와 난수를 받아 둔다.
            _balance = balance;
            _random = random;
        }

        public double GetNextInterval(double yuzuRate)
        {
            // 최소와 최대 사이에서 뽑고, 연구로 자주 나오게 된 만큼 줄인다.
            double range = _balance.YuzuMaxInterval - _balance.YuzuMinInterval;
            return (_balance.YuzuMinInterval + range * _random.NextDouble()) / yuzuRate;
        }

        public FeverKind PickKind()
        {
            // 세 가지가 같은 확률로 나온다.
            return (FeverKind)Math.Min(2, (int)(_random.NextDouble() * 3));
        }

        public Currency GetWindfall(Currency balance, double perSecond)
        {
            // 가진 귤의 일부를 주되, 정해진 시간의 생산량을 넘지 않는다.
            double fromBank = balance.Amount * _balance.WindfallBankRatio;
            double limit = perSecond * _balance.WindfallMaxSeconds;
            return Currency.Tangerines(Math.Floor(Math.Min(fromBank, limit) + WindfallMinimum));
        }
    }
}
