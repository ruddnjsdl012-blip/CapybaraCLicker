using System;
using System.Globalization;
using UnityEngine;

// 출석 두 값을 로그인 계정마다 PlayerPrefs에 저장한다.
public sealed class PlayerPrefsAttendanceRepository : IAttendanceRepository
{
    private const string DateFormat = "yyyy-MM-dd";

    private readonly string _countKey;
    private readonly string _dateKey;

    public PlayerPrefsAttendanceRepository(string email)
    {
        // 저장 키에 로그인한 이메일을 붙인다.
        if (string.IsNullOrEmpty(email))
        {
            throw new ArgumentException("이메일이 비어 있습니다.", nameof(email));
        }

        _countKey = email + "_Attendance_ClaimedCount";
        _dateKey = email + "_Attendance_LastClaimDate";
    }

    public Attendance Load()
    {
        // 저장한 적이 없으면 처음 출석 상태를 돌려준다.
        bool hasCount = PlayerPrefs.HasKey(_countKey);
        if (!hasCount && !PlayerPrefs.HasKey(_dateKey))
        {
            return new Attendance();
        }

        // 멀쩡한 칸 수와 날짜를 함께 읽을 수 있을 때만 복원한다.
        int count = PlayerPrefs.GetInt(_countKey, -1);
        string savedDate = PlayerPrefs.GetString(_dateKey, string.Empty);
        if (count == 0 && !PlayerPrefs.HasKey(_dateKey))
        {
            return new Attendance();
        }

        if (hasCount
            && DateTime.TryParseExact(savedDate, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date)
            && Attendance.IsValidState(count, date))
        {
            return new Attendance(count, date);
        }

        // 깨진 기록은 수령 전 기본 상태로 되돌리고 경고 한 줄만 남긴다.
        Debug.LogWarning("출석 저장을 읽을 수 없어 처음 출석 상태로 복원합니다.");
        return new Attendance();
    }

    public void Save(IReadOnlyAttendance attendance)
    {
        // 날짜가 없는 초기 상태와 날짜가 있는 수령 기록을 모두 표현한다.
        PlayerPrefs.SetInt(_countKey, attendance.ClaimedCount);
        if (attendance.LastClaimDate is DateTime date)
        {
            PlayerPrefs.SetString(_dateKey, date.ToString(DateFormat, CultureInfo.InvariantCulture));
        }
        else
        {
            PlayerPrefs.DeleteKey(_dateKey);
        }

        // 두 값을 함께 디스크에 기록한다.
        PlayerPrefs.Save();
    }
}
