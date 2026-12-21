# 이슈 1. 룰렛 창을 열어 휠과 남은 횟수 보기 — 시그니처와 테스트 시나리오

근거: [이슈 목록](issues.md)의 이슈 1, [PRD](prd.md), [ADR](adr.md) 4장, [확정 스펙](spec-fixed.md). 구현 코드와 테스트 코드는 이 문서에 없다.

이번 이슈는 읽기 경로만 만든다. 뽑기(`Pick`), 횟수 차감(`TryConsume`), 난수(`IRandomSource`), 결과(`RouletteSpinResult`), `SpinRouletteUseCase`, 회전 연출은 이슈 2에서 만든다. 날짜가 바뀔 때의 갱신(`Update`)은 이슈 3에서 만든다. 선행 작업인 날짜 공급자 이동(`IDateProvider`, `DeviceDateProvider` → `Assets/01_Script/Core/Time`, `CapybaraClicker.Domain` asmref)은 커밋 `670d856`에서 끝났다. 이 이슈에서 다시 하지 않는다.

## 시그니처

### 새 파일

- `Assets/01_Script/Outgame/Roulette/4.Domain/CapybaraClicker.Domain.asmref`

```json
{"reference":"CapybaraClicker.Domain"}
```

- `Assets/01_Script/Outgame/Roulette/4.Domain/RouletteSlot.cs`

```csharp
using System;
using UnityEngine;

// 룰렛 한 칸의 재화 종류, 수량, 가중치를 담는다. 수량 0은 꽝, 음수는 벌칙이고 빈 칸 여부를 알려 준다.
[Serializable]
public struct RouletteSlot
{
    [SerializeField] private CurrencyType _type;
    [SerializeField] private double _amount;
    [SerializeField] private double _weight;

    // 직렬화하지 않는다. 표가 모자란 칸을 채울 때만 true다.
    private bool _isEmpty;

    // 빈 칸. 종류 젬, 수량 0, 가중치 0, IsEmpty true.
    public static RouletteSlot Empty { get; }

    public CurrencyType Type { get; }
    public double Amount { get; }
    public double Weight { get; }
    public bool IsEmpty { get; }

    // 값을 검사하지 않고 그대로 담는다. IsEmpty는 false다.
    public RouletteSlot(CurrencyType type, double amount, double weight);
}
```

- `Assets/01_Script/Outgame/Roulette/4.Domain/RouletteTableSO.cs`

```csharp
using System.Collections.Generic;
using UnityEngine;

// 룰렛 칸 목록을 들고, 데이터 오류를 보정한 6칸과 경고를 맡는 기획 값 표.
[CreateAssetMenu(fileName = "RouletteTable", menuName = "CapybaraClicker/Roulette Table")]
public sealed class RouletteTableSO : ScriptableObject
{
    public const int SlotCount = 6;

    [SerializeField] private RouletteSlot[] _slots;

    // 항상 6칸을 새 목록으로 돌려준다. 앞 6개만 쓰고, 모자라면 Empty로 채우며, 음수 가중치는 0으로 바꾼다.
    public IReadOnlyList<RouletteSlot> GetSlots();

    // 데이터 오류마다 Debug.LogWarning을 한 줄씩 남긴다. 정상 데이터면 아무것도 남기지 않는다.
    public void LogWarnings();
}
```

- `Assets/01_Script/Outgame/Roulette/4.Domain/RouletteStatus.cs`

```csharp
// 오늘 룰렛을 돌릴 수 있는지를 나타낸다.
public enum RouletteStatus
{
    // 남은 횟수가 있다.
    Spinnable,
    // 오늘 3회를 모두 썼다.
    NoSpinsLeft,
    // 마지막으로 돌린 날짜가 오늘보다 뒤다(시계를 되돌림).
    BlockedFutureDate
}
```

- `Assets/01_Script/Outgame/Roulette/4.Domain/IReadOnlyRouletteSpins.cs`

```csharp
using System;

// 화면과 저장소에서 룰렛 횟수 기록을 읽는 약속.
public interface IReadOnlyRouletteSpins
{
    int UsedCount { get; }
    DateTime? LastSpinDate { get; }

    int GetRemaining(DateTime today);
    RouletteStatus GetStatus(DateTime today);
}
```

- `Assets/01_Script/Outgame/Roulette/4.Domain/RouletteSpins.cs`

```csharp
using System;

// 오늘 쓴 횟수와 마지막으로 돌린 날짜를 들고 하루 3회의 남은 횟수와 상태를 판정한다.
public sealed class RouletteSpins : IReadOnlyRouletteSpins
{
    public const int SpinsPerDay = 3;

    public int UsedCount { get; private set; }
    public DateTime? LastSpinDate { get; private set; }

    // 0~3회이고, 0회일 때만 날짜가 없는 상태만 받는다. 날짜의 시각은 버린다.
    public RouletteSpins(int usedCount = 0, DateTime? lastSpinDate = null);

    // 생성자가 받는 상태인지 예외 없이 알려 준다. 저장소가 깨진 값을 가릴 때 쓴다.
    public static bool IsValidState(int usedCount, DateTime? lastSpinDate);

    // 마지막 날짜가 오늘이면 3 - 사용 횟수, 과거이거나 없으면 3, 미래면 0.
    public int GetRemaining(DateTime today);

    // 미래 날짜면 BlockedFutureDate, 남은 횟수가 0이면 NoSpinsLeft, 아니면 Spinnable.
    public RouletteStatus GetStatus(DateTime today);
}
```

- `Assets/01_Script/Outgame/Roulette/4.Domain/IRouletteRepository.cs`

```csharp
// 계정별 룰렛 횟수 기록을 읽고 기록하는 저장소의 약속.
public interface IRouletteRepository
{
    RouletteSpins Load();
    void Save(RouletteSpins spins);
}
```

- `Assets/01_Script/Outgame/Roulette/5.Repository/CapybaraClicker.Roulette.Persistence.asmdef`

