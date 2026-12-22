using System;
using System.Threading;
using CitrusFarm.Domain;
using Cysharp.Threading.Tasks;

namespace CitrusFarm.Infrastructure
{
    // 게임 서버에 진행 데이터를 저장하고 불러오는 저장소.
    public class ServerFarmSaveRepository : IFarmSaveRepository
    {
        private const string Path = "/citrus/player";

        private readonly ApiClient _client;

        public ServerFarmSaveRepository(ApiClient client)
        {
            // 요청을 보낼 클라이언트를 받아 둔다.
            _client = client;
        }

        public async UniTask<Result<PlayerSnapshot>> LoadAsync(CancellationToken cancellationToken)
        {
            // 로그인한 계정의 데이터를 받는다.
            Result<PlayerDto> result = await _client.GetAsync<PlayerDto>(Path, cancellationToken);
            if (!result.IsSuccess)
            {
                return result.CastFail<PlayerSnapshot>();
            }

            PlayerDto player = result.Value;
            return Result<PlayerSnapshot>.Success(new PlayerSnapshot(player.Save, player.Revision, player.OfflineSeconds));
        }

        public async UniTask<Result<int>> SaveAsync(FarmSave save, int revision, CancellationToken cancellationToken)
        {
            // 마지막으로 본 저장 번호와 함께 보낸다.
            Result<SavedDto> result = await _client.PutAsync<SavedDto>(Path, new SaveBody(revision, save), cancellationToken);
            if (result.IsSuccess)
            {
                return Result<int>.Success(result.Value.Revision);
            }

            if (result.Reason != FailReason.Conflict)
            {
                return result.CastFail<int>();
            }

            // 저장은 됐는데 답만 잃어버려 재시도했을 수도 있다. 서버의 데이터가 방금 보낸 것이면 성공이다.
            Result<PlayerSnapshot> latest = await LoadAsync(cancellationToken);
            if (latest.IsSuccess && latest.Value.Revision == revision + 1 && IsSame(latest.Value.Save, save))
            {
                return Result<int>.Success(latest.Value.Revision);
            }

            return result.CastFail<int>();
        }

        private static bool IsSame(FarmSave left, FarmSave right)
        {
            // 계속 늘어나는 세 값이 모두 같으면 같은 저장으로 본다.
            return left.Clicks == right.Clicks
                && IsNear(left.LifetimeEarned, right.LifetimeEarned)
                && IsNear(left.RunSeconds, right.RunSeconds);
        }

        private static bool IsNear(double left, double right)
        {
            // JSON을 오가며 생기는 아주 작은 오차는 무시한다.
            return Math.Abs(left - right) <= Math.Max(1, Math.Abs(right)) * 1e-9;
        }
    }
}
