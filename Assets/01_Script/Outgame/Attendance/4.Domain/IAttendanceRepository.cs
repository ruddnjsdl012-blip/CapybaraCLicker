// 계정별 출석 상태를 읽고 기록하는 저장소의 약속.
public interface IAttendanceRepository
{
    Attendance Load();
    void Save(IReadOnlyAttendance attendance);
}
