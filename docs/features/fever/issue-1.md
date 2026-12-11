# 이슈 1. 카피바라를 누르면 피버 게이지가 찬다

근거는 [이슈 1의 완료 조건](issues.md), [PRD의 ADR-1~4](prd.md), [확정 스펙](spec-fixed.md)이다. 위임받은 선택은 기존 어셈블리와 프로젝트 규칙을 기준으로 확정했다.

## 시그니처

### EditMode에서 다루는 새 파일

| 경로 | 역할 |
| --- | --- |
| `Assets/01_Script/Ingame/Fever/4.Domain/FeverSpec.cs` | Unity API와 독립적인 읽기 전용 기획 값 |
| `Assets/01_Script/Ingame/Fever/4.Domain/IReadOnlyFever.cs` | UI에서 읽을 수 있는 충전 상태 |
| `Assets/01_Script/Ingame/Fever/4.Domain/Fever.cs` | 충전 수, 비율, 정수 표시와 기획 값 검사 |
| `Assets/01_Script/Ingame/Fever/4.Domain/CapybaraClicker.Domain.asmref` | 기존 `CapybaraClicker.Domain` 어셈블리 사용 |

```csharp
// 피버 기획 값을 담는다.
public sealed class FeverSpec
{
    public FeverSpec(int requiredClicks, float durationSeconds, float damageMultiplier);
    public int RequiredClicks { get; }
    public float DurationSeconds { get; }
    public float DamageMultiplier { get; }
}

// 화면에서 피버 충전 상태를 읽는다.
public interface IReadOnlyFever
{
    int ChargedCount { get; }
    float GaugeRatio { get; }
    string PercentText { get; }
}

// 유효한 손 타격의 충전을 관리한다.
public sealed class Fever : IReadOnlyFever
{
    public Fever(FeverSpec spec);
    public int ChargedCount { get; private set; }
    public float GaugeRatio { get; }
    public string PercentText { get; }
    public bool TryCharge();
}
```

`TryCharge`는 충전 수가 증가한 경우 `true`다. 필요한 횟수에 닿은 상태는 `false`를 반환하며 유지된다. 정수 표시의 소수부를 버리고 비율은 충전 수를 필요한 횟수로 나눈 값이다.

### 화면 연결 단계에서 다루는 새 파일

| 경로 | 선언·연결 |
| --- | --- |
| `Assets/01_Script/Ingame/Fever/4.Domain/FeverSpecSO.cs` | `public sealed class FeverSpecSO : ScriptableObject`. `public FeverSpec Spec { get; }`로 기획 값을 읽고 `[SerializeField] private` 필드 `_requiredClicks`, `_durationSeconds`, `_damageMultiplier`를 에셋에서 받는다. 같은 `CapybaraClicker.Domain` 어셈블리에 두며 Unity 에셋과의 연결은 이 클래스가 맡는다. |
| `Assets/01_Script/Ingame/Fever/3.Manager/FeverManager.cs` | `public sealed class FeverManager : SingletonBehaviour<FeverManager>`. `public IReadOnlyFever Fever { get; }`, `public event Action OnFeverChanged;`, `public bool TryCharge();`, `protected override void OnAwake();`. `_specTable`의 값을 읽어 초기화하고 충전 수가 달라진 경우에 변경 이벤트를 보낸다. |
| `Assets/01_Script/UI/Fever/UI_FeverGauge.cs` | `public sealed class UI_FeverGauge : MonoBehaviour`. `private void Start();`, `private void OnDestroy();`, `private void Refresh();`. 직렬화 필드 `Image _fill`, `TMP_Text _percent`를 연결한다. 처음 값을 맞추고 이벤트를 구독하며 파괴될 때 구독을 해제한다. |
| `Assets/07_Data/FeverSpec.asset` | Unity Editor에서 생성하고 기획 값 30회, 10초, 2배를 설정한다. `GameScene`의 `--- Manager ---` 아래 `FeverManager`의 `_specTable`에 연결한다. |

### 기존 변경

- `Assets/01_Script/Ingame/Capybara/Capybara.cs`의 `public void Hit(ClickInfo clickInfo)`에 `ClickType.Manual`일 때 `FeverManager`에 충전을 요청하는 경로를 더한다. 기존 0 이하 대미지 차단, 골드와 피드백 처리, 오리 타격의 기존 처리를 유지한다.
- `UI_FeverGauge` 프리팹의 `Gauge/Fill`과 `Gauge/Percent`를 Unity Editor에서 연결한다. 씬 속 인스턴스의 HUD 순서와 처음 꺼진 `Banner` 상태를 확인한다.
- 피버 활성 판정과 타격 배수는 이슈 2에서, 경과 시간은 이슈 3에서 추가한다.

### 실패하는 경우

