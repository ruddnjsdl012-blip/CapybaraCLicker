using CitrusFarm.Domain;
using Cysharp.Threading.Tasks;

namespace CitrusFarm
{
    // 연구 하나를 마치는 일을 맡는 유스케이스. 마지막 연구면 왕국을 선포한다.
    public class PurchaseResearchUseCase
    {
        public bool CanExecute(ResearchSpec spec)
        {
            // 열린 연구이고 비용이 있을 때만 할 수 있다.
            return ResearchManager.Instance.IsUnlocked(spec) && CurrencyManager.Instance.CanAfford(spec.Cost);
        }

        public bool Execute(ResearchSpec spec)
        {
            // 할 수 없으면 아무것도 바꾸지 않는다.
            if (!CanExecute(spec) || !CurrencyManager.Instance.TrySpend(spec.Cost))
            {
                return false;
            }

            ResearchManager.Instance.Complete(spec);

            // 왕국 선포면 기록을 남기고 엔딩을 연다.
            if (spec.Kind == ResearchKind.Kingdom)
            {
                StatisticsManager.Instance.RecordEnding();
                StoryManager.Instance.DeclareKingdom();
            }

            // 연구는 되돌릴 수 없는 큰 구매라 바로 저장한다.
            SaveManager.Instance.SaveAsync().Forget();
            return true;
        }
    }
}
