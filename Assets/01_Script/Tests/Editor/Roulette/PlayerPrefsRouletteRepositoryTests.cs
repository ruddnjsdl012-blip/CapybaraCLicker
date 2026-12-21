using System;
using System.Globalization;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

// 계정별 룰렛 횟수 기록의 저장, 복원과 깨진 기록의 처리를 확인한다.
public class PlayerPrefsRouletteRepositoryTests
{
    private static readonly DateTime Today = new DateTime(2026, 3, 5);
    private string _email;
    private string _countKey;
    private string _dateKey;

    [SetUp]
    public void SetUp()
    {
        // 실제 계정과 겹치지 않는 이메일과 키를 준비한다.
        _email = Guid.NewGuid() + "@roulette.test";
        _countKey = _email + "_Roulette_UsedCount";
        _dateKey = _email + "_Roulette_LastSpinDate";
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
    public void 키가_없는_새_이메일이면_0회_날짜_없음을_돌려준다()
    {
        // 준비: 아직 저장하지 않은 이메일로 저장소를 만든다.
        var repository = new PlayerPrefsRouletteRepository(_email);

        // 실행: 기록을 읽는다.
        RouletteSpins spins = repository.Load();

        // 확인: 기록 없는 상태다.
        Assert.That(spins.UsedCount, Is.EqualTo(0));
        Assert.That(spins.LastSpinDate, Is.Null);
    }

    [Test]
    public void 키가_없는_새_이메일이면_경고를_남기지_않는다()
    {
        // 준비: 아직 저장하지 않은 이메일로 저장소를 만든다.
        var repository = new PlayerPrefsRouletteRepository(_email);

        // 실행: 기록을 읽는다.
        repository.Load();

        // 확인: 아무 로그도 남지 않았다.
        LogAssert.NoUnexpectedReceived();
    }

    [Test]
    public void Save_2회와_오늘을_저장하면_이메일_Roulette_UsedCount에_정수_2_이메일_Roulette_LastSpinDate에_2026_03_05가_들어간다()
    {
        // 준비: 저장소를 만든다.
        var repository = new PlayerPrefsRouletteRepository(_email);

        // 실행: 2회와 오늘을 저장한다.
        repository.Save(new RouletteSpins(2, Today));

        // 확인: 이메일을 붙인 두 키에 정수 횟수와 yyyy-MM-dd 날짜가 들어간다.
        Assert.That(PlayerPrefs.GetInt(_countKey), Is.EqualTo(2));
        Assert.That(PlayerPrefs.GetString(_dateKey), Is.EqualTo("2026-03-05"));
    }

    [Test]
    public void Load_2회와_오늘을_저장한_이메일로_새_저장소를_만들어_Load하면_2회와_2026_03_05다()
    {
        // 준비: 2회와 오늘을 저장한다.
        new PlayerPrefsRouletteRepository(_email).Save(new RouletteSpins(2, Today));

        // 실행: 같은 이메일로 새 저장소를 만들어 읽는다.
        RouletteSpins spins = new PlayerPrefsRouletteRepository(_email).Load();

        // 확인: 저장한 횟수와 날짜를 그대로 읽는다.
        Assert.That(spins.UsedCount, Is.EqualTo(2));
        Assert.That(spins.LastSpinDate, Is.EqualTo(new DateTime(2026, 3, 5)));
    }

    [Test]
    public void 이메일_A에_2회와_오늘을_저장해도_다른_이메일_B로_Load하면_0회_날짜_없음이다()
    {
        // 준비: 이메일 A에 2회와 오늘을 저장한다.
        new PlayerPrefsRouletteRepository(_email).Save(new RouletteSpins(2, Today));

        // 실행: 다른 이메일 B로 읽는다.
        RouletteSpins spins = new PlayerPrefsRouletteRepository(_email + ".other").Load();

        // 확인: B는 기록 없는 상태다.
        Assert.That(spins.UsedCount, Is.EqualTo(0));
        Assert.That(spins.LastSpinDate, Is.Null);
    }

    [Test]
    public void 현재_문화권이_ar_SA여도_날짜_키에_2026_03_05를_쓴다()
    {
        // 준비: 날짜 형식이 다른 문화권으로 바꾼다.
        CultureInfo original = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("ar-SA");
            var repository = new PlayerPrefsRouletteRepository(_email);

            // 실행: 2회와 오늘을 저장한다.
            repository.Save(new RouletteSpins(2, Today));

            // 확인: 문화권과 관계없이 yyyy-MM-dd로 쓴다.
            Assert.That(PlayerPrefs.GetString(_dateKey), Is.EqualTo("2026-03-05"));
        }
        finally
        {
            // 원래 문화권으로 되돌린다.
            CultureInfo.CurrentCulture = original;
        }
    }

