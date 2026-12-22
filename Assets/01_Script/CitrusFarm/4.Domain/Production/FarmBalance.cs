using System;
using System.Collections.Generic;

namespace CitrusFarm.Domain
{
    // 서버의 balance 표에서 받은, 게임 전체에 쓰이는 숫자 모음.
    public class FarmBalance
    {
        public double ClickBase { get; }

        public double YuzuMinInterval { get; }

        public double YuzuMaxInterval { get; }

        public double YuzuLifetime { get; }

        public double HarvestMultiplier { get; }

        public double HarvestDuration { get; }

        public double HandMultiplier { get; }

        public double HandDuration { get; }

        public double WindfallBankRatio { get; }

        public double WindfallMaxSeconds { get; }

        public double OfflineRatio { get; }

        public double OfflineMinSeconds { get; }

        public double OfflineMaxSeconds { get; }

        public double ColdProductionRatio { get; }

        public int ColdRequiredClicks { get; }

        public double ColdRewardMultiplier { get; }

        public double RebirthUnit { get; }

        public double SeedBonus { get; }

        public FarmBalance(IReadOnlyDictionary<string, double> values)
        {
            // 하나라도 빠졌거나 0 이하면 게임을 시작하기 전에 알린다.
            ClickBase = Read(values, "click_base");
            YuzuMinInterval = Read(values, "yuzu_min_interval");
            YuzuMaxInterval = Read(values, "yuzu_max_interval");
            YuzuLifetime = Read(values, "yuzu_lifetime");
            HarvestMultiplier = Read(values, "harvest_multiplier");
            HarvestDuration = Read(values, "harvest_duration");
            HandMultiplier = Read(values, "hand_multiplier");
            HandDuration = Read(values, "hand_duration");
            WindfallBankRatio = Read(values, "windfall_bank_ratio");
            WindfallMaxSeconds = Read(values, "windfall_max_seconds");
            OfflineRatio = Read(values, "offline_ratio");
            OfflineMinSeconds = Read(values, "offline_min_seconds");
            OfflineMaxSeconds = Read(values, "offline_max_seconds");
            ColdProductionRatio = Read(values, "cold_production_ratio");
            ColdRequiredClicks = (int)Read(values, "cold_required_clicks");
            ColdRewardMultiplier = Read(values, "cold_reward_multiplier");
            RebirthUnit = Read(values, "rebirth_unit");
            SeedBonus = Read(values, "seed_bonus");

            // 가장 짧은 간격이 가장 긴 간격보다 길 수 없다.
            if (YuzuMinInterval > YuzuMaxInterval)
            {
                throw new ArgumentException("황금 유자의 최소 간격이 최대 간격보다 깁니다.", nameof(values));
            }
        }

        private static double Read(IReadOnlyDictionary<string, double> values, string key)
        {
            // 서버가 보내지 않은 값은 0으로 넘기지 않고 이름을 알려 준다.
            if (!values.TryGetValue(key, out double value))
            {
                throw new ArgumentException($"밸런스 값 {key}이(가) 없습니다.", nameof(values));
            }

            return Guard.Positive(value, key);
        }
    }
}
