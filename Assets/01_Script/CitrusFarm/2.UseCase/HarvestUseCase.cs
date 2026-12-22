using CitrusFarm.Domain;

namespace CitrusFarm
{
    // 카피바라를 한 번 눌러 귤을 따는 일을 맡는 유스케이스.
    public class HarvestUseCase
    {
        // 이번에 딴 귤을 돌려준다.
        public Currency Execute()
        {
            // 피버까지 곱한 양만큼 귤을 더하고 횟수를 센다.
            Currency amount = Currency.Tangerines(ProductionManager.Instance.CurrentPerClick);
            CurrencyManager.Instance.Add(amount);
            StatisticsManager.Instance.AddClick();

            // 한파 중이면 마을도 함께 데운다.
            StoryManager.Instance.Warm();
            return amount;
        }
    }
}