```json
{
  "name": "CapybaraClicker.Roulette.Persistence",
  "references": ["CapybaraClicker.Domain"]
}
```

- `Assets/01_Script/Outgame/Roulette/5.Repository/PlayerPrefsRouletteRepository.cs`

```csharp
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
    public PlayerPrefsRouletteRepository(string email);

    // 키가 없으면 기록 없는 상태. 깨진 값이면 경고 한 줄을 남기고 기록 없는 상태.
    public RouletteSpins Load();

    // 횟수와 날짜를 쓰고(날짜가 없으면 날짜 키를 지운다) PlayerPrefs.Save()를 부른다.
    public void Save(RouletteSpins spins);
}
```

- `Assets/01_Script/Outgame/Roulette/3.Manager/RouletteManager.cs`

```csharp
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
    public IReadOnlyRouletteSpins State { get; }

    // 테이블 연결 확인 → LogWarnings → DeviceDateProvider → 로그인 계정이면 저장소를 만들고 Load.
    protected override void OnAwake();

    // 날짜 공급자의 오늘로 판정한다.
    public RouletteStatus GetStatus();
    public int GetRemaining();

    // 테이블의 GetSlots()를 그대로 돌려준다.
    public IReadOnlyList<RouletteSlot> GetSlots();
}
```

- `Assets/01_Script/UI/Roulette/UI_RouletteButton.cs`

```csharp
using UnityEngine;
using UnityEngine.UI;

// HUD 룰렛 버튼으로 룰렛 창을 열고 남은 횟수가 있는지 RedDot으로 보인다.
public sealed class UI_RouletteButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private GameObject _redDot;
    [SerializeField] private UI_RoulettePopup _popup;

    // 버튼에 _popup.Open을 연결하고, RedDot을 남은 횟수가 1 이상일 때만 켠다.
    private void Start();

    // 버튼 연결을 해제한다.
    private void OnDestroy();
}
```

- `Assets/01_Script/UI/Roulette/UI_RoulettePopup.cs`

```csharp
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 룰렛 창의 휠 칸 숫자와 남은 횟수, 돌리기 버튼, 안내 문구를 그리고 닫기 버튼을 연결한다.
public sealed class UI_RoulettePopup : MonoBehaviour
{
    [SerializeField] private RectTransform _wheel;          // Wheel
    [SerializeField] private TMP_Text[] _amountTexts;       // Amount0~5 순서
    [SerializeField] private TMP_Text _remainingText;       // RemainingText
    [SerializeField] private TMP_Text _messageText;         // MessageText
    [SerializeField] private Button _spinButton;            // SpinButton
    [SerializeField] private Button _closeButton;           // CloseButton

    // CloseButton에 Close를 연결한다. 처음 꺼져 있으므로 첫 Open 때 불린다.
    private void Awake();

    // CloseButton 연결을 해제한다.
    private void OnDestroy();

    // 창을 켜고, 휠을 기본 각도로 돌려놓고, 칸 숫자·남은 횟수·SpinButton·문구를 그린다.
    public void Open();

    // 창을 끈다.
    private void Close();
}
```

- 테스트: `Assets/01_Script/Tests/Editor/Roulette/RouletteSpinsTests.cs`, `RouletteTableTests.cs`, `PlayerPrefsRouletteRepositoryTests.cs`

### 기존 변경

- `Assets/01_Script/Tests/Editor/CapybaraClicker.EditModeTests.asmdef`: `references`에 `CapybaraClicker.Roulette.Persistence`를 더한다. 저장소 테스트가 `PlayerPrefsRouletteRepository`를 쓰기 때문이다. Domain 타입은 이미 참조하는 `CapybaraClicker.Domain`으로 쓴다.

코드 밖의 연결(화면 연결 단계, 이슈 설명대로):

- `Assets/07_Data/RouletteTable.asset`을 만든다. 6칸 모두 젬이고, 수량은 1·2·3·5·10·30, 가중치는 35·25·20·12·6·2다.
- `GameScene`의 `--- Manager ---` 아래에 `RouletteManager`를 두고 `_table`에 에셋을 연결한다.
- HUD에 `UI_RouletteButton`을 두고 `Button`, `RedDot`, 팝업을 연결한다. 지금 HUD와 `GameScene`에는 `UI_RouletteButton`이 없다.
- `UI_RoulettePopup`은 꺼진 채로 `--- UI ---`의 HUD 안에 둔다. 지금은 꺼진 채(커밋 `e5ffee7`)로 HUD가 아니라 `--- UI ---` 바로 아래에 있다. 출석 창(`UI_AttendancePopup`)은 HUD 안에 있다. 그런 다음 `Wheel`, `Amount0~5`, `RemainingText`, `MessageText`, `SpinButton`, `CloseButton`을 연결한다.
- 프리팹의 자식 이름이 맞는지 확인했다.
  - `UI_RoulettePopup/Panel` 아래: `Art`(Wheel 아래), `TitleRibbon`, `Title`, `TitleIcon`, `Wheel`, `Ring`, `Hub`, `Pin`, `Amount0~5`·`GemIcon0~5`(Wheel 아래), `SpinButton/Label`, `RemainingText`, `MessageText`, `CloseButton`
  - `UI_RouletteButton` 아래: `Icon`, `RedDot`(프리팹에서 꺼져 있음)
  - `Wheel`의 Z 회전은 프리팹에서 0이다.

### 실패하는 경우

