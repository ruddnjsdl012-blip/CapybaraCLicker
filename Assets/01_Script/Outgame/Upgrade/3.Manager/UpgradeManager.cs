using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

// 다섯 종류의 업그레이드를 서버의 기획 값으로 만들어 들고, 레벨 올리기를 맡는 싱글톤 클래스.
public class UpgradeManager : SingletonBehaviour<UpgradeManager>
{
    private const string SpecTablePath = "/tables/upgrade_spec";

    [SerializeField] private UpgradeSpecTableSO _specTable;

    private Upgrade[] _upgrades;

    private IUpgradeRepository _repository;

    // 레벨이 오르거나 기획 값이 서버 값으로 바뀔 때 바뀐 뒤의 업그레이드를 담아 호출되는 이벤트.
    public event Action<IReadOnlyUpgrade> OnUpgradeChanged;

    // 클릭 파워: (1 + 귤 간식) × (1 + 온천 힐링 / 100) × (1 + 황금 카피바라 / 100). 읽을 때마다 계산한다.
    public double ClickPower =>
        (1 + Get(UpgradeType.ClickFlat).Effect)
        * (1 + Get(UpgradeType.ClickPercent).Effect / 100)
        * (1 + Get(UpgradeType.AllPercent).Effect / 100);

    // 자동 파워: (1 + 오리 친구) × (1 + 카피바라 모자 / 100) × (1 + 황금 카피바라 / 100). 읽을 때마다 계산한다.
    public double AutoPower =>
        (1 + Get(UpgradeType.AutoFlat).Effect)
        * (1 + Get(UpgradeType.AutoPercent).Effect / 100)
        * (1 + Get(UpgradeType.AllPercent).Effect / 100);

    protected override void OnAwake()
    {
        // 표가 없으면 만들 수 없다.
        if (_specTable == null)
        {
            throw new InvalidOperationException("UpgradeSpecTableSO가 연결되지 않았습니다.");
        }

        // 로그인할 때 서버에서 받아 둔 저장소를 쓴다. 로그인 직전에는 기본 레벨로 초기화한다.
        AccountManager account = AccountManager.Instance;
        if (account != null && account.IsLoggedIn)
        {
            _repository = PlayerDataManager.Instance.UpgradeRepository;
        }

        // 서버의 답이 오기 전에도 화면을 그릴 수 있게 SO의 기획 값으로 먼저 만든다.
        _upgrades = CreateUpgrades(_specTable.Specs, _repository);

        // 업그레이드를 만들면서 서버에 기획 값을 요청한다.
        LoadServerSpecsAsync().Forget();
    }

    // 서버의 기획 값을 DTO로 읽어 업그레이드를 다시 만든다. 받지 못하면 경고를 남기고 SO의 기획 값을 그대로 쓴다.
    private async UniTaskVoid LoadServerSpecsAsync()
    {
        ServerResponse response = await ServerApi.GetAsync(SpecTablePath);

        // 답이 오기 전에 씬 전환 등으로 파괴됐으면 아무것도 하지 않는다.
        if (this == null)
        {
            return;
        }

        // 요청에 실패했으면 SO의 기획 값을 쓴다.
        if (!response.IsSuccess)
        {
            Debug.LogWarning($"업그레이드 기획 값을 서버에서 받지 못해 SO의 값을 씁니다(상태 {response.StatusCode}).");
            return;
        }

        // JSON을 읽지 못했으면 SO의 기획 값을 쓴다.
        UpgradeSpecTableDTO table = null;
        try
        {
            table = JsonUtility.FromJson<UpgradeSpecTableDTO>(response.Body);
        }
        catch (ArgumentException)
        {
        }

        // specs가 비었으면 SO의 기획 값을 쓴다.
        if (table == null || table.specs == null || table.specs.Count == 0)
        {
            Debug.LogWarning("서버의 업그레이드 기획 값을 읽지 못했거나 비어 있어 SO의 값을 씁니다.");
            return;
        }

        // DTO 목록으로 업그레이드를 다시 만든다. 레벨은 저장소에서 다시 읽으므로 그사이에 산 레벨도 남는다.
        try
        {
            _upgrades = CreateUpgrades(table.specs, _repository);
        }
        catch (Exception exception) when (exception is ArgumentException || exception is InvalidOperationException)
        {
            Debug.LogWarning($"서버의 업그레이드 기획 값이 올바르지 않아 SO의 값을 씁니다: {exception.Message}");
            return;
        }

        // 서버 기획 값으로 바꿨으니 줄마다 화면에 알린다.
        foreach (Upgrade upgrade in _upgrades)
        {
            OnUpgradeChanged?.Invoke(upgrade);
        }
    }

    public IReadOnlyUpgrade Get(UpgradeType type)
    {
        // 해당 종류의 업그레이드를 읽기 전용으로 돌려준다.
        return _upgrades[(int)type];
    }

    public bool TryLevelUp(UpgradeType type)
    {
        // 해당 종류의 레벨을 올린다. 최대 레벨이면 알리지 않고 끝낸다.
        Upgrade upgrade = _upgrades[(int)type];
        if (_repository == null || !upgrade.TryLevelUp())
        {
            return false;
        }

        // 오른 종류의 레벨만 저장한다.
        _repository.Save(upgrade);

        // 오른 뒤의 업그레이드를 구독자에게 알린다.
        OnUpgradeChanged?.Invoke(upgrade);
        return true;
    }

    private static Upgrade[] CreateUpgrades(IReadOnlyList<IUpgradeSpecData> specs, IUpgradeRepository repository)
    {
        // 표의 줄마다 저장된 레벨의 업그레이드를 종류 칸에 넣으며 겹친 종류를 모은다.
        Upgrade[] upgrades = new Upgrade[Enum.GetValues(typeof(UpgradeType)).Length];
        List<string> duplicated = new List<string>();
        for (int i = 0; i < specs.Count; i++)
        {
            // 저장된 레벨을 불러와 0부터 최대 레벨 사이로 자른다.
            IUpgradeSpecData spec = specs[i];
            int level = Math.Clamp(repository?.LoadLevel(spec.Type) ?? 0, 0, Math.Max(0, spec.MaxLevel));

            Upgrade upgrade = new Upgrade(spec, level);
            int index = (int)upgrade.Type;
            if (upgrades[index] != null)
            {
                duplicated.Add(upgrade.Type.ToString());
                continue;
            }

            upgrades[index] = upgrade;
        }

        // 비어 있는 칸의 종류를 빠진 종류로 모은다.
        List<string> missing = new List<string>();
        for (int i = 0; i < upgrades.Length; i++)
        {
            if (upgrades[i] == null)
            {
                missing.Add(((UpgradeType)i).ToString());
            }
        }

        // 빠졌거나 겹친 종류가 있으면 무엇인지 적어 예외를 던진다.
        if (missing.Count > 0 || duplicated.Count > 0)
        {
            throw new InvalidOperationException(
                $"업그레이드 표에는 다섯 종류가 한 번씩 있어야 합니다. 빠진 종류: [{string.Join(", ", missing)}], 겹친 종류: [{string.Join(", ", duplicated)}]");
        }

        return upgrades;
    }
}
