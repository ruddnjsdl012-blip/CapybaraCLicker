using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

// 로그인 계정의 출석 상태를 불러와 서버의 보상표로 출석을 만들고, 수령과 날짜 갱신을 알린다.
public sealed class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    private const string RewardTablePath = "/tables/attendance_reward";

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

        // 서버의 답이 오기 전에도 화면을 그릴 수 있게 SO의 보상을 먼저 넣는다.
        _attendance.SetRewards(_rewardTable.Rewards);
        _canClaimOnLastRefresh = CanClaim;

        // 출석을 만들면서 서버에 보상표를 요청한다.
        LoadServerRewardsAsync().Forget();
    }

    // 서버의 보상표를 DTO로 읽어 출석의 보상을 바꾼다. 받지 못하면 경고를 남기고 SO의 보상을 그대로 쓴다.
    private async UniTaskVoid LoadServerRewardsAsync()
    {
        ServerResponse response = await ServerApi.GetAsync(RewardTablePath);

        // 답이 오기 전에 씬 전환 등으로 파괴됐으면 아무것도 하지 않는다.
        if (this == null)
        {
            return;
        }

        // 요청에 실패했으면 SO의 보상을 쓴다.
        if (!response.IsSuccess)
        {
            Debug.LogWarning($"출석 보상표를 서버에서 받지 못해 SO의 보상을 씁니다(상태 {response.StatusCode}).");
            return;
        }

        // JSON을 읽지 못했으면 SO의 보상을 쓴다.
        AttendanceRewardTableDTO table = null;
        try
        {
            table = JsonUtility.FromJson<AttendanceRewardTableDTO>(response.Body);
        }
        catch (ArgumentException)
        {
        }

        if (table == null)
        {
            Debug.LogWarning("출석 보상표 JSON을 읽지 못해 SO의 보상을 씁니다.");
            return;
        }

        // rewards가 비었으면 SO의 보상을 쓴다.
        if (table.rewards == null || table.rewards.Count == 0)
        {
            Debug.LogWarning("서버의 출석 보상표가 비어 있어 SO의 보상을 씁니다.");
            return;
        }

        // DTO 목록으로 보상을 바꾼다. 모르는 재화 이름이 있으면 Attendance가 예외로 알린다.
        try
        {
            _attendance.SetRewards(table.rewards);
        }
        catch (ArgumentException exception)
        {
            Debug.LogWarning($"서버의 출석 보상표가 올바르지 않아 SO의 보상을 씁니다: {exception.Message}");
            return;
        }

        // 서버 보상표로 바꿨으니 화면과 HUD에 알린다.
        OnAttendanceChanged?.Invoke();
    }

    public Currency GetReward(int day)
    {
        // 출석이 들고 있는 보상(서버 표 또는 SO)을 돌려준다.
        return _attendance.GetReward(day);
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