| 대상 | 조건 | 동작 |
| --- | --- | --- |
| `RouletteSlot` 생성자 | 수량이 0이나 음수, 가중치가 음수 | 값을 돌려준다. 검사하지 않고 그대로 담으며 `IsEmpty`는 `false`다. 보정과 경고는 표가 맡는다 |
| `RouletteTableSO.GetSlots` | 항목이 6개보다 많다 | 값을 돌려준다. 앞 6개만 같은 순서로 담은 6칸이다 |
| `RouletteTableSO.GetSlots` | 항목이 1~5개다 | 값을 돌려준다. 항목 뒤를 `RouletteSlot.Empty`로 채운 6칸이다 |
| `RouletteTableSO.GetSlots` | 항목이 없다(빈 배열, `_slots`가 `null`) | 값을 돌려준다. `Empty` 6칸이다 |
| `RouletteTableSO.GetSlots` | 앞 6개 가운데 가중치가 음수인 칸이 있다 | 값을 돌려준다. 그 칸만 가중치를 0으로 바꾸고 종류와 수량은 그대로다. 에셋의 값은 바꾸지 않는다 |
| `RouletteTableSO.GetSlots` | 수량이 0이나 음수다 | 값을 돌려준다. 수량은 그대로이고 빈 칸이 아니다(꽝·벌칙 칸) |
| `RouletteTableSO.GetSlots` | 가중치 합이 0이다 | 값을 돌려준다. 가중치를 고치지 않는다. 같은 확률 뽑기는 이슈 2의 `Pick`이 맡는다 |
| `RouletteTableSO.LogWarnings` | 항목이 6개보다 많다 | 경고 한 줄: 「룰렛 표의 항목이 {n}개라 앞의 6개만 씁니다.」 |
| `RouletteTableSO.LogWarnings` | 항목이 1~5개다 | 경고 한 줄: 「룰렛 표의 항목이 {n}개라 {6 - n}칸을 빈 칸으로 둡니다.」 |
| `RouletteTableSO.LogWarnings` | 항목이 없다 | 경고 한 줄: 「룰렛 표에 항목이 없어 돌려도 아무 일도 일어나지 않습니다.」 가중치 합 경고는 따로 남기지 않는다 |
| `RouletteTableSO.LogWarnings` | 앞 6개 가운데 가중치가 음수인 칸이 있다 | 그런 칸마다 경고 한 줄: 「룰렛 {i}번 칸: 가중치가 음수라 0으로 봅니다.」 `i`는 0부터이고 `Amount{i}`와 같은 번호다 |
| `RouletteTableSO.LogWarnings` | 항목이 1개 이상이고, 보정한 가중치를 빈 칸이 아닌 칸끼리 더하면 0이다 | 경고 한 줄: 「룰렛 표의 가중치 합이 0이라 빈 칸이 아닌 칸끼리 같은 확률로 뽑습니다.」 |
| `RouletteTableSO.LogWarnings` | 문제가 여럿이다 | 문제마다 한 줄씩 남긴다. 순서는 항목 수, 칸 번호 순서의 음수 가중치, 가중치 합이다 |
| `RouletteTableSO.LogWarnings` | 위 오류가 없다. 수량이 0이나 음수인 칸이 있어도 같다 | 아무 일도 하지 않는다. 경고를 남기지 않는다 |
| `RouletteSpins` 생성자 | `usedCount`가 0보다 작거나 3보다 크다 | `ArgumentOutOfRangeException`을 던진다. `ParamName`은 `usedCount`이고, 메시지는 「사용 횟수는 0~3이어야 합니다.」다. 날짜 조합보다 먼저 본다 |
| `RouletteSpins` 생성자 | 0회인데 날짜가 있거나, 1~3회인데 날짜가 없다 | `ArgumentException`을 던진다. 메시지는 「룰렛 사용 횟수와 마지막으로 돌린 날짜의 조합이 올바르지 않습니다.」다 |
| `RouletteSpins` 생성자 | 날짜에 시각이 있다 | 값을 돌려준다. 시각을 버리고 날짜만 `LastSpinDate`에 담는다 |
| `RouletteSpins.IsValidState` | 위 두 예외의 조건 | `false`를 돌려준다. 예외를 던지지 않는다 |
| `RouletteSpins.GetRemaining` | 마지막 날짜가 오늘보다 뒤다 | 0을 돌려준다 |
| `RouletteSpins.GetRemaining` | `today`에 시각이 있다 | 날짜만 비교한다 |
| `RouletteSpins.GetStatus` | 마지막 날짜가 오늘보다 뒤다 | 사용 횟수와 관계없이 `BlockedFutureDate`를 돌려준다 |
| `RouletteSpins.GetStatus` | 남은 횟수가 0이다(오늘 3회) | `NoSpinsLeft`를 돌려준다 |
| `PlayerPrefsRouletteRepository` 생성자 | `email`이 `null`이거나 빈 글자다 | `ArgumentException`을 던진다. `ParamName`은 `email`이고, 메시지는 「이메일이 비어 있습니다.」다 |
| `PlayerPrefsRouletteRepository.Load` | 두 키가 모두 없다 | 기록 없는 상태(0회, 날짜 없음)를 돌려준다. 경고를 남기지 않는다 |
| `PlayerPrefsRouletteRepository.Load` | 횟수 키가 0이고 날짜 키가 없다(`Save`가 기록 없는 상태를 쓴 모양) | 기록 없는 상태를 돌려준다. 경고를 남기지 않는다 |
| `PlayerPrefsRouletteRepository.Load` | 다음 가운데 하나다. 횟수가 0~3 밖이다. 날짜를 `yyyy-MM-dd`로 읽을 수 없다. 횟수와 날짜 유무가 맞지 않는다(0회와 날짜, 1~3회와 날짜 키 없음, 횟수 키 없이 날짜만 있음) | 경고 한 줄 「룰렛 저장을 읽을 수 없어 처음 상태로 복원합니다.」를 남기고 기록 없는 상태를 돌려준다. 저장된 키는 지우거나 고치지 않는다. 다음 `Save`가 덮어쓴다 |
| `PlayerPrefsRouletteRepository.Save` | `LastSpinDate`가 없다 | 횟수 키에 `UsedCount`를 쓰고 날짜 키를 지운 뒤 `PlayerPrefs.Save()`를 부른다 |
| `RouletteManager.OnAwake` | `_table`이 연결되지 않았다 | `InvalidOperationException`을 던진다. 메시지는 「RouletteTableSO가 연결되지 않았습니다.」다(씬 설정 오류, PRD ADR-3) |
| `RouletteManager.OnAwake` | 표에 데이터 오류가 있다 | `LogWarnings()`가 경고를 남기고 계속 진행한다. 예외는 던지지 않는다 |
| `RouletteManager.OnAwake` | 로그인 전이다(`AccountManager`가 없거나 로그인하지 않음) | 저장소 없이 기록 없는 상태로 둔다. 예외와 경고는 없다. `LoginScene`으로 보내는 일은 지금처럼 `CurrencyManager`가 한다 |
| `RouletteManager.OnAwake` | 저장 값이 깨졌다 | 저장소가 남긴 경고 한 줄 말고는 아무것도 하지 않는다. 기록 없는 상태로 시작한다 |
| `UI_RouletteButton.Start` | 남은 횟수가 0이다(`NoSpinsLeft`, `BlockedFutureDate`) | `RedDot`을 끈다 |
| `UI_RoulettePopup.Open` | 칸이 빈 칸이다 | 그 칸의 `Amount{i}` 글자를 빈 글자로 둔다. `GemIcon{i}`는 건드리지 않는다 |
| `UI_RoulettePopup.Open` | 남은 횟수가 0이다(`NoSpinsLeft`, `BlockedFutureDate`) | `SpinButton.interactable`을 `false`로 두고 `MessageText`에 「내일 다시 돌릴 수 있어요」를 쓴다 |
| `UI_RoulettePopup` | `SpinButton`을 누른다 | 아무 일도 하지 않는다. 돌리기 연결은 이슈 2에서 한다 |
| `UI_RoulettePopup` | 창 바깥을 누른다 | 아무 일도 하지 않는다. 닫기는 `CloseButton`에만 연결한다 |