    [Test]
    public void 현재_문화권이_ar_SA일_때_3회와_오늘을_저장하고_Load하면_3회와_2026_03_05다()
    {
        // 준비: 날짜 형식이 다른 문화권으로 바꾼다.
        CultureInfo original = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("ar-SA");
            var repository = new PlayerPrefsRouletteRepository(_email);

            // 실행: 3회와 오늘을 저장하고 읽는다.
            repository.Save(new RouletteSpins(3, Today));
            RouletteSpins spins = repository.Load();

            // 확인: 저장한 횟수와 날짜를 그대로 읽는다.
            Assert.That(spins.UsedCount, Is.EqualTo(3));
            Assert.That(spins.LastSpinDate, Is.EqualTo(new DateTime(2026, 3, 5)));
        }
        finally
        {
            // 원래 문화권으로 되돌린다.
            CultureInfo.CurrentCulture = original;
        }
    }

    [Test]
    public void Save_2회와_오늘을_저장한_뒤_0회_날짜_없음을_저장하면_이메일_Roulette_LastSpinDate_키가_없다()
    {
        // 준비: 2회와 오늘을 저장한다.
        var repository = new PlayerPrefsRouletteRepository(_email);
        repository.Save(new RouletteSpins(2, Today));

        // 실행: 기록 없는 상태를 저장한다.
        repository.Save(new RouletteSpins(0, null));

        // 확인: 날짜 키를 지운다.
        Assert.That(PlayerPrefs.HasKey(_dateKey), Is.False);
    }

    [Test]
    public void 횟수_키가_0이고_날짜_키가_없으면_깨진_값으로_보지_않아_경고를_남기지_않는다()
    {
        // 준비: 횟수 키만 0으로 넣는다.
        PlayerPrefs.SetInt(_countKey, 0);
        var repository = new PlayerPrefsRouletteRepository(_email);

        // 실행: 기록을 읽는다.
        repository.Load();

        // 확인: 아무 로그도 남지 않았다.
        LogAssert.NoUnexpectedReceived();
    }

    [TestCase(null)]
    [TestCase("")]
    public void 이메일이_null이나_빈_글자면_ParamName이_email인_ArgumentException을_던진다(string email)
    {
        // 실행과 확인: 비어 있는 이메일은 ParamName이 email인 ArgumentException을 던진다.
        ArgumentException error = Assert.Throws<ArgumentException>(() => new PlayerPrefsRouletteRepository(email));
        Assert.That(error.ParamName, Is.EqualTo("email"));
    }

    [TestCase(4)]
    [TestCase(-1)]
    public void 저장_값이_횟수_4_날짜_2026_03_05_또는_횟수_음수_1_날짜_2026_03_05면_0회_날짜_없음을_돌려준다(int count)
    {
        // 준비: 범위 밖 횟수와 날짜를 넣는다.
        PlayerPrefs.SetInt(_countKey, count);
        PlayerPrefs.SetString(_dateKey, "2026-03-05");
        var repository = new PlayerPrefsRouletteRepository(_email);

        // 실행: 기록을 읽는다.
        RouletteSpins spins = repository.Load();

        // 확인: 기록 없는 상태로 복원한다.
        Assert.That(spins.UsedCount, Is.EqualTo(0));
        Assert.That(spins.LastSpinDate, Is.Null);
    }

    [Test]
    public void 저장_값이_횟수_2_날짜_not_a_date면_0회_날짜_없음을_돌려준다()
    {
        // 준비: 읽을 수 없는 날짜를 넣는다.
        PlayerPrefs.SetInt(_countKey, 2);
        PlayerPrefs.SetString(_dateKey, "not-a-date");
        var repository = new PlayerPrefsRouletteRepository(_email);

        // 실행: 기록을 읽는다.
        RouletteSpins spins = repository.Load();

        // 확인: 기록 없는 상태로 복원한다.
        Assert.That(spins.UsedCount, Is.EqualTo(0));
        Assert.That(spins.LastSpinDate, Is.Null);
    }

    [TestCase(0, "2026-03-05")]
    [TestCase(2, null)]
    [TestCase(null, "2026-03-05")]
    public void 저장_값이_횟수_0_날짜_2026_03_05_횟수_2_날짜_키_없음_횟수_키_없음_날짜_2026_03_05_가운데_하나면_0회_날짜_없음을_돌려준다(int? count, string date)
    {
        // 준비: 횟수와 날짜 유무가 맞지 않는 값을 넣는다.
        SetSavedValues(count, date);
        var repository = new PlayerPrefsRouletteRepository(_email);

        // 실행: 기록을 읽는다.
        RouletteSpins spins = repository.Load();

        // 확인: 기록 없는 상태로 복원한다.
        Assert.That(spins.UsedCount, Is.EqualTo(0));
        Assert.That(spins.LastSpinDate, Is.Null);
    }

    [TestCase(4, "2026-03-05")]
    [TestCase(-1, "2026-03-05")]
    [TestCase(2, "not-a-date")]
    [TestCase(0, "2026-03-05")]
    [TestCase(2, null)]
    [TestCase(null, "2026-03-05")]
    public void 예외_13부터_15의_저장_값마다_경고_룰렛_저장을_읽을_수_없어_처음_상태로_복원합니다를_한_줄만_남긴다(int? count, string date)
    {
        // 준비: 깨진 저장 값을 넣고 남을 경고 한 줄을 기대한다.
        SetSavedValues(count, date);
        var repository = new PlayerPrefsRouletteRepository(_email);
        LogAssert.Expect(LogType.Warning, "룰렛 저장을 읽을 수 없어 처음 상태로 복원합니다.");

        // 실행: 기록을 읽는다.
        repository.Load();

        // 확인: 기대한 경고 한 줄 말고는 로그가 없다.
        LogAssert.NoUnexpectedReceived();
    }

    private void SetSavedValues(int? count, string date)
    {
        // 값이 있는 키만 넣는다. 없는 값은 키를 만들지 않는다.
        if (count.HasValue)
        {
            PlayerPrefs.SetInt(_countKey, count.Value);
        }

        if (date != null)
        {
            PlayerPrefs.SetString(_dateKey, date);
        }
    }
}
