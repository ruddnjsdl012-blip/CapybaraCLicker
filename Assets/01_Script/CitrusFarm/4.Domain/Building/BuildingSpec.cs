using System;

namespace CitrusFarm.Domain
{
    // 건물 하나의 기획 값. 서버에서 받아 만들고 바뀌지 않는다.
    public class BuildingSpec
    {
        public string Id { get; }

        public string Name { get; }

        public string Description { get; }

        public double BaseCost { get; }

        public double CostGrowth { get; }

        public double BaseProduction { get; }

        public BuildingSpec(string id, string name, string description, double baseCost, double costGrowth, double baseProduction)
        {
            // 비용 증가율이 1 이하면 끝없이 살 수 있으므로 막는다.
            if (double.IsNaN(costGrowth) || double.IsInfinity(costGrowth) || costGrowth <= 1)
            {
                throw new ArgumentOutOfRangeException(nameof(costGrowth), costGrowth, $"{id}: 비용 증가율은 1보다 커야 합니다.");
            }

            Id = Guard.NotEmpty(id, nameof(id));
            Name = Guard.NotEmpty(name, nameof(name));
            Description = description ?? string.Empty;
            BaseCost = Guard.Positive(baseCost, nameof(baseCost));
            CostGrowth = costGrowth;
            BaseProduction = Guard.Positive(baseProduction, nameof(baseProduction));
        }
    }
}
