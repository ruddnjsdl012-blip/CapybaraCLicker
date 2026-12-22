using System.Collections.Generic;
using CitrusFarm.Domain;

namespace CitrusFarm.Tests
{
    // 테스트가 함께 쓰는 기획 값과 가짜 부품 모음.
    public static class TestSpecs
    {
        public static Dictionary<string, double> BalanceValues()
        {
            // 계산하기 쉬운 숫자로 모든 밸런스 값을 채운다.
            return new Dictionary<string, double>
            {
                ["click_base"] = 1,
                ["yuzu_min_interval"] = 50,
                ["yuzu_max_interval"] = 90,
                ["yuzu_lifetime"] = 12,
                ["harvest_multiplier"] = 7,
                ["harvest_duration"] = 25,
                ["hand_multiplier"] = 15,
                ["hand_duration"] = 12,
                ["windfall_bank_ratio"] = 0.15,
                ["windfall_max_seconds"] = 240,
                ["offline_ratio"] = 0.5,
                ["offline_min_seconds"] = 60,
                ["offline_max_seconds"] = 28800,
                ["cold_production_ratio"] = 0.5,
                ["cold_required_clicks"] = 3,
                ["cold_reward_multiplier"] = 1.25,
                ["rebirth_unit"] = 100,
                ["seed_bonus"] = 0.05,
            };
        }

        public static FarmBalance Balance()
        {
            // 위의 값으로 밸런스를 만든다.
            return new FarmBalance(BalanceValues());
        }

        public static Building Duck(int count = 0)
        {
            // 비용 10, 증가율 2, 생산 1인 건물을 만든다.
            return new Building(new BuildingSpec("duck", "오리", "", 10, 2, 1), count);
        }

        public static ResearchSpec Research(string id, ResearchKind kind, double multiplier, string targetId = "", int requiredCount = 0)
        {
            // 비용 100인 연구를 만든다.
            return new ResearchSpec(id, id, "", kind, targetId, multiplier, 100, requiredCount);
        }
    }

    // 정해 준 값을 차례로 돌려주는 난수.
    public class FixedRandom : IRandom
    {
        private readonly double[] _values;
        private int _index;

        public FixedRandom(params double[] values)
        {
            // 돌려줄 값을 담는다.
            _values = values;
        }

        public double NextDouble()
        {
            // 끝까지 쓰면 처음부터 다시 돌려준다.
            return _values[_index++ % _values.Length];
        }
    }

    // 테스트가 마음대로 바꿀 수 있는 진행 상황.
    public class FakeProgress : IFarmProgress
    {
        public Dictionary<string, int> Counts { get; } = new Dictionary<string, int>();

        public double Clicks { get; set; }

        public double LifetimeEarned { get; set; }

        public int YuzuCaught { get; set; }

        public int EndingCount { get; set; }

        public int RebirthCount { get; set; }

        public int TotalBuildingCount { get; set; }

        public int DoneResearchCount { get; set; }

        public int GetBuildingCount(string buildingId)
        {
            // 적어 두지 않은 건물은 0이다.
            return Counts.TryGetValue(buildingId, out int count) ? count : 0;
        }
    }
}