| 대상 | 조건 | 동작 |
| --- | --- | --- |
| `Fever(FeverSpec spec)` | `spec`이 `null` | `ArgumentNullException`이 발생한다. |
| `Fever(FeverSpec spec)` | 클릭 수 ≤ 0, 지속 시간 ≤ 0 또는 비유한 값, 배수 ≤ 1 또는 비유한 값 | 해당 기획 값을 알리는 `ArgumentOutOfRangeException`이 발생한다. |
| `Fever.TryCharge` | 최대 충전 상태 | `false`를 돌려주고 현재 충전 수와 비율을 유지한다. |
| `FeverManager.OnAwake` | `_specTable` 미연결 | 연결 누락을 알리는 `InvalidOperationException`이 발생한다. |

## 테스트 시나리오

테스트 파일은 `Assets/01_Script/Tests/Editor/Fever/FeverTests.cs`에 둔다. 기존 EditMode 어셈블리는 `CapybaraClicker.Domain`을 이미 참조하므로 순수 `FeverSpec`과 `Fever`를 직접 생성한다. 기획 값의 정상 기준은 30회, 10초, 2배다.

### 정상

- [x] [정상] `Fever` — 처음 상태의 충전 수는 0, 비율은 0, 표시 문구는 `0%`다.
- [x] [정상] `Fever.TryCharge` — 첫 충전에 성공하면 충전 수는 1, 비율은 1/30, 문구는 `3%`다.
- [x] [정상] `Fever.TryCharge` — 두 번째 충전에 성공하면 충전 수는 2, 비율은 2/30, 문구는 `6%`다.

### 경계

- [x] [경계] `Fever.TryCharge` — 29회 충전 뒤에는 한 번만 성공하며 이후 충전 수 30, 비율 1, 문구 `100%`를 유지한다.

### 예외

- [x] [예외] `Fever` — 필요한 클릭 수가 0 또는 -1인 기획 값으로 만들면 `ArgumentOutOfRangeException`이 발생한다.
- [x] [예외] `Fever` — 지속 시간이 0, -1, NaN, 양·음의 무한대 중 하나인 기획 값으로 만들면 `ArgumentOutOfRangeException`이 발생한다.
- [x] [예외] `Fever` — 배수가 1, 0, NaN, 양·음의 무한대 중 하나인 기획 값으로 만들면 `ArgumentOutOfRangeException`이 발생한다.
- [x] [예외] `Fever` — 기획 값에 `null`을 넘기면 `ArgumentNullException`이 발생한다.

## Play로 확인 (시나리오 아님)

- Given 로그인해 `GameScene`에 들어왔다, When 다른 입력 없이 HUD를 본다, Then `Gauge/Percent`는 `0%`, `Gauge/Fill` 비율은 0이고 `Banner`는 꺼져 있다.
- Given 충전량이 0인 상태, When 카피바라를 손으로 한 번씩 두 번 맞힌다, Then `Gauge/Percent`에 `3%`와 `6%`가 차례대로 표시되고 `Gauge/Fill`이 각 단계에서 자란다.
- Given 충전 중이고 손 타격을 멈췄다, When 오리가 한 번 공격한다, Then 골드는 공격만큼 오르고 `Gauge/Percent`와 `Gauge/Fill`은 그대로다.
- Given 1080×2400 HUD에서 게이지를 충전했다, When 출석 창을 연다, Then 게이지는 재화 바 아래에 있고 출석 창을 가리지 않는다.

## 완료 조건 대조

| EditMode 완료 조건 | 대응 시나리오 |
| --- | --- |
| 초기 수·비율·문구 | 정상 1 |
| 손 타격 1회의 값 | 정상 2 |
| 손 타격 2회의 값 | 정상 3 |
| 30회 상한 | 경계 1 |
| 잘못된 클릭 수 | 예외 1 |
| 잘못된 지속 시간과 배수 | 예외 2, 예외 3 |

완료 조건 밖에서 더한 입력 경계는 예외 4다. 기획 값 자체가 없을 때의 생성자 예외를 확인한다.

## 검증 결과

- Red에서 기존 EditMode 74개가 통과했고 신규 17개가 미구현으로 실패했다. Green과 화면 연결 이후 전체 91개가 통과했다.
- 이전 화면 연결에서 Unity가 함께 바꾼 HUD 좌표 81개를 복원하고, 씬을 다시 열어 피버 참조와 기존 HUD 배치를 검증했다.
- 완료 조건 검증에서 EditMode 조건 6개와 Play 조건 4개를 확인했다. Console 오류 없이 Play를 종료했다.

| 조건 | 관찰 | 캡처 |
| --- | --- | --- |
| 1 | 실제 로그인 후 HUD 0%, 게이지 비율 0, 배너 꺼짐 | [issue-1-1.png](play/issue-1-1.png) |
| 2 | 손 타격 두 번으로 3% → 6%, 비율 1/30 → 2/30 | [issue-1-2.png](play/issue-1-2.png) · [issue-1-2-first.png](play/issue-1-2-first.png) |
| 3 | 실제 오리 자동 공격 한 번으로 골드 +1, 게이지 6%와 2/30 유지 | [issue-1-3.png](play/issue-1-3.png) |
| 4 | 재화 바 아래 게이지, HUD에서 Panel → 피버 게이지 → 출석 팝업 순서와 열린 팝업 확인 | [issue-1-4.png](play/issue-1-4.png) |