### 이슈에서 가져온 것 / 내가 정한 것

- 이슈·PRD·ADR이 정한 것
  - 폴더: `Assets/01_Script/Outgame/Roulette/{3.Manager,4.Domain,5.Repository}`, `Assets/01_Script/UI/Roulette`(ADR 4장). 이번 이슈에는 `2.UseCase`가 없으므로 그 폴더를 만들지 않는다.
  - 타입과 멤버 이름:
    - `RouletteSlot`
    - `RouletteTableSO`(`GetSlots`, `LogWarnings`)
    - `RouletteSpins`(`IReadOnlyRouletteSpins`, `GetRemaining`, `GetStatus`)
    - `RouletteStatus`(`Spinnable`, `NoSpinsLeft`, `BlockedFutureDate`)
    - `IRouletteRepository`(`Save(RouletteSpins)`, `Load()`)
    - `PlayerPrefsRouletteRepository(string email)`
    - `RouletteManager`(`OnAwake`, `State`, `GetStatus()`, `GetRemaining()`, `GetSlots()`, `OnRouletteChanged`)
    - `UI_RouletteButton`, `UI_RoulettePopup`
  - `RouletteSlot`은 `[Serializable]` 기획 값이다. 재화 종류, `double` 수량(0과 음수 허용), `double` 가중치를 들고 빈 칸 여부를 알려 준다. 음수 수량 때문에 `Currency`로 담지 않는다.
  - `GetSlots`는 항상 6칸이다. 앞 6개만 쓰고, 모자라면 빈 칸(수량 표시 없음, 가중치 0)으로 채우고, 음수 가중치는 0으로 본다. 데이터 오류는 예외 없이 보정과 경고로 처리한다. 수량 0·음수는 오류가 아니므로 경고하지 않는다.
  - `GetRemaining`과 `GetStatus`의 규칙(ADR 4장). 하루 3회는 `RouletteSpins`의 상수다(ADR-3). 시·분은 보지 않고 날짜만 비교한다(스펙 「하루의 기준」).
  - 생성자 불변식: 사용 횟수는 0~3이다. 0회에만 날짜가 없다.
  - 저장 키는 `{이메일}_Roulette_UsedCount`(int)와 `{이메일}_Roulette_LastSpinDate`다. 날짜는 `yyyy-MM-dd`로 `CultureInfo.InvariantCulture`를 써서 적는다. 깨진 값은 경고 한 줄과 기록 없는 상태로 처리한다. `Save` 안에서 `PlayerPrefs.Save()`를 부른다.
  - `OnAwake`의 순서는 테이블 확인, 경고, 날짜 공급자, 로그인 계정의 저장소와 불러오기다. 테이블이 없을 때만 `InvalidOperationException`을 던진다.
  - 화면
    - `RedDot`은 남은 횟수가 1 이상일 때만 켜진다.
    - 창은 처음에 꺼져 있다. 열면 휠을 기본 각도로 돌려놓는다.
    - `Amount0~5`는 데이터로 채운다(음수는 "-5", 0은 "0", 빈 칸은 숫자를 비움).
    - `RemainingText`는 "남은 횟수: N/3"이다.
    - 남은 횟수가 0이면 `SpinButton`을 막고 "내일 다시 돌릴 수 있어요"를 쓴다. 돌릴 수 있으면 `MessageText`를 비운다.
    - 창은 `CloseButton`으로만 닫는다.
  - 테스트 자리는 `Assets/01_Script/Tests/Editor/Roulette/`다.
