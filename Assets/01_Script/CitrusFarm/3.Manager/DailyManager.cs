using System;
using CitrusFarm.Domain;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace CitrusFarm
{
    // 출석과 룰렛의 오늘 상태를 들고 서버에 보상을 요청하는 싱글톤.
    public class DailyManager : SingletonBehaviour<DailyManager>
    {
        // 새 날의 상태를 받지 못했을 때 다시 시도하는 간격(초).
        private const double RetrySeconds = 60;

        // 답을 받지 못한 요청의 번호. 다시 누르면 같은 번호로 보내 보상을 두 번 받지 않는다.
        private string _attendanceRequestId;
        private string _rouletteRequestId;

        // 날짜가 바뀌어 상태를 다시 받아야 하는 시각.
        private double _expiresAt;
        private bool _isBusy;

        // 상태를 새로 받은 뒤 부른다.
        public event Action OnChanged;

        // 아직 받지 못했으면 null이다.
        public DailyStatus Status { get; private set; }

        public bool CanClaimAttendance => Status != null && Status.CanClaimAttendance;

        public bool CanSpin => Status != null && Status.SpinsLeft > 0;

        protected override void OnAwake()
        {
            // 로그인할 때 받은 상태로 시작한다.
            SetStatus(FarmSession.Instance.Daily);
        }

        private void Update()
        {
            // 게임을 켜 둔 채 자정이 지나면 새 날의 상태를 받는다. 실패하면 잠시 뒤 다시 받는다.
            if (Status != null && Time.realtimeSinceStartupAsDouble >= _expiresAt)
            {
                _expiresAt = Time.realtimeSinceStartupAsDouble + RetrySeconds;
                ReloadAsync().Forget();
            }
        }

        public async UniTask<Result<DailyStatus>> ReloadAsync()
        {
            // 서버의 최신 상태로 바꾼다.
            Result<DailyStatus> result = await FarmSession.Instance.DailyRepository.LoadAsync(destroyCancellationToken);
            if (result.IsSuccess)
            {
                SetStatus(result.Value);
            }

            return result;
        }

        public UniTask<Result<RewardClaim>> ClaimAttendanceAsync()
        {
            // 답을 못 받은 요청이 있으면 그 번호를 다시 쓴다.
            _attendanceRequestId ??= Guid.NewGuid().ToString("N");
            return SendAsync(FarmSession.Instance.DailyRepository.ClaimAttendanceAsync, _attendanceRequestId, () => _attendanceRequestId = null);
        }

        public UniTask<Result<RewardClaim>> SpinRouletteAsync()
        {
            // 답을 못 받은 요청이 있으면 그 번호를 다시 쓴다.
            _rouletteRequestId ??= Guid.NewGuid().ToString("N");
            return SendAsync(FarmSession.Instance.DailyRepository.SpinRouletteAsync, _rouletteRequestId, () => _rouletteRequestId = null);
        }

        private async UniTask<Result<RewardClaim>> SendAsync(
            Func<string, System.Threading.CancellationToken, UniTask<Result<RewardClaim>>> send, string requestId, Action forgetRequest)
        {
            // 버튼을 빠르게 여러 번 눌러도 한 번만 보낸다.
            if (_isBusy)
            {
                return Result<RewardClaim>.Fail(FailReason.Rejected, "busy", "앞의 요청을 처리하고 있어요.");
            }

            _isBusy = true;
            try
            {
                Result<RewardClaim> result = await send(requestId, destroyCancellationToken);

                // 서버가 답했으면 이 번호는 끝났다. 연결 실패일 때만 남겨 둔다.
                if (result.IsSuccess || result.Reason == FailReason.Conflict || result.Reason == FailReason.Rejected)
                {
                    forgetRequest();
                }

                if (result.IsSuccess)
                {
                    SetStatus(result.Value.Status);
                }
                else if (result.Reason == FailReason.Conflict)
                {
                    // 다른 창에서 이미 받았으면 화면을 서버의 상태에 맞춘다.
                    await ReloadAsync();
                }

                return result;
            }
            finally
            {
                _isBusy = false;
            }
        }

        private void SetStatus(DailyStatus status)
        {
            // 상태와 함께 다음 자정까지 남은 시간을 기억한다.
            Status = status;
            _expiresAt = status == null ? double.MaxValue : Time.realtimeSinceStartupAsDouble + status.SecondsToTomorrow + 1;
            OnChanged?.Invoke();
        }
    }
}
