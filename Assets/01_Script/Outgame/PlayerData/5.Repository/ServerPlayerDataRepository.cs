using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;

// 재화와 업그레이드를 진행 데이터 하나에 담아 서버의 /player API로 불러오고 저장하는 일반 클래스.
public class ServerPlayerDataRepository : ICurrencyRepository, IUpgradeRepository
{
    private PlayerData _data = new PlayerData();
    private readonly string _accessToken;

    // 서버에 아직 보내지 않은 변경이 있는지와, 마지막으로 바뀐 시각.
    public bool HasChanges { get; private set; }
    public float LastChangedTime { get; private set; }

    // 요청을 보내고 답을 기다리는 중인지와, 그사이에 다시 저장해 달라는 요청이 있었는지.
    private bool _isSending;
    private bool _sendAgain;

    public ServerPlayerDataRepository(string accessToken)
    {
        // 요청마다 함께 보낼 토큰을 기억한다.
        _accessToken = accessToken;
    }

    public async UniTask LoadAsync()
    {
        // 서버에 저장한 진행 데이터를 읽는다.
        ServerResponse response = await ServerApi.GetAsync("/player", _accessToken);

        // 불러오기에 실패하면 게임을 시작하지 않는다.
        if (!response.IsSuccess)
        {
            throw new InvalidOperationException($"진행 데이터를 불러오지 못했습니다. ({response.StatusCode})");
        }

        _data = JsonConvert.DeserializeObject<PlayerData>(response.Body);
    }

    public async UniTask SendAsync()
    {
        // 이미 보내는 중이면 끝난 뒤 한 번 더 보내게 한다. 먼저 보낸 옛 값이 나중에 도착해 새 값을 덮는 일을 막는다.
        if (_isSending)
        {
            _sendAgain = true;
            return;
        }

        _isSending = true;
        do
        {
            // 지금까지의 변경을 모두 담아 보낸다.
            _sendAgain = false;
            HasChanges = false;
            string json = JsonConvert.SerializeObject(_data);
            ServerResponse response = await ServerApi.PostAsync("/player", json, _accessToken);

            // 실패하면 변경을 남겨 두어 다음 주기에 다시 보낸다.
            if (!response.IsSuccess)
            {
                HasChanges = true;
                Debug.LogWarning($"진행 데이터를 저장하지 못했습니다. ({response.StatusCode})");
            }
        }
        while (_sendAgain);

        _isSending = false;
    }

    public Currency Load(CurrencyType type)
    {
        // 저장한 적이 없는 재화는 0부터 시작한다.
        return new Currency(type, _data.currencies.GetValueOrDefault(type));
    }

    public void Save(Currency currency)
    {
        _data.currencies[currency.Type] = currency.Amount;
        HasChanges = true;
        LastChangedTime = Time.realtimeSinceStartup;

        // 즉시 저장: 잃으면 안 되는 젬은 바로 보낸다. 골드는 PlayerDataManager가 모아서 보낸다.
        if (currency.Type == CurrencyType.Gem)
        {
            SendAsync().Forget();
        }
    }

    public int LoadLevel(UpgradeType type)
    {
        // 처음 구매하는 종류는 0레벨부터 시작한다.
        return _data.upgrades.GetValueOrDefault(type);
    }

    public void Save(Upgrade upgrade)
    {
        _data.upgrades[upgrade.Type] = upgrade.Level;
        HasChanges = true;
        LastChangedTime = Time.realtimeSinceStartup;

        // 즉시 저장: 재화만 빠지고 레벨을 잃는 일이 없게 바로 보낸다.
        SendAsync().Forget();
    }
}