- 내가 추천해 정한 것
  - **어셈블리**
    - `4.Domain`에 `CapybaraClicker.Domain` asmref를 둔다. 출석·재화·업그레이드의 4.Domain과 같다. 테스트 asmdef가 이미 Domain을 참조하고, Domain이 쓰는 `CurrencyType`과 `IDateProvider`도 Domain에 있다.
    - `5.Repository`에는 새 asmdef `CapybaraClicker.Roulette.Persistence`(Domain 참조)를 두고 테스트 asmdef가 이것을 참조한다. 출석의 `CapybaraClicker.Attendance.Persistence`와 같은 방식이다. Assembly-CSharp에 두면 EditMode 테스트가 저장소를 참조할 수 없기 때문이다. 이슈 2의 `UnityRandomSource`도 같은 어셈블리에 들어간다.
    - `3.Manager`와 `UI/Roulette`는 지금 매니저·화면처럼 Assembly-CSharp에 둔다. 두 asmdef와 asmref는 자동 참조되므로 따로 연결하지 않는다.
  - **`RouletteSlot`**
    - 출석의 `AttendanceReward`와 같은 결의 `[Serializable] struct`로 만들고 `[SerializeField] private` 필드 `_type`, `_amount`, `_weight`를 둔다. 테스트는 이 필드 이름으로 `SerializedObject`를 통해 임시 표를 채운다.
    - 수량 0은 꽝이라 값만으로는 빈 칸을 가릴 수 없다. 그래서 직렬화하지 않는 `_isEmpty`와 `Empty`로 구별한다.
    - 공개 생성자는 `GetSlots`가 보정한 칸을 만들 때 쓴다.
    - 재화 종류는 검사하지 않는다. 스펙의 데이터 오류 표에 종류 오류가 없다. 에셋은 6칸 모두 젬이다.
  - **`RouletteTableSO`**
    - 필드는 `RouletteSlot[] _slots`다(출석 표와 같다). 6칸은 `SlotCount = 6` 상수로 둔다.
    - `GetSlots`는 부를 때마다 새 목록을 만든다. 에셋 값은 바꾸지 않는다.
  - **`LogWarnings`**
    - 문제마다 `Debug.LogWarning` 한 줄을 남긴다. 기획자가 고칠 곳을 한 줄씩 보게 하려는 것이다. 문구와 순서는 위 표를 따른다.
    - 칸 번호는 `Amount0~5`에 맞춰 0부터 센다.
    - NaN과 무한대는 스펙의 데이터 오류에 없어서 이번에 다루지 않는다.
  - **`RouletteSpins`**
    - 이름은 저장 키에 맞춰 `UsedCount`, `LastSpinDate`, 상수는 `SpinsPerDay`로 정한다.
    - 생성자 기본값 `(0, null)`, 시각 버리기, 예외 두 종류(`ArgumentOutOfRangeException` `usedCount` / `ArgumentException`), `IsValidState`는 출석의 `Attendance`를 따른다. 저장소는 `IsValidState`로 깨진 값을 예외 없이 가린다.
  - **저장소**
    - 키가 모두 없을 때와 「횟수 0, 날짜 키 없음」은 깨진 값이 아니다. 「횟수 키 없이 날짜만 있음」은 유무가 맞지 않는 깨진 값이다.
    - 깨진 키는 지우지 않는다. `Save(null)`은 검사하지 않는다. `RouletteManager`는 늘 엔티티를 넘긴다. 둘 다 출석 저장소와 같다.
  - **`RouletteManager`**
    - 로그인 전에는 저장소 없이 기록 없는 상태를 든다. `AttendanceManager`와 같다.
    - 이슈 1에는 상태를 바꾸는 길이 없으므로 `OnRouletteChanged`를 내지 않는다. 컴파일러 경고 CS0067(이벤트를 쓰지 않음)이 날 수 있지만 오류는 아니다. 이슈 2에서 사라진다.
    - 날짜 공급자를 바꾸는 공개 수단은 만들지 않는다. 이슈 1의 Play 조건은 PlayerPrefs 값을 준비해서 확인한다.
  - **`SpinButton` 활성**
    - 이슈 1에서는 `RouletteManager.GetStatus() == RouletteStatus.Spinnable`로 정한다. `outgame.md`는 버튼 활성을 UseCase의 `CanExecute`로 정하라고 하지만, `SpinRouletteUseCase`는 이슈 2의 범위다. 이슈 2에서 `CanExecute()`로 바꾼다.
    - 이슈 1에서는 `SpinButton`에 동작을 연결하지 않는다.
  - **창 그리기**
    - 칸 숫자는 `outgame.md`대로 `ToFormattedString()`을 쓴다. -5는 "-5", 0은 "0"이 된다.
    - 휠 기본 각도는 프리팹의 `Wheel` 회전과 같은 Z 0(`Quaternion.identity`)이다.
    - 닫기 연결은 `Awake`에 둔다. 창이 처음 꺼져 있어도 첫 `Open`의 `SetActive(true)`에서 불린다.
    - 이슈 1에서는 `Open` 말고 다시 그리는 곳이 없다. 그래서 그리기를 따로 나누지 않고 `Open` 안에서 한다.
    - `RedDot`은 `Start`에서 한 번 그린다. 구독과 보류(`HoldRedDot`)는 이슈 2에서 한다.
  - **EditMode 시나리오를 두지 않는 것**: `RouletteManager`, `UI_RouletteButton`, `UI_RoulettePopup`은 MonoBehaviour다. 출석처럼 아래 「Play로 확인」과 완료 조건 검증으로 확인한다. 테이블이 없을 때의 예외는 이슈의 Play 조건에 없으므로 완료 조건 검증 때 코드로 대조한다.

## 테스트 시나리오

테스트 자리:

- `Assets/01_Script/Tests/Editor/Roulette/RouletteSpinsTests.cs`: `RouletteSpins`
- `Assets/01_Script/Tests/Editor/Roulette/RouletteTableTests.cs`: `RouletteSlot`, `RouletteTableSO`
- `Assets/01_Script/Tests/Editor/Roulette/PlayerPrefsRouletteRepositoryTests.cs`: `PlayerPrefsRouletteRepository`

「오늘」은 2026-03-05, 「어제」는 2026-03-04, 「내일」은 2026-03-06이다. 테스트는 출석 테스트와 같은 방식을 쓴다.

- 임시 표는 `ScriptableObject.CreateInstance`와 `SerializedObject`로 `_slots`를 채우고 끝나면 `DestroyImmediate`한다.
- 저장소 테스트는 GUID 이메일을 쓰고, 끝나면 그 테스트가 쓴 키만 지운다. 문화권을 바꾼 테스트는 원래 문화권으로 되돌린다.
- 경고는 `LogAssert`로 확인한다.

