using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace CitrusFarm.Domain
{
    // 기획 값을 읽는 약속.
    public interface ISpecRepository
    {
        UniTask<Result<FarmSpecs>> LoadAsync(CancellationToken cancellationToken);
    }

    // 공지를 읽는 약속.
    public interface INoticeRepository
    {
        UniTask<Result<IReadOnlyList<Notice>>> LoadAsync(CancellationToken cancellationToken);
    }

    // 진행 데이터를 읽고 쓰는 약속. 저장에 성공하면 새 저장 번호를 돌려준다.
    public interface IFarmSaveRepository
    {
        UniTask<Result<PlayerSnapshot>> LoadAsync(CancellationToken cancellationToken);

        UniTask<Result<int>> SaveAsync(FarmSave save, int revision, CancellationToken cancellationToken);
    }

    // 출석과 룰렛을 서버에 요청하는 약속. 같은 requestId로 다시 보내면 같은 보상을 받는다.
    public interface IDailyRepository
    {
        UniTask<Result<DailyStatus>> LoadAsync(CancellationToken cancellationToken);

        UniTask<Result<RewardClaim>> ClaimAttendanceAsync(string requestId, CancellationToken cancellationToken);

        UniTask<Result<RewardClaim>> SpinRouletteAsync(string requestId, CancellationToken cancellationToken);
    }
}
