using System;
using System.Collections.Generic;
using UnityEngine;

// 로그인 계정의 룰렛 기록을 불러오고 오늘의 남은 횟수, 상태, 칸을 알려 준다.
public sealed class RouletteManager : SingletonBehaviour<RouletteManager>
{
    [SerializeField] private RouletteTableSO _table;

    private RouletteSpins _spins;
    private IRouletteRepository _repository;
    private IDateProvider _dateProvider;

    // 기록이나 오늘 날짜가 바뀌면 알린다. 이슈 1에서는 선언만 하고 내지 않는다(이슈 2·3).
    public event Action OnRouletteChanged;

    // 지금 기록(_spins)을 읽기 전용으로 돌려준다.
    public IReadOnlyRouletteSpins State => _spins;

    // 테이블 연결 확인 → LogWarnings → DeviceDateProvider → 로그인 계정이면 저장소를 만들고 Load.
    protected override void OnAwake()
    {
        // 기획 표가 연결됐는지 확인하고 데이터 오류를 경고로 알린다.
        if (_table == null)
        {
            throw new InvalidOperationException("RouletteTableSO가 연결되지 않았습니다.");
        }

        _table.LogWarnings();

        // 기기 날짜 공급자를 준비한다.
        _dateProvider = new DeviceDateProvider();

        // 로그인 전에는 재화 매니저가 씬을 전환하므로 저장소 없이 기록 없는 상태로 둔다.
        AccountManager account = AccountManager.Instance;
        if (account != null && account.IsLoggedIn)
        {
            _repository = new PlayerPrefsRouletteRepository(account.Email);
        }

        _spins = _repository?.Load() ?? new RouletteSpins();
    }

    // 날짜 공급자의 오늘로 판정한다.
    public RouletteStatus GetStatus()
    {
        // 기기의 오늘 날짜로 돌릴 수 있는지 판정한다.
        return _spins.GetStatus(_dateProvider.Today);
    }

    public int GetRemaining()
    {
        // 기기의 오늘 날짜로 남은 횟수를 구한다.
        return _spins.GetRemaining(_dateProvider.Today);
    }

    // 테이블의 GetSlots()를 그대로 돌려준다.
    public IReadOnlyList<RouletteSlot> GetSlots()
    {
        // 데이터 오류를 보정한 6칸을 돌려준다.
        return _table.GetSlots();
    }
}
