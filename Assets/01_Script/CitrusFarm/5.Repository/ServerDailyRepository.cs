using System;
using System.Threading;
using CitrusFarm.Domain;
using Cysharp.Threading.Tasks;

namespace CitrusFarm.Infrastructure
{
    // 게임 서버에 출석과 룰렛을 요청하는 저장소.
    public class ServerDailyRepository : IDailyRepository
    {
        private readonly ApiClient _client;

        public ServerDailyRepository(ApiClient client)
        {
            // 요청을 보낼 클라이언트를 받아 둔다.
            _client = client;
        }

        public async UniTask<Result<DailyStatus>> LoadAsync(CancellationToken cancellationToken)
        {
            // 오늘의 상태를 받는다.
            Result<DailyDto> result = await _client.GetAsync<DailyDto>("/citrus/daily", cancellationToken);
            return result.IsSuccess ? Result<DailyStatus>.Success(result.Value.ToDomain()) : result.CastFail<DailyStatus>();
        }

        public UniTask<Result<RewardClaim>> ClaimAttendanceAsync(string requestId, CancellationToken cancellationToken)
        {
            // 출석 보상을 요청한다.
            return ClaimAsync("/citrus/daily/attendance", requestId, cancellationToken);
        }

        public UniTask<Result<RewardClaim>> SpinRouletteAsync(string requestId, CancellationToken cancellationToken)
        {
            // 룰렛을 돌려 달라고 요청한다.
            return ClaimAsync("/citrus/daily/roulette", requestId, cancellationToken);
        }

        private async UniTask<Result<RewardClaim>> ClaimAsync(string path, string requestId, CancellationToken cancellationToken)
        {
            // 같은 requestId는 서버가 한 번만 처리하므로 재시도해도 두 번 받지 않는다.
            Result<RewardClaimDto> result = await _client.PostAsync<RewardClaimDto>(path, new RewardBody(requestId), true, cancellationToken);
            if (!result.IsSuccess)
            {
                return result.CastFail<RewardClaim>();
            }

            try
            {
                return Result<RewardClaim>.Success(result.Value.ToDomain());
            }
            catch (ArgumentException exception)
            {
                return Result<RewardClaim>.Fail(FailReason.Server, "invalid_reward", exception.Message);
            }
        }
    }
}
