using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

// 로그인한 계정의 진행 데이터를 불러와 보관하고, 재화와 업그레이드 매니저에 같은 저장소를 넘기는 싱글톤 클래스.
public class PlayerDataManager : SingletonBehaviour<PlayerDataManager>
{
    // 골드처럼 자주 바뀌는 값을 모아서 저장하는 방식.
    private enum SaveMode
    {
        // 주기 저장: 3초마다 바뀐 데이터가 있으면 저장한다.
        Periodic,

        // 디바운스: 마지막 변경 후 3초가 지나면 저장한다.
        Debounce,
    }

    // 불러오기에 실패했을 때 다시 요청하는 횟수.
    private const int MaxRetryCount = 3;

    // 모아서 저장하는 간격(초).
    private const float SaveInterval = 3f;

    [SerializeField] private SaveMode _saveMode = SaveMode.Periodic;

    private ServerPlayerDataRepository _repository;
    private float _lastCheckTime;

    public ICurrencyRepository CurrencyRepository => _repository;
    public IUpgradeRepository UpgradeRepository => _repository;

    protected override void OnAwake()
    {
        // 씬이 바뀌어도 파괴되지 않게 한다.
        DontDestroyOnLoad(gameObject);
    }

    private void Update()
    {
        // 로그인 전이면 아무것도 하지 않는다.
        if (_repository == null)
        {
            return;
        }

        float now = Time.realtimeSinceStartup;

        if (_saveMode == SaveMode.Periodic)
        {
            // 주기 저장: 3초마다 확인해 바뀐 데이터가 있을 때만 보낸다.
            if (now - _lastCheckTime < SaveInterval)
            {
                return;
            }

            _lastCheckTime = now;
            if (_repository.HasChanges)
            {
                _repository.SendAsync().Forget();
            }

            return;
        }

        // 디바운스: 바뀐 데이터가 있고 마지막 변경 후 3초가 지났으면 보낸다.
        if (_repository.HasChanges && now - _repository.LastChangedTime >= SaveInterval)
        {
            _repository.SendAsync().Forget();
        }
    }

    public async UniTask LoadAsync()
    {
        // 데이터를 모두 읽은 뒤 두 매니저에 같은 저장소를 넘긴다.
        string token = AccountManager.Instance.AccessToken;
        ServerPlayerDataRepository repository = new ServerPlayerDataRepository(token);
        await LoadWithRetryAsync(repository);
        _repository = repository;
        _lastCheckTime = Time.realtimeSinceStartup;
    }

    private static async UniTask LoadWithRetryAsync(ServerPlayerDataRepository repository)
    {
        for (int retry = 0; ; retry++)
        {
            // 과제 · 재시도: 실패하면 3번까지 다시 요청한다. 그래도 실패하면 예외를 그대로 던진다.
            try
            {
                await repository.LoadAsync();
                return;
            }
            catch (InvalidOperationException exception) when (retry < MaxRetryCount)
            {
                Debug.LogWarning($"{exception.Message} 다시 요청합니다({retry + 1}/{MaxRetryCount}).");
            }

            // 과제 · 백오프: 다시 요청할 때마다 대기 시간을 1초 → 2초 → 4초로 늘린다.
            await UniTask.Delay(TimeSpan.FromSeconds(1 << retry), ignoreTimeScale: true);
        }
    }
}
