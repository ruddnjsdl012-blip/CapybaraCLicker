using CitrusFarm.Domain;
using Cysharp.Threading.Tasks;

namespace CitrusFarm
{
    // 왕국을 떠나 황금 씨앗으로 새 농장을 시작하는 일을 맡는 유스케이스.
    public class RebirthUseCase
    {
        private readonly RebirthRule _rule = new RebirthRule(FarmSession.Instance.Specs.Balance);

        public RebirthRule Rule => _rule;

        // 지금 환생하면 받을 씨앗의 수.
        public int GetSeeds()
        {
            // 이번 농장에서 모은 귤로 계산한다.
            return _rule.GetSeeds(StatisticsManager.Instance.RunEarned);
        }

        public bool CanExecute()
        {
            // 왕국을 선포했고 씨앗을 하나라도 받을 때만 할 수 있다.
            return StoryManager.Instance.Current == Chapter.Kingdom && GetSeeds() > 0;
        }

        public bool Execute()
        {
            // 할 수 없으면 아무것도 바꾸지 않는다.
            if (!CanExecute())
            {
                return false;
            }

            // 씨앗을 먼저 구한 뒤 이번 농장을 비운다. 업적과 씨앗은 남는다.
            int seeds = GetSeeds();
            StatisticsManager.Instance.RecordRebirth();
            CurrencyManager.Instance.ResetTangerines();
            ResearchManager.Instance.ResetAll();
            BuildingManager.Instance.ResetAll();
            StoryManager.Instance.Restart();
            CurrencyManager.Instance.Add(Currency.Seeds(seeds));

            // 되돌릴 수 없는 일이라 바로 저장한다.
            SaveManager.Instance.SaveAsync().Forget();
            return true;
        }
    }
}
