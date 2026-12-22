using System;

namespace CitrusFarm.Domain
{
    // 기획 값 하나와 지금까지 지은 수를 들고 있는 건물 엔티티.
    public class Building : IReadOnlyBuilding
    {
        public BuildingSpec Spec { get; }

        public int Count { get; private set; }

        public Building(BuildingSpec spec, int count = 0)
        {
            // 기획 값이 없으면 만들 수 없다.
            Spec = spec ?? throw new ArgumentNullException(nameof(spec));
            Count = Guard.NotNegative(count, nameof(count));
        }

        // 지금부터 amount개를 한꺼번에 짓는 비용. 등비수열의 합으로 한 번에 구한다.
        public Currency GetCost(int amount)
        {
            // 한 개도 사지 않으면 비용을 물을 수 없다.
            if (amount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), amount, "한 개 이상이어야 합니다.");
            }

            // 다음 한 개의 비용 × (증가율^개수 - 1) ÷ (증가율 - 1)
            double next = Spec.BaseCost * Math.Pow(Spec.CostGrowth, Count);
            double total = next * (Math.Pow(Spec.CostGrowth, amount) - 1) / (Spec.CostGrowth - 1);

            // 너무 커서 셀 수 없는 비용은 살 수 없는 값으로 둔다.
            return Currency.Tangerines(double.IsInfinity(total) || double.IsNaN(total) ? double.MaxValue : total);
        }

        // 가진 귤로 한꺼번에 지을 수 있는 가장 큰 수.
        public int GetMaxAffordable(Currency balance)
        {
            // 한 개도 살 수 없으면 0이다.
            if (!(balance >= GetCost(1)))
            {
                return 0;
            }

            // 비용 식을 거꾸로 풀어 어림한 뒤, 계산 오차를 한 개씩 맞춘다.
            double next = GetCost(1).Amount;
            double ratio = balance.Amount * (Spec.CostGrowth - 1) / next + 1;
            int amount = Math.Max(1, (int)Math.Floor(Math.Log(ratio) / Math.Log(Spec.CostGrowth)));
            while (amount > 1 && !(balance >= GetCost(amount)))
            {
                amount--;
            }

            while (balance >= GetCost(amount + 1) && GetCost(amount + 1).Amount < double.MaxValue)
            {
                amount++;
            }

            return amount;
        }

        public void Build(int amount)
        {
            // 비용은 유스케이스가 먼저 냈으므로 수만 늘린다.
            Count += Math.Max(0, amount);
        }

        public void Reset()
        {
            // 환생하면 처음으로 돌아간다.
            Count = 0;
        }
    }
}
