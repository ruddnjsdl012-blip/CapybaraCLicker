using System;

namespace CitrusFarm.Domain
{
    // 서버가 알려 준 오늘의 출석과 룰렛 상태를 담는 값 객체.
    public class DailyStatus
    {
        public string Today { get; }

        // 지금까지 출석한 날의 수.
        public int AttendanceCount { get; }

        public bool CanClaimAttendance { get; }

        public int SpinsLeft { get; }

        public int SecondsToTomorrow { get; }

        public DailyStatus(string today, int attendanceCount, bool canClaimAttendance, int spinsLeft, int secondsToTomorrow)
        {
            // 서버가 준 값을 그대로 담는다.
            Today = today;
            AttendanceCount = Math.Max(0, attendanceCount);
            CanClaimAttendance = canClaimAttendance;
            SpinsLeft = Math.Max(0, spinsLeft);
            SecondsToTomorrow = Math.Max(0, secondsToTomorrow);
        }

        // 이번 주기에서 이미 받은 칸의 수.
        public int GetStampedCount(int cycleLength)
        {
            // 오늘 7일차를 받았으면 새 주기로 넘어가기 전이므로 모두 찬 채로 보여 준다.
            int stamped = AttendanceCount % cycleLength;
            return stamped == 0 && AttendanceCount > 0 && !CanClaimAttendance ? cycleLength : stamped;
        }
    }
}
