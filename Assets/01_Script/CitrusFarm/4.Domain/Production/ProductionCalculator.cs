using System.Collections.Generic;

namespace CitrusFarm.Domain
{
    // 건물과 마친 연구로 생산량을 계산하는 도메인 서비스. 상태를 갖지 않는다.
    public class ProductionCalculator
    {
        private readonly FarmBalance _balance;

        public ProductionCalculator(FarmBalance balance)
        {
            // 클릭의 기본값을 읽을 밸런스를 기억한다.
            _balance = balance;
        }

        public ProductionRates Calculate(IReadOnlyList<IReadOnlyBuilding> buildings, ResearchBook researches, ProductionBonus bonus)
        {
            // 건물마다 곱할 값을 1로 놓고 시작한다.
            var multipliers = new Dictionary<string, double>(buildings.Count);
            foreach (IReadOnlyBuilding building in buildings)
            {
                multipliers[building.Spec.Id] = 1;
            }

            // 마친 연구를 종류에 맞게 모은다.
            double all = 1;
            double click = _balance.ClickBase;
            double clickRatio = 0;
            double yuzuRate = 1;
            double feverDuration = 1;
            foreach (ResearchSpec research in researches.Specs)
            {
                if (!researches.IsDone(research))
                {
                    continue;
                }

                switch (research.Kind)
                {
                    case ResearchKind.Click:
                        click *= research.Multiplier;
                        break;
                    case ResearchKind.ClickRatio:
                        clickRatio += research.Multiplier;
                        break;
                    case ResearchKind.Building when multipliers.ContainsKey(research.TargetId):
                        multipliers[research.TargetId] *= research.Multiplier;
                        break;
                    case ResearchKind.All:
                        all *= research.Multiplier;
                        break;
                    case ResearchKind.YuzuRate:
                        yuzuRate *= research.Multiplier;
                        break;
                    case ResearchKind.YuzuDuration:
                        feverDuration *= research.Multiplier;
                        break;
                }
            }

            // 건물 한 채의 생산과 전체 생산을 구한다.
            double perSecond = 0;
            foreach (IReadOnlyBuilding building in buildings)
            {
                double each = building.Spec.BaseProduction * multipliers[building.Spec.Id] * all * bonus.Total;
                multipliers[building.Spec.Id] = each;
                perSecond += each * building.Count;
            }

            // 직접 따는 귤에는 초당 생산의 일부를 더한다.
            double perClick = click + perSecond * clickRatio;
            return new ProductionRates(multipliers, perSecond, perClick, yuzuRate, feverDuration);
        }
    }
}
