using System;
using System.Globalization;
using UnityEngine;

// 룰렛 횟수 기록 두 값을 로그인 계정마다 PlayerPrefs에 저장한다.
public sealed class PlayerPrefsRouletteRepository : IRouletteRepository
{
    private const string DateFormat = "yyyy-MM-dd";

    // {이메일}_Roulette_UsedCount(int), {이메일}_Roulette_LastSpinDate(yyyy-MM-dd, InvariantCulture)
    private readonly string _countKey;
    private readonly string _dateKey;

    // 저장 키에 이메일을 붙인다. 이메일이 비어 있으면 ArgumentException.
    public PlayerPrefsRouletteRepository(string email)
    {
        // 이메일이 비어 있으면 계정별 키를 만들 수 없다.
        if (string.IsNullOrEmpty(email))
        {
            throw new ArgumentException("이메일이 비어 있습니다.", nameof(email));
        }

        // 저장 키에 로그인한 이메일을 붙인다.
        _countKey = email + "_Roulette_UsedCount";
        _dateKey = email + "_Roulette_LastSpinDate";
    }

    // 키가 없으면 기록 없는 상태. 깨진 값이면 경고 한 줄을 남기고 기록 없는 상태.
    public RouletteSpins Load()
    {
        // 저장한 적이 없거나 기록 없는 상태(횟수 0, 날짜 키 없음)를 저장했으면 기록 없는 상태를 돌려준다.
        bool hasCount = PlayerPrefs.HasKey(_countKey);
        bool hasDate = PlayerPrefs.HasKey(_dateKey);
        int count = PlayerPrefs.GetInt(_countKey, -1);
        if (!hasDate && (!hasCount || count == 0))
        {
            return new RouletteSpins();
        }

        // 횟수와 날짜를 함께 읽을 수 있고 성립하는 상태일 때만 복원한다.
        string savedDate = PlayerPrefs.GetString(_dateKey, string.Empty);
        if (hasCount
            && DateTime.TryParseExact(savedDate, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date)
            && RouletteSpins.IsValidState(count, date))
        {
            return new RouletteSpins(count, date);
        }

        // 깨진 기록은 키를 그대로 두고 경고 한 줄과 기록 없는 상태로 처리한다.
        Debug.LogWarning("룰렛 저장을 읽을 수 없어 처음 상태로 복원합니다.");
        return new RouletteSpins();
    }

    // 횟수와 날짜를 쓰고(날짜가 없으면 날짜 키를 지운다) PlayerPrefs.Save()를 부른다.
    public void Save(RouletteSpins spins)
    {
        // 횟수를 쓰고, 날짜는 있으면 yyyy-MM-dd로 쓰고 없으면 키를 지운다.
        PlayerPrefs.SetInt(_countKey, spins.UsedCount);
        if (spins.LastSpinDate is DateTime date)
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
