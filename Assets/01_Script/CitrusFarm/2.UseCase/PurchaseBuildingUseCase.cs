using CitrusFarm.Domain;

namespace CitrusFarm
{
    // 건물을 정한 수만큼 사는 일을 맡는 유스케이스.
    public class PurchaseBuildingUseCase
    {
        // 「최대」로 살 때 쓰는 수.
        public const int Max = 0;

        // 실제로 살 수. 「최대」인데 하나도 못 사면 한 채의 비용을 보여 주도록 1을 돌려준다.
        public int ResolveAmount(IReadOnlyBuilding building, int requested)
        {
            // 정한 수가 있으면 그대로 쓴다.
            if (requested != Max)
            {
                return requested;
            }

            int affordable = building.GetMaxAffordable(CurrencyManager.Instance.Get(CurrencyType.Tangerine));
            return affordable > 0 ? affordable : 1;
        }

        public bool CanExecute(IReadOnlyBuilding building, int amount)
        {
            // 잔액이 전체 비용 이상인지 본다.
            return CurrencyManager.Instance.CanAfford(building.GetCost(amount));
        }

        public bool Execute(IReadOnlyBuilding building, int amount)
        {
            // 비용을 내지 못하면 아무것도 바꾸지 않는다.
            if (!CurrencyManager.Instance.TrySpend(building.GetCost(amount)))
            {
                return false;
            }

            // 비용을 냈으니 짓는다. 이야기와 생산량은 건물 이벤트를 듣고 스스로 바뀐다.
            BuildingManager.Instance.Build(building.Spec.Id, amount);
            return true;
        }
    }
}