「기본 6개 항목」은 수량 1·2·3·5·10·30, 가중치 35·25·20·12·6·2, 종류 모두 젬인 표다. 「벌칙 6개 항목」은 수량 0·-5·0·-1·-10·-30, 가중치 35·25·20·12·6·2, 종류 모두 젬인 표다.

룰렛 코드와 에셋이 아직 없다. `Assets` 아래 `.cs`·`.asmdef`·`.asmref`·`.asset`에 `Roulette`가 하나도 없다. 그래서 「이미 동작」인 시나리오는 없다.

### 정상

- [x] [정상] `RouletteSpins.GetRemaining` — 기록 없음(0회, 날짜 없음)에 오늘을 주면 3을 돌려준다
- [x] [정상] `RouletteSpins.GetStatus` — 기록 없음(0회, 날짜 없음)에 오늘을 주면 `Spinnable`을 돌려준다
- [x] [정상] `RouletteSpins.GetRemaining` — 오늘 2회를 쓴 기록에 오늘을 주면 1을 돌려준다(3 − 사용 횟수)
- [x] [정상] `RouletteSpins` 생성자 — 인자 없이 만들면 `UsedCount` 0, `LastSpinDate` `null`인 기록 없는 상태다
- [x] [정상] `RouletteSpins.IsValidState` — (0회, 날짜 없음), (1회, 오늘), (3회, 오늘)이면 각각 `true`를 돌려준다
- [x] [정상] `RouletteSlot` 생성자 — 젬, 수량 -5, 가중치 12로 만들면 `Type` 젬, `Amount` -5, `Weight` 12, `IsEmpty` `false`로 값을 고치지 않고 담는다
- [x] [정상] `RouletteTableSO.GetSlots` — 기본 6개 항목이면 6칸의 (수량, 가중치)가 차례로 (1, 35), (2, 25), (3, 20), (5, 12), (10, 6), (30, 2)다
- [x] [정상] `RouletteTableSO.GetSlots` — 기본 6개 항목이면 6칸 모두 `IsEmpty`가 `false`다
- [x] [정상] `RouletteTableSO.GetSlots` — 실제 `Assets/07_Data/RouletteTable.asset`이면 6칸의 (종류, 수량, 가중치)가 차례로 (젬, 1, 35), (젬, 2, 25), (젬, 3, 20), (젬, 5, 12), (젬, 10, 6), (젬, 30, 2)다
- [x] [정상] `RouletteTableSO.LogWarnings` — 실제 `RouletteTable.asset`이면 경고를 남기지 않는다
- [x] [정상] `PlayerPrefsRouletteRepository.Load` — 키가 없는 새 이메일이면 0회, 날짜 없음을 돌려준다
- [x] [정상] `PlayerPrefsRouletteRepository.Load` — 키가 없는 새 이메일이면 경고를 남기지 않는다
- [x] [정상] `PlayerPrefsRouletteRepository.Save` — 2회와 오늘을 저장하면 `{이메일}_Roulette_UsedCount`에 정수 2, `{이메일}_Roulette_LastSpinDate`에 `2026-03-05`가 들어간다
- [x] [정상] `PlayerPrefsRouletteRepository.Load` — 2회와 오늘을 저장한 이메일로 새 저장소를 만들어 `Load`하면 2회와 2026-03-05다

### 경계

- [x] [경계] `RouletteSpins.GetRemaining` — 오늘 3회를 쓴 기록에 오늘을 주면 0이다
- [x] [경계] `RouletteSpins.GetStatus` — 오늘 3회를 쓴 기록에 오늘을 주면 `NoSpinsLeft`다
- [x] [경계] `RouletteSpins.GetStatus` — 오늘 2회를 쓴 기록(남은 1)에 오늘을 주면 `Spinnable`이다
- [x] [경계] `RouletteSpins.GetRemaining` — 어제 3회를 쓴 기록에 오늘을 주면 3이다
- [x] [경계] `RouletteSpins.GetStatus` — 어제 3회를 쓴 기록에 오늘을 주면 `Spinnable`이다
- [x] [경계] `RouletteSpins.GetRemaining` — 마지막 날짜가 내일이고 1회인 기록에 오늘을 주면 0이다
- [x] [경계] `RouletteSpins.GetStatus` — 마지막 날짜가 내일이고 1회인 기록에 오늘을 주면 `BlockedFutureDate`다
- [x] [경계] `RouletteSpins.GetStatus` — 마지막 날짜가 내일이고 3회인 기록에 오늘을 주면 `NoSpinsLeft`가 아니라 `BlockedFutureDate`다
- [x] [경계] `RouletteSpins` 생성자 — 3회와 2026-03-05 08:00으로 만들면 `LastSpinDate`는 2026-03-05 00:00이다(시각을 버린다)
- [x] [경계] `RouletteSpins.GetRemaining` — 오늘 3회를 쓴 기록에 2026-03-05 23:59:59를 주면 0이다(시각을 보지 않는다)
- [x] [경계] `RouletteSpins.GetRemaining` — 오늘 3회를 쓴 기록에 2026-03-06 00:00:00을 주면 3이다(자정에 날짜가 바뀐다)
- [x] [경계] `RouletteTableSO.GetSlots` — 수량이 1~8인 8개 항목이면 돌려준 칸의 수량이 차례로 1, 2, 3, 4, 5, 6(6칸)이다
- [x] [경계] `RouletteTableSO.GetSlots` — 수량 1·2·3·5인 4개 항목이면 6칸의 `IsEmpty`가 차례로 `false`, `false`, `false`, `false`, `true`, `true`다
- [x] [경계] `RouletteTableSO.GetSlots` — 수량 1·2·3·5인 4개 항목이면 0~3번 칸의 수량이 차례로 1, 2, 3, 5다
- [x] [경계] `RouletteTableSO.GetSlots` — 수량 1·2·3·5인 4개 항목이면 4·5번 빈 칸의 `Weight`는 0이다
- [x] [경계] `RouletteTableSO.GetSlots` — 항목이 없으면(0개) 6칸 모두 `IsEmpty`가 `true`다(6칸)
- [x] [경계] `RouletteTableSO.GetSlots` — 벌칙 6개 항목이면 6칸의 수량이 차례로 0, -5, 0, -1, -10, -30 그대로다
- [x] [경계] `RouletteTableSO.GetSlots` — 벌칙 6개 항목이면 6칸 모두 `IsEmpty`가 `false`다(꽝·벌칙 칸은 빈 칸이 아니다)
- [x] [경계] `RouletteTableSO.LogWarnings` — 벌칙 6개 항목이면 경고를 남기지 않는다
- [x] [경계] `PlayerPrefsRouletteRepository.Load` — 이메일 A에 2회와 오늘을 저장해도 다른 이메일 B로 `Load`하면 0회, 날짜 없음이다
- [x] [경계] `PlayerPrefsRouletteRepository.Save` — 현재 문화권이 `ar-SA`여도 날짜 키에 `2026-03-05`를 쓴다
- [x] [경계] `PlayerPrefsRouletteRepository.Load` — 현재 문화권이 `ar-SA`일 때 3회와 오늘을 저장하고 `Load`하면 3회와 2026-03-05다
- [x] [경계] `PlayerPrefsRouletteRepository.Save` — 2회와 오늘을 저장한 뒤 0회·날짜 없음을 저장하면 `{이메일}_Roulette_LastSpinDate` 키가 없다
- [x] [경계] `PlayerPrefsRouletteRepository.Load` — 횟수 키가 0이고 날짜 키가 없으면 깨진 값으로 보지 않아 경고를 남기지 않는다

