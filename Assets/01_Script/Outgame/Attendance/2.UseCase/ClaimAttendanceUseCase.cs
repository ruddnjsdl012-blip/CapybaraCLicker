// 출석 기록을 먼저 남긴 뒤 그 칸의 보상을 재화에 더한다.
public sealed class ClaimAttendanceUseCase
{
    public bool CanExecute()
    {
        // 로그인 상태의 출석 매니저에게 받을 수 있는지 확인한다.
        AttendanceManager attendance = AttendanceManager.Instance;
        return attendance != null && attendance.CanClaim;
    }

    public void Execute()
    {
        // 기록에 성공했을 때만 이미 기억해 둔 보상을 지급한다.
        AttendanceManager attendance = AttendanceManager.Instance;
        CurrencyManager currency = CurrencyManager.Instance;
        if (attendance != null && currency != null && attendance.TryClaim(out Currency reward))
        {
            currency.Add(reward);
        }
    }
}
