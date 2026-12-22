using System;

namespace CitrusFarm.Domain
{
    // 자리를 비운 동안 자란 귤을 계산하는 규칙. 시간은 서버가 잰 값을 쓴다.
    public class OfflineRule
    {
        private readonly FarmBalance _balance;

        public OfflineRule(FarmBalance balance)
        {
            // 비율과 최대 시간을 읽을 밸런스를 기억한다.
            _balance = balance;
        }

        public double GetCountedSeconds(double offlineSeconds)
        {
            // 너무 짧게 비웠으면 세지 않고, 너무 길면 최대 시간까지만 센다.
            return offlineSeconds < _balance.OfflineMinSeconds ? 0 : Math.Min(offlineSeconds, _balance.OfflineMaxSeconds);
        }

        public Currency GetReward(double offlineSeconds, double perSecond)
        {
            // 센 시간만큼 줄어든 비율로 생산한 것으로 본다.
            return Currency.Tangerines(Math.Floor(GetCountedSeconds(offlineSeconds) * perSecond * _balance.OfflineRatio));
        }
    }
}