### 예외

- [x] [예외] `RouletteSpins` 생성자 — 사용 횟수가 -1 또는 4(날짜는 오늘)면 `ParamName`이 `usedCount`인 `ArgumentOutOfRangeException`을 던진다
- [x] [예외] `RouletteSpins` 생성자 — 0회인데 날짜가 오늘이면 `ArgumentException`을 던진다
- [x] [예외] `RouletteSpins` 생성자 — 1회인데 날짜가 없으면 `ArgumentException`을 던진다
- [x] [예외] `RouletteSpins.IsValidState` — (-1회, 오늘), (4회, 오늘)이면 `false`를 돌려준다
- [x] [예외] `RouletteSpins.IsValidState` — (0회, 오늘), (1회, 날짜 없음)이면 `false`를 돌려준다
- [x] [예외] `RouletteTableSO.GetSlots` — 기본 6개 항목에서 2번 칸 가중치만 -20으로 바꾸면 2번 칸의 `Weight`는 0이다
- [x] [예외] `RouletteTableSO.LogWarnings` — 수량 1~8, 가중치 모두 10인 8개 항목이면 경고 「룰렛 표의 항목이 8개라 앞의 6개만 씁니다.」 한 줄만 남긴다
- [x] [예외] `RouletteTableSO.LogWarnings` — 수량 1·2·3·5, 가중치 35·25·20·12인 4개 항목이면 경고 「룰렛 표의 항목이 4개라 2칸을 빈 칸으로 둡니다.」 한 줄만 남긴다
- [x] [예외] `RouletteTableSO.LogWarnings` — 항목이 없으면 경고 「룰렛 표에 항목이 없어 돌려도 아무 일도 일어나지 않습니다.」 한 줄만 남긴다(가중치 합 경고는 남기지 않는다)
- [x] [예외] `RouletteTableSO.LogWarnings` — 기본 6개 항목에서 2번 칸 가중치만 -20으로 바꾸면 경고 「룰렛 2번 칸: 가중치가 음수라 0으로 봅니다.」 한 줄만 남긴다
- [x] [예외] `RouletteTableSO.LogWarnings` — 수량은 기본 6개 항목과 같고 가중치가 모두 0이면 경고 「룰렛 표의 가중치 합이 0이라 빈 칸이 아닌 칸끼리 같은 확률로 뽑습니다.」 한 줄만 남긴다
- [x] [예외] `PlayerPrefsRouletteRepository` 생성자 — 이메일이 `null`이나 빈 글자 `""`면 `ParamName`이 `email`인 `ArgumentException`을 던진다
- [x] [예외] `PlayerPrefsRouletteRepository.Load` — 저장 값이 횟수 4·날짜 `2026-03-05` 또는 횟수 -1·날짜 `2026-03-05`(횟수가 범위 밖)면 0회, 날짜 없음을 돌려준다
- [x] [예외] `PlayerPrefsRouletteRepository.Load` — 저장 값이 횟수 2·날짜 `not-a-date`(날짜를 읽을 수 없음)면 0회, 날짜 없음을 돌려준다
- [x] [예외] `PlayerPrefsRouletteRepository.Load` — 저장 값이 횟수 0·날짜 `2026-03-05`, 횟수 2·날짜 키 없음, 횟수 키 없음·날짜 `2026-03-05` 가운데 하나(횟수와 날짜 유무가 맞지 않음)면 0회, 날짜 없음을 돌려준다
- [x] [예외] `PlayerPrefsRouletteRepository.Load` — 예외 13~15의 저장 값마다 경고 「룰렛 저장을 읽을 수 없어 처음 상태로 복원합니다.」를 한 줄만 남긴다

## Play로 확인 (시나리오 아님)

- Given 처음 로그인한 시험 계정, When `GameScene`에 들어간다, Then 룰렛 창은 열려 있지 않고 HUD 룰렛 버튼의 `RedDot`이 켜져 있다.
- Given `GameScene`에 들어온 상태, When 룰렛 버튼을 누른다, Then 창이 열리고 `Amount0~5`가 1, 2, 3, 5, 10, 30이며 `RemainingText`는 "남은 횟수: 3/3", `SpinButton`은 누를 수 있고 `MessageText`는 비어 있다.
- Given 창을 연 상태, When `CloseButton`을 누른다, Then 창이 닫히고 `RedDot`은 켜져 있다.
- Given 시험 계정의 오늘 사용 횟수를 3으로 저장한 상태, When 창을 연다, Then `RedDot`은 꺼져 있고 `RemainingText`는 "남은 횟수: 0/3", `SpinButton`은 막혀 있으며 `MessageText`는 "내일 다시 돌릴 수 있어요"다.
- Given 마지막 날짜를 내일로 저장한 상태, When 창을 연다, Then 위와 같이 0/3으로 막히고 `RedDot`도 꺼져 있다.
- Given 날짜 값을 깨진 문자열로 저장한 상태, When `GameScene`에 들어간다, Then Console에 경고가 한 줄 남고 창은 3/3으로 열린다.
- 출석 창은 날짜 공급자 이동 전과 같이 열리고 출석 EditMode 테스트가 모두 통과한다.

