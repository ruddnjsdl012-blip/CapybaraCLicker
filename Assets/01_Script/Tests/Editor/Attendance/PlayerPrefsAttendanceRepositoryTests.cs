using System;
using System.Globalization;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

// 계정별 출석 기록과 손상된 기록의 복원을 확인한다.
public class PlayerPrefsAttendanceRepositoryTests
{
    private static readonly DateTime Today = new DateTime(2026, 3, 5);
    private string _email;
    private string _countKey;
    private string _dateKey;
    private PlayerPrefsAttendanceRepository _repository;

    [SetUp]
    public void SetUp()
    {
        // 실제 계정과 겹치지 않는 키를 준비한다.
        _email = Guid.NewGuid() + "@attendance.test";
        _countKey = _email + "_Attendance_ClaimedCount";
        _dateKey = _email + "_Attendance_LastClaimDate";
        _repository = new PlayerPrefsAttendanceRepository(_email);
    }

    [TearDown]
    public void TearDown()
    {
        // 해당 테스트가 쓴 키만 지운다.
        PlayerPrefs.DeleteKey(_countKey);
        PlayerPrefs.DeleteKey(_dateKey);
        PlayerPrefs.Save();
    }

    [Test]
    public void 값이_없으면_경고_없이_처음_상태로_읽는다()
    {
        // 아직 저장하지 않은 계정의 상태를 읽는다.
        Attendance attendance = _repository.Load();
        Assert.That(attendance.ClaimedCount, Is.Zero);
        Assert.That(attendance.LastClaimDate, Is.Null);
        LogAssert.NoUnexpectedReceived();
    }

    [TestCase(null)]
    [TestCase("")]
    public void 이메일이_없으면_계정별_저장소를_만들지_않는다(string email)
    {
        // 저장 키에 붙일 이메일이 없는 상태를 거부한다.
        ArgumentException error = Assert.Throws<ArgumentException>(() => new PlayerPrefsAttendanceRepository(email));
        Assert.That(error.ParamName, Is.EqualTo("email"));
    }

    [TestCase(1)]
    [TestCase(3)]
    [TestCase(7)]
    public void 문화권과_무관하게_같은_계정의_값을_복원한다(int count)
    {
        // 날짜 형식이 다른 문화권으로 바꿔도 키와 문자열은 동일하다.
        CultureInfo original = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("ar-SA");
            _repository.Save(new Attendance(count, Today));
            Assert.That(PlayerPrefs.GetInt(_countKey), Is.EqualTo(count));
            Assert.That(PlayerPrefs.GetString(_dateKey), Is.EqualTo("2026-03-05"));
            Assert.That(_repository.Load().ClaimedCount, Is.EqualTo(count));
            Assert.That(_repository.Load().LastClaimDate, Is.EqualTo(Today));
            Attendance otherAttendance = new PlayerPrefsAttendanceRepository(_email + ".other").Load();
            Assert.That(otherAttendance.ClaimedCount, Is.Zero);
            Assert.That(otherAttendance.LastClaimDate, Is.Null);
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }

    [TestCase(8, "2026-03-05")]
    [TestCase(-1, "2026-03-05")]
    [TestCase(1, "not-a-date")]
    [TestCase(0, "2026-03-05")]
    [TestCase(2, null)]
    public void 손상된_조합이면_경고를_남기고_두_값을_비운다(int count, string date)
    {
        // 깨진 기록을 넣고 정상적인 첫 출석 상태로 복원되는지 확인한다.
        PlayerPrefs.SetInt(_countKey, count);
        if (date != null)
        {
            PlayerPrefs.SetString(_dateKey, date);
        }

        LogAssert.Expect(LogType.Warning, "출석 저장을 읽을 수 없어 처음 출석 상태로 복원합니다.");
        Attendance attendance = _repository.Load();
        Assert.That(attendance.ClaimedCount, Is.Zero);
        Assert.That(attendance.LastClaimDate, Is.Null);
        LogAssert.NoUnexpectedReceived();
    }
}
