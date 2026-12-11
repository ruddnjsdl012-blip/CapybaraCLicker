# 이슈 2. 30번 채우면 피버가 시작되어 대미지가 두 배가 된다

근거는 [이슈 목록](issues.md)의 이슈 2, [PRD](prd.md)의 ADR-3·4와 [확정 스펙](spec-fixed.md)이다. 이슈 1의 충전 동작과 30회 상한 위에 발동 상태와 타격 배수를 더한다.

## 시그니처

새 파일은 없다. 아래 기존 파일의 멤버만 확장한다.

| 기존 파일 | 추가하거나 바꿀 선언 |
| --- | --- |
| `Assets/01_Script/Ingame/Fever/4.Domain/IReadOnlyFever.cs` | `bool IsActive { get; }`, `float RemainingSeconds { get; }`, `float DamageMultiplier { get; }` |
| `Assets/01_Script/Ingame/Fever/4.Domain/Fever.cs` | 같은 읽기 프로퍼티를 구현한다. `TryCharge()`의 30번째 호출에서 활성화한다. `GaugeRatio`와 `PercentText`는 활성일 때 각각 1과 `MAX!`다. |
| `Assets/01_Script/Ingame/Capybara/Capybara.cs` | `Hit(ClickInfo clickInfo)`에서 충전 전 `FeverManager.Instance.Fever.DamageMultiplier`를 읽고 배수가 적용된 `ClickInfo`를 골드와 피드백에 함께 사용한다. 손 타격만 충전한다. |
| `Assets/01_Script/UI/Fever/UI_FeverGauge.cs` | `Image _fill`, `TMP_Text _percent` 외에 `GameObject _banner`, `Sprite _normalFillSprite`, `Sprite _feverFillSprite`를 `[SerializeField] private`로 연결한다. `Refresh()`에서 스프라이트·문구·배너를 상태에 맞춘다. |

`FeverManager`의 `Fever`, `TryCharge()`, `OnFeverChanged`는 이슈 1의 선언을 그대로 사용한다. 기획 값은 `FeverSpec.asset`의 30회·10초·2배다. 이 이슈에서는 경과 시간을 줄이는 `Tick`과 Manager의 `Update`를 추가하지 않는다.

### 실패하는 경우

| 대상 | 조건 | 동작 |
| --- | --- | --- |
| `Fever.TryCharge` | 이미 피버 중 | `false`를 돌려주고 충전 수와 남은 시간을 유지한다. |
| `Fever.DamageMultiplier` | 아직 30회를 채우지 않음 | 1을 돌려준다. |
| `Capybara.Hit` | 입력 대미지가 0 이하 | 기존처럼 아무것도 하지 않는다. |

## 테스트 시나리오

테스트는 `Assets/01_Script/Tests/Editor/Fever/FeverTests.cs`에 추가한다. `Capybara.Hit`의 실제 골드·피드백 흐름과 UI 연결은 Play에서 확인한다. 기본 기획 값은 30회, 10초, 2배다.

### 정상

- [x] [정상] `Fever.DamageMultiplier` — 초기 상태에서 읽으면 1이다.
- [x] [정상] `Fever.IsActive`와 `DamageMultiplier` — 29번 충전한 상태는 비활성이며 배수는 1이다.
- [x] [정상] `Fever.TryCharge` — 29번 충전한 상태에서 한 번 더 충전하면 활성 상태가 되고 남은 시간은 10초다.
- [x] [정상] `Fever.DamageMultiplier` — 피버가 켜지면 2다.
- [x] [정상] `Fever.GaugeRatio`와 `PercentText` — 피버가 켜지면 비율은 1이고 문구는 `MAX!`다.

### 경계

- [x] [경계] `Fever.TryCharge` — 30번째 충전 직후 다시 시도하면 `false`이며 충전 수 30과 남은 시간 10초를 유지한다.

## Play로 확인 (시나리오 아님)

- Given 기본 클릭 대미지가 1이고 충전량 29인 상태, When 30번째 손 타격을 한다, Then 골드와 대미지 숫자는 +1이며, 주황색 `FeverGaugeFill_Fever`와 `MAX!`, `FEVER MODE` 배너가 나온다.
- Given 피버가 켜져 있고 손 클릭의 기본 대미지가 1이다, When 카피바라를 손으로 한 번 더 맞힌다, Then 골드와 대미지 숫자가 +2이고 충전 수는 그대로다.
- Given 피버가 켜져 있고 오리의 기본 대미지가 1이다, When 오리가 한 번 공격한다, Then 골드와 대미지 숫자가 +2이며 충전 수는 그대로다.

## 완료 조건 대조

| EditMode 완료 조건 | 덮는 시나리오 |
| --- | --- |
| 초기 배수 1 | 정상 1 |
| 29번까지 비활성·배수 1 | 정상 2 |
| 30번째에 시작·남은 시간 10초 | 정상 3 |
| 활성 배수 2·비율 1·문구 MAX! | 정상 4, 정상 5 |
| 활성 중 추가 충전 거부·값 유지 | 경계 1 |

## 검증 결과

- Red에서 신규 6개와 발동 표시 기대값을 갱신한 기존 테스트 1개가 예상대로 실패했다. 30번째 충전의 기대 표시는 이 이슈의 명세에 따라 100%에서 MAX!로 바꿨다.
- Green 이후 전체 EditMode 97개가 통과했다. Green 전후에 테스트 파일 지문이 일치했다.
- 완료 조건 검증에서 Play 조건 3개를 확인했다. Console 오류 없이 Play를 종료했다.

| 조건 | 관찰 | 캡처 |
| --- | --- | --- |
| 1 | 30번째 손 타격에서 골드 +1과 활성 플로터 +1, MAX!, 피버 그림과 배너 | [issue-2-1.png](play/issue-2-1.png) |
| 2 | 다음 손 타격에서 골드 +2와 활성 플로터 +2, 충전 수 그대로 | [issue-2-2.png](play/issue-2-2.png) |
| 3 | 실제 오리 자동 공격에서 골드 +2와 활성 플로터 +2, 충전 수 그대로 | [issue-2-3.png](play/issue-2-3.png) |