Play 확인 때 주의할 점:

- 프리팹 `Amount0~5`의 자리 표시 숫자(1, 2, 3, 5, 10, 30)는 에셋 값과 같다. 그래서 화면만 보아서는 데이터로 채웠는지 구별할 수 없다. 두 번째 조건은 Play 중 `RouletteManager.GetSlots()`의 수량과 `Amount{i}`의 글자를 함께 읽어 대조한다.
- 날짜가 걸린 조건(넷째~여섯째)은 기기 시계를 바꾸지 않는다. Play 전에 시험 계정의 `{이메일}_Roulette_UsedCount`·`{이메일}_Roulette_LastSpinDate`를 준비한다(`issues.md` 머리말).

## 완료 조건 대조

| 이슈의 EditMode 완료 조건 | 덮는 시나리오 |
| --- | --- |
| 기록이 없는 상태 → 3, `Spinnable` | 정상 1 (`GetRemaining` 3), 정상 2 (`GetStatus` `Spinnable`) |
| 오늘 3회 → 0, `NoSpinsLeft` | 경계 1 (0), 경계 2 (`NoSpinsLeft`) |
| 어제 3회 → 3, `Spinnable` | 경계 4 (3), 경계 5 (`Spinnable`) |
| 마지막 날짜가 내일 → 0, `BlockedFutureDate` | 경계 6 (0), 경계 7 (`BlockedFutureDate`) |
| 사용 횟수 0~3 밖, 0회인데 날짜 있음, 1회 이상인데 날짜 없음 → 생성자 예외 | 예외 1 (-1·4, `ArgumentOutOfRangeException`), 예외 2 (0회·날짜), 예외 3 (1회·날짜 없음) |
| 8개 항목 → `GetSlots()`는 앞 6개만 순서대로 | 경계 12 (수량 1~6, 6칸) |
| 4개 항목 → 6칸, 4·5번은 빈 칸 | 경계 13 (`IsEmpty` F·F·F·F·T·T, 6칸), 경계 14 (0~3번 수량), 경계 15 (빈 칸 가중치 0) |
| 항목 없음 → 6칸 모두 빈 칸 | 경계 16 |
| 수량이 0이나 음수이고 가중치가 정상인 6개 항목 → `LogWarnings()` 경고 없음 | 경계 19 (벌칙 6개 항목) |
| 키가 없는 이메일 → `Load()`는 0회, 날짜 없음 | 정상 11 |
| 저장한 기록 → 같은 이메일 `Load()`는 같은 횟수와 날짜, 다른 이메일은 0회, 날짜 없음 | 정상 14 (같은 이메일), 경계 20 (다른 이메일) |
| 횟수 범위 밖, 날짜를 읽을 수 없음, 횟수와 날짜 유무가 맞지 않는 저장 값 → 경고, 0회, 날짜 없음 | 예외 13 (범위 밖), 예외 14 (날짜), 예외 15 (유무 불일치 3가지), 예외 16 (경고 한 줄) |

완료 조건 밖에서 더한 것(시그니처의 정상·경계·예외에서 나온 것):

- 정상 3: 오늘 2회 → 1. 「3 − 사용 횟수」 규칙의 중간값이다.
- 정상 4: 인자 없는 생성자는 기록 없는 상태다. 저장소와 매니저가 쓰는 기본값이다.
- 정상 5, 예외 4·5: `IsValidState`. 저장소가 깨진 값을 예외 없이 가리는 정적 함수다. 결과는 생성자 불변식과 같다.
- 정상 6: `RouletteSlot` 생성자는 0·음수 수량과 음수 가중치를 그대로 담는다. 보정은 표가 맡는다.
- 정상 7·8: 기본 6개 항목의 `GetSlots`. 보정할 것이 없는 6칸이 그대로 나온다.
- 정상 9·10: 실제 `RouletteTable.asset`의 값과 무경고. 이슈 설명의 에셋 값을 EditMode로 고정한다.
- 정상 12: 키가 없는 새 이메일은 경고를 남기지 않는다. 깨진 값과 구별한다.
- 정상 13: 저장 키 이름과 날짜 형식. ADR 4장의 키를 고정한다.
- 경계 3: 남은 1과 0 사이의 상태 경계다.
- 경계 8: 미래 날짜는 3회여도 `BlockedFutureDate`다. `GetStatus`의 판정 순서다.
- 경계 9~11: 시각을 버리고 날짜만 비교한다. 같은 날 23:59:59와 다음 날 0시를 본다.
- 경계 17·18: 꽝·벌칙 칸은 수량을 그대로 두고 빈 칸이 아니다.
- 경계 21·22: `ar-SA` 문화권에서도 날짜를 `yyyy-MM-dd`로 쓰고 읽는다(`CultureInfo.InvariantCulture`).
- 경계 23·24: 기록 없는 상태를 저장하면 날짜 키를 지운다. 그 모양(횟수 0, 날짜 없음)은 깨진 값이 아니다.
- 예외 6: 음수 가중치는 `GetSlots`에서 0이다.
- 예외 7~11: `LogWarnings`의 데이터 오류 경고 다섯 가지와 문구. 정상 데이터의 무경고(정상 10, 경계 19)와 짝을 이룬다.
- 예외 12: 이메일이 비면 저장소를 만들지 않는다.
