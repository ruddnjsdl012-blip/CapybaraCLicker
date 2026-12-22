using CitrusFarm.Domain;
using Cysharp.Threading.Tasks;

namespace CitrusFarm
{
    // 자리를 비운 동안 자란 귤을 받는 일을 맡는 유스케이스.
    public class ClaimOfflineRewardUseCase
    {
        // 받은 귤과, 그만큼 센 시간(초)을 돌려준다. 받을 것이 없으면 둘 다 0이다.
        public (Currency Reward, double Seconds) Execute()
        {
            // 서버가 잰 시간과 지금 생산량으로 계산한다. 한파 중이었으면 줄어든 생산을 쓴다.
            var rule = new OfflineRule(FarmSession.Instance.Specs.Balance);
            double offlineSeconds = FarmSession.Instance.Player.OfflineSeconds;
            double perSecond = ProductionManager.Instance.Rates.PerSecond * StoryManager.Instance.ColdWave.ProductionMultiplier;
            Currency reward = rule.GetReward(offlineSeconds, perSecond);
            if (reward.Amount <= 0)
            {
                return (reward, 0);
            }

            // 안내 창을 닫기 전에 게임을 꺼도 잃지 않게 바로 더하고 저장한다.
            CurrencyManager.Instance.Add(reward);
            SaveManager.Instance.SaveAsync().Forget();
            return (reward, rule.GetCountedSeconds(offlineSeconds));
        }
    }
}
