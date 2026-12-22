using CitrusFarm.Domain;
using Cysharp.Threading.Tasks;

namespace CitrusFarm
{
    // 출석이나 룰렛의 보상을 서버에서 받아 농장에 더하는 일을 맡는 유스케이스.
    public class ClaimDailyRewardUseCase
    {
        public UniTask<Result<RewardClaim>> ClaimAttendanceAsync()
        {
            // 오늘의 출석 보상을 받는다.
            return ApplyAsync(DailyManager.Instance.ClaimAttendanceAsync());
        }

        public UniTask<Result<RewardClaim>> SpinRouletteAsync()
        {
            // 룰렛의 결과를 받는다. 연출 중에 창을 닫아도 잃지 않게 보상은 바로 더한다.
            return ApplyAsync(DailyManager.Instance.SpinRouletteAsync());
        }

        private static async UniTask<Result<RewardClaim>> ApplyAsync(UniTask<Result<RewardClaim>> request)
        {
            // 서버가 거절했거나 연결하지 못했으면 아무것도 주지 않는다.
            Result<RewardClaim> result = await request;
            if (!result.IsSuccess)
            {
                return result;
            }

            // 보상 종류에 맞게 재화를 더하거나 대풍년을 연다.
            DailyReward reward = result.Value.Reward;
            CurrencyManager.Instance.Add(reward.ToCurrency(ProductionManager.Instance.Rates.PerSecond));
            if (reward.Kind == RewardKind.Fever)
            {
                FeverManager.Instance.Activate(FeverKind.Harvest);
            }

            // 서버는 이미 받은 것으로 적었으므로 바로 저장한다.
            SaveManager.Instance.SaveAsync().Forget();
            return result;
        }
    }
}
