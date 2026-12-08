using System;
using UnityEngine;

// 로그인 계정의 출석 상태를 불러오고 수령과 날짜 갱신을 알린다.
public sealed class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    [SerializeField] private AttendanceRewardTableSO _rewardTable;

    private Attendance _attendance;
    private IAttendanceRepository _repository;
    private IDateProvider _dateProvider;
    private bool _canClaimOnLastRefresh;

    public event Action OnAttendanceChanged;

    public IReadOnlyAttendance State => _attendance;
    public DateTime Today => _dateProvider.Today;
    public bool CanClaim => _repository != null && _attendance.CanClaim(Today);

    protected override void OnAwake()
    {
        // 기획 표와 기기 날짜 공급자를 준비한다.
        if (_rewardTable == null)
        {
            throw new InvalidOperationException("AttendanceRewardTableSO가 연결되지 않았습니다.");
        }

        _rewardTable.Validate();
        _dateProvider = new DeviceDateProvider();

        // 로그인 전에는 재화 매니저가 씬을 전환하므로 기본 상태만 준비한다.
        AccountManager account = AccountManager.Instance;
        if (account != null && account.IsLoggedIn)
        {
            _repository = new PlayerPrefsAttendanceRepository(account.Email);
        }

        _attendance = _repository?.Load() ?? new Attendance();
        _canClaimOnLastRefresh = CanClaim;
    }

    public Currency GetReward(int day)
    {
        // 화면이나 유스케이스에 해당 일차의 보상 값을 돌려준다.
        return _rewardTable.GetReward(day);
    }

    public (int CheckedCount, int? ClaimDay) GetDisplayState()
    {
        // 같은 날짜에서 체크 수와 받을 칸을 함께 계산한다.
        DateTime today = Today;
        return (_attendance.GetCheckedCount(today), _attendance.GetClaimDay(today));
    }

    public bool TryClaim(out Currency reward)
    {
        // 수령 한 번에 날짜를 한 번 읽고, 기록 전에 오늘 칸의 보상을 기억한다.
        reward = default;
        if (_repository == null)
        {
            return false;
        }

        DateTime today = Today;
        int? day = _attendance.GetClaimDay(today);
        if (!day.HasValue)
        {
            return false;
        }

        reward = GetReward(day.Value);

        // 수령을 먼저 저장해 다시 열어도 중복 지급하지 않는다.
        _attendance.TryClaim(today);
        _repository.Save(_attendance);
        _canClaimOnLastRefresh = false;
        OnAttendanceChanged?.Invoke();
        return true;
    }

    public void RefreshToday()
    {
        // 받을 수 있는 상태가 달라졌을 때 화면과 HUD를 한 번 갱신한다.
        bool canClaim = CanClaim;
        if (canClaim == _canClaimOnLastRefresh)
        {
            return;
        }

        _canClaimOnLastRefresh = canClaim;
        OnAttendanceChanged?.Invoke();
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        // 앱으로 돌아왔을 때만 날짜를 다시 확인한다.
        if (hasFocus && _attendance != null)
        {
            RefreshToday();
        }
    }
}
