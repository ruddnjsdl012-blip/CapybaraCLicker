// 출석 보상 한 칸이 지키는 약속. SO의 기획 값(AttendanceRewardSpec)과 서버의 DTO(AttendanceRewardDTO)가 함께 지킨다.
public interface IAttendanceRewardData
{
    // 재화 종류
    CurrencyType Type { get; }

    // 금액
    double Amount { get; }
}
