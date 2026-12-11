# 이슈 6. 서버의 보상표로 출석 칸 채우기 — 시그니처와 테스트 시나리오

근거: [이슈 목록](issues.md)의 이슈 6과 [PRD](prd.md). 구현 코드와 테스트 코드는 이 문서에 없다.

`prd.md`에는 서버 보상표 규칙이 없다. 이슈 6은 PRD를 쓴 뒤에 더한 이슈다. 이 문서는 PRD의 보상 규칙과 어긋나지 않는다. PRD의 보상 규칙은 7칸, 종류 Gold·Gem, 유한한 양수 수량, 에셋 보상이다. PRD 4장 Out of Scope의 서버 저장과 서버 날짜 판정은 이번에도 하지 않는다. 이번에는 보상 값만 서버에서 읽는다.

## 시그니처

### 새 파일

- `Assets/01_Script/Core/Server/CapybaraClicker.Server.asmdef`

```json
{
  "name": "CapybaraClicker.Server",
  "references": ["UniTask"]
}
```

`ServerApi.cs`와 `ServerResponse.cs`는 지금 자리에 그대로 두고 이 어셈블리에 넣는다. 파일 내용은 바꾸지 않는다. 이 어셈블리는 자동 참조(`autoReferenced` 기본값)되므로 Assembly-CSharp의 교안 연습 스크립트(`ServerApiPractice` 등)는 지금처럼 `ServerApi`를 쓴다.

- `Assets/01_Script/Outgame/Attendance/4.Domain/AttendanceRewardList.cs`

```csharp
using System;

// 서버가 보낸 출석 보상표 JSON을 검사하고 일차별 보상을 들고 있는 값.
public sealed class AttendanceRewardList
{
    // JSON 한 행. JsonUtility가 필드 이름을 JSON 키(day, type, amount)에 맞춰 채운다.
    [Serializable]
    private sealed class RewardRow
    {
        public int day;
        public string type;
        public double amount;
    }

    // JsonUtility는 맨 바깥이 배열인 JSON을 읽지 못하므로 {"rewards": …}로 감싸 이 타입으로 읽는다.
    [Serializable]
    private sealed class RewardRows
    {
        public RewardRow[] rewards;
    }

    // 일차 순서(인덱스 = 일차 - 1)의 보상 7개.
    private readonly Currency[] _rewards;

    // 검사를 마친 보상으로만 만든다. 밖에서는 FromJson으로만 만든다.
    private AttendanceRewardList(Currency[] rewards);

    // JSON 배열을 읽고 검사한다. 하나라도 어기면 FormatException을 던지고 표를 만들지 않는다.
    public static AttendanceRewardList FromJson(string json);

    // 1~7일차의 보상을 돌려준다. 범위 밖이면 ArgumentOutOfRangeException을 던진다.
    public Currency GetReward(int day);
}
```

- `Assets/01_Script/Outgame/Attendance/4.Domain/IAttendanceRewardTableRepository.cs`

```csharp
using Cysharp.Threading.Tasks;

// 출석 보상표를 바깥(게임 서버)에서 받아 오는 저장소의 약속.
public interface IAttendanceRewardTableRepository
{
    // 검사를 통과한 보상표를 돌려준다. 받지 못했거나 형식이 틀리면 null이다.
    UniTask<AttendanceRewardList> LoadAsync();
}
```

- `Assets/01_Script/Outgame/Attendance/5.Repository/ServerAttendanceRewardTableRepository.cs`

```csharp
using Cysharp.Threading.Tasks;

// 게임 서버의 GET /tables/attendance_reward로 출석 보상표를 받아 온다.
public sealed class ServerAttendanceRewardTableRepository : IAttendanceRewardTableRepository
{
    private const string RewardTablePath = "/tables/attendance_reward";

    // ServerApi.GetAsync로 받아 AttendanceRewardList.FromJson으로 바꾼다. 실패하면 경고 한 줄을 남기고 null을 돌려준다.
    public UniTask<AttendanceRewardList> LoadAsync();
}
```

- 테스트: `Assets/01_Script/Tests/Editor/Attendance/AttendanceRewardListTests.cs`

### 기존 변경

- `Assets/01_Script/Core/Validation/CapybaraClicker.Domain.asmdef`: `references`에 `UniTask`를 더한다. Domain 인터페이스 `IAttendanceRewardTableRepository`가 `UniTask<T>`를 돌려주기 때문이다.
- `Assets/01_Script/Outgame/Attendance/5.Repository/CapybaraClicker.Attendance.Persistence.asmdef`: `references`에 `CapybaraClicker.Server`와 `UniTask`를 더한다. 이 어셈블리는 `CapybaraClicker.Domain`을 이미 참조한다.
- `Assets/01_Script/Outgame/Attendance/3.Manager/AttendanceManager.cs`: 아래 멤버를 더한다. 공개 멤버는 늘리지 않는다.

  ```csharp
  using Cysharp.Threading.Tasks;

  private IAttendanceRewardTableRepository _rewardTableRepository;
  private AttendanceRewardList _serverRewards;

  // 서버 보상표를 한 번 요청한다. 받으면 보상을 바꾸고 OnAttendanceChanged를 한 번 낸다.
  private UniTaskVoid LoadRewardTableAsync();

  // (기존 멤버, 동작만 바뀜) 서버 보상표를 받았으면 그 값을, 아니면 에셋의 값을 돌려준다.
  public Currency GetReward(int day);
  ```

  - `OnAwake`는 지금처럼 에셋을 검사한다. 검사가 끝나면 `ServerAttendanceRewardTableRepository`를 만들어 `IAttendanceRewardTableRepository`로 보관한다. 그 뒤 `LoadRewardTableAsync().Forget()`으로 시작할 때 한 번 요청한다. 호출 깊이는 `OnAwake` → `LoadRewardTableAsync` 한 단계다.
  - `TryClaim`은 지금처럼 `GetReward`로 보상을 읽는다. 서버 보상표를 받았다면 서버의 보상이 지급된다.
- `Assets/01_Script/UI/Attendance/UI_AttendancePopup.cs`: 지금은 7칸의 보상 글과 아이콘(`Slot.DrawReward`)을 `Start`에서 한 번만 그린다. 이것을 `Refresh`로 옮긴다. 이제 변경 알림(`OnAttendanceChanged`)이 오거나 `Open`할 때마다 `AttendanceManager.GetReward`로 칸 상태와 함께 다시 그린다.
- `Assets/01_Script/Tests/Editor/CapybaraClicker.EditModeTests.asmdef`는 바꾸지 않는다. 테스트는 `AttendanceRewardList`(Domain)만 쓰고, `AttendanceRewardList`의 공개 멤버에는 UniTask가 없다.

### 실패하는 경우

| 대상 | 조건 | 동작 |
| --- | --- | --- |
| `AttendanceRewardList.FromJson` | `json`이 `null`, 빈 글자, 공백뿐이거나 JSON으로 읽을 수 없다(`not json`) | `FormatException`을 던진다. 메시지는 「출석 보상표 JSON을 읽을 수 없습니다.」이고 원래 예외가 있으면 `InnerException`에 담는다 |
| `AttendanceRewardList.FromJson` | 행 수가 7이 아니다(빈 배열 `[]` 포함) | `FormatException`: 「출석 보상표의 항목 수는 7개여야 합니다(현재 {n}개).」 |
| `AttendanceRewardList.FromJson` | 어떤 행의 `day`가 1~7 밖이다 | `FormatException`: 「{day}일차: 일차는 1~7이어야 합니다.」 |
| `AttendanceRewardList.FromJson` | 같은 `day`가 두 번 이상 있다 | `FormatException`: 「{day}일차: 같은 일차가 두 번 이상 있습니다.」 |
| `AttendanceRewardList.FromJson` | `type`이 정확히 `Gold`나 `Gem`이 아니다. 대소문자를 구분하고, `Count`, 숫자 글자 `0`, 빈 값, 키 없음도 포함한다 | `FormatException`: 「{day}일차: 보상 종류는 Gold나 Gem이어야 합니다(현재 {type}).」 |
| `AttendanceRewardList.FromJson` | `amount`가 0 이하이거나 유한하지 않다(키가 없어서 0인 경우 포함) | `FormatException`: 「{day}일차: 수량은 유한한 양수여야 합니다.」 |
| `AttendanceRewardList.FromJson` | 위 이유가 여럿이다 | 찾은 이유를 모두 줄바꿈으로 이어 `FormatException` 하나로 던진다(`AttendanceRewardTableSO.Validate`와 같은 방식). 표는 만들지 않는다 |
| `AttendanceRewardList.GetReward` | `day`가 1~7 밖이다(0, 8) | `ArgumentOutOfRangeException`을 던진다. `ParamName`은 `day`이고 메시지에 「일차는 1~7이어야 합니다.」가 있다 |
| `ServerAttendanceRewardTableRepository.LoadAsync` | 응답이 200번대가 아니다(서버에 닿지 못한 0, 서버 CSV가 없을 때의 500 등) | 경고 한 줄 「출석 보상표를 서버에서 받지 못해 에셋 보상을 씁니다(상태 {StatusCode}).」를 남기고 `null`을 돌려준다. 예외는 던지지 않는다 |
| `ServerAttendanceRewardTableRepository.LoadAsync` | 성공 응답의 본문을 읽다가 `FromJson`이 `FormatException`을 던진다 | 경고 한 줄 「출석 보상표 형식이 올바르지 않아 에셋 보상을 씁니다: {예외 메시지}」를 남기고 `null`을 돌려준다. 예외를 밖으로 내보내지 않는다 |
| `AttendanceManager.LoadRewardTableAsync` | `LoadAsync`가 `null`을 돌려준다 | 아무 일도 하지 않는다. 에셋 보상을 유지하고 이벤트를 내지 않는다. 경고는 저장소가 이미 남겼으므로 더 남기지 않는다 |
| `AttendanceManager.LoadRewardTableAsync` | 응답이 오기 전에 Manager가 파괴됐다(씬 전환, 로그인 없이 `LoginScene`으로 이동) | 아무 일도 하지 않는다. 오류가 나지 않는다 |
| `AttendanceManager.GetReward` | 서버 보상표를 받기 전이거나 받지 못했다 | 에셋 `AttendanceRewardTableSO.GetReward(day)`의 값을 돌려준다 |
| `AttendanceManager.GetReward` | `day`가 1~7 밖이다 | 지금처럼 `ArgumentOutOfRangeException`을 던진다 |
| `AttendanceManager.OnAwake` | 보상 표 에셋이 연결되지 않았거나 틀렸다 | 지금처럼 예외를 던진다. 서버 요청보다 먼저 검사한다. 에셋은 서버 보상표를 받지 못할 때 쓰는 대체값이므로 서버 보상표가 있어도 검사한다 |
| `UI_AttendancePopup.Refresh` | 변경 알림이 왔을 때 창이 닫혀 있다 | 지금처럼 그리지 않는다. 다음 `Open`의 `Refresh`가 현재 보상으로 그린다 |

### 이슈에서 가져온 것 / 내가 정한 것

- 이슈·PRD가 정한 것
  - 타입 이름 `AttendanceRewardList`, `IAttendanceRewardTableRepository`(`4.Domain`), `ServerAttendanceRewardTableRepository`(`5.Repository`).
  - 경로 `GET /tables/attendance_reward`와 `ServerApi` 사용. `Core/Server`의 어셈블리 정의 `CapybaraClicker.Server`. 교안 연습 스크립트는 그대로 둔다.
  - 행의 순서와 관계없이 일차로 칸을 찾는다. 다음을 모두 지킬 때만 표를 쓴다.
    - 7일치가 1~7일에 한 번씩 있다.
    - 종류가 `Gold`나 `Gem`이다.
    - 수량이 유한한 양수다.

    하나라도 어기면 표 전체를 버리고 에셋 보상을 유지한다.
  - JSON이 틀리면 `FormatException`, 범위 밖 일차는 `ArgumentOutOfRangeException`이다.
  - 저장소가 받지 못하거나 형식이 틀리면 경고 한 줄과 `null`이다.
  - Manager가 시작할 때 한 번 요청한다. 받으면 보상을 바꾸고 `OnAttendanceChanged`를 낸다. 받기 전이나 받지 못했을 때는 에셋 보상을 쓴다.
  - `UI_AttendancePopup`이 변경 알림을 받아 칸의 보상을 다시 그린다.
- 내가 추천해 정한 것
  - `LoadAsync`의 반환형은 `UniTask<AttendanceRewardList>`다. `ServerApi`가 UniTask를 돌려주고 프로젝트도 UniTask 2.5.11을 쓰기 때문이다. 그래서 Domain 어셈블리 정의가 `UniTask`를 참조한다.
  - JSON은 교안 34장의 연습 스크립트처럼 `JsonUtility`로 읽고, 본문을 `{"rewards": …}`로 감싼다.
    - 행 타입은 `AttendanceRewardList` 안의 private 중첩 타입 `RewardRow`와 `RewardRows`다. 전역 이름 `AttendanceRewardDTO`, `AttendanceRewardTable`(연습 스크립트), `AttendanceReward`, `AttendanceRewardTableSO`(Domain)와 겹치지 않게 한다.
    - 필드는 JSON 키와 같은 소문자 공개 필드다. `JsonUtility`는 필드 이름으로 키를 맞춘다. `[SerializeField] private`로 두면 `_camelCase` 이름 규칙(IDE1006, `dotnet format`)에 걸린다. 그래서 인스펙터에 나가지 않는 private 중첩 타입 안에 숨긴다.
  - `amount`는 `double`이다. `Currency`와 에셋 보상의 수량이 `double`이므로 「유한한 양수」 규칙을 같은 값으로 적용한다.
  - `type`은 대소문자를 구분해 `Gold`, `Gem`과 정확히 비교한다. `Enum.TryParse`는 `"0"`과 `"Count"`도 받아들이므로 쓰지 않는다.
  - 여러 이유를 한 예외에 모은다. 메시지 문구는 위 표를 따른다. 에셋 검사(`AttendanceRewardTableSO.Validate`)와 같은 방식이고, 경고 한 줄에 고칠 곳이 모두 보이게 하기 위해서다.
  - `null` 입력도 `FormatException`이다. 저장소가 응답 본문을 그대로 넘기므로 「읽을 수 없는 본문」 한 갈래로 처리한다.
  - Manager는 `OnAwake`에서 에셋 검사 뒤에 요청을 시작한다. 응답이 왔을 때 Manager가 이미 파괴됐으면 아무것도 하지 않는다.
  - 저장소에는 테스트용 이음새를 두지 않는다. 저장소는 정적 `ServerApi`로 실제 서버를 부르고, Manager와 화면은 MonoBehaviour다. 그래서 이 셋은 EditMode 시나리오를 두지 않고 「Play로 확인」으로 확인한다. 이슈의 EditMode 완료 조건은 모두 `AttendanceRewardList`의 규칙이다.

## 테스트 시나리오

테스트 자리: `Assets/01_Script/Tests/Editor/Attendance/AttendanceRewardListTests.cs`

「서버의 7일치 JSON」은 아래 글자다. 서버의 `GET /tables/attendance_reward`가 지금 돌려주는 값과 같다.

```
[{"day":1,"type":"Gold","amount":100},{"day":2,"type":"Gold","amount":100},{"day":3,"type":"Gem","amount":5},{"day":4,"type":"Gold","amount":100},{"day":5,"type":"Gold","amount":100},{"day":6,"type":"Gem","amount":5},{"day":7,"type":"Gem","amount":100}]
```

`AttendanceRewardList`가 아직 없으므로 「이미 동작」인 시나리오는 없다.

### 정상

- [x] [정상] `AttendanceRewardList.FromJson`과 `GetReward` — 서버의 7일치 JSON(1·2·4·5일 Gold 100, 3·6일 Gem 5, 7일 Gem 100)을 읽으면 1~7일차가 각각 Gold 100, Gold 100, Gem 5, Gold 100, Gold 100, Gem 5, Gem 100이다
- [x] [정상] `AttendanceRewardList.GetReward` — 행을 일차 3·7·1·5·2·6·4 순서로 섞고 수량을 일차×10(모두 Gold)으로 다르게 한 7일치 JSON을 읽으면 1~7일차가 각각 Gold 10, 20, 30, 40, 50, 60, 70이다(행의 순서가 아니라 일차로 찾는다)

### 경계

- [x] [경계] `AttendanceRewardList.FromJson` — 서버의 7일치 JSON에서 1일차 수량만 0.5로 바꾸면 예외 없이 읽고 1일차는 Gold 0.5다(1보다 작은 양수도 반올림하지 않고 쓴다)
- [x] [경계] `AttendanceRewardList.FromJson` — 서버의 7일치 JSON에 1일차 행을 하나 더한 8행이면 메시지에 「항목 수」가 담긴 `FormatException`을 던진다
- [x] [경계] `AttendanceRewardList.FromJson` — 빈 배열 `[]`이면 메시지에 「항목 수」가 담긴 `FormatException`을 던진다

### 예외

- [x] [예외] `AttendanceRewardList.FromJson` — 서버의 7일치 JSON에서 7일차 행을 뺀 6일치면 메시지에 「항목 수」가 담긴 `FormatException`을 던진다
- [x] [예외] `AttendanceRewardList.FromJson` — 4일차 행의 day를 3으로 바꿔 3일차가 두 번 있는 7행 JSON이면 메시지에 「같은 일차」가 담긴 `FormatException`을 던진다
- [x] [예외] `AttendanceRewardList.FromJson` — 1일차 행의 day를 0으로, 또는 7일차 행의 day를 8로 바꾼 7행 JSON이면 메시지에 「일차는 1~7」이 담긴 `FormatException`을 던진다
- [x] [예외] `AttendanceRewardList.FromJson` — 3일차 행의 type을 `Count`, `Silver`, `gold`, `0` 가운데 하나로 바꾼 7행 JSON이면 메시지에 「보상 종류」가 담긴 `FormatException`을 던진다
- [x] [예외] `AttendanceRewardList.FromJson` — 2일차 행의 amount를 0 또는 -100으로 바꾼 7행 JSON이면 메시지에 「수량」이 담긴 `FormatException`을 던진다
- [x] [예외] `AttendanceRewardList.FromJson` — 입력이 `null`, 빈 글자 `""`, 공백 `"   "`, JSON이 아닌 글자 `not json` 가운데 하나면 `FormatException`을 던진다
- [x] [예외] `AttendanceRewardList.FromJson` — 서버의 7일치 JSON에서 7일차 행을 빼고 2일차 수량을 0으로 바꾼 6행이면 던진 `FormatException` 하나의 메시지에 「항목 수」와 「수량」이 함께 담긴다
- [x] [예외] `AttendanceRewardList.GetReward` — 서버의 7일치 JSON으로 읽은 보상표에 0일차나 8일차를 물으면 `ParamName`이 `day`인 `ArgumentOutOfRangeException`을 던진다

### 검증에서 더한 시나리오

완료 조건을 따로 검증하다 찾은 빈틈이다. 「실패하는 경우」 표는 `FromJson`이 틀린 입력마다 `FormatException`을 던진다고 정했다. `ServerAttendanceRewardTableRepository`도 `FormatException`만 잡는다. 그래서 다른 예외가 나면 `AttendanceManager`의 요청에서 처리되지 않은 오류가 된다.

- [x] [예외] `AttendanceRewardList.FromJson` — 입력이 배열이 아닌 JSON 값(`null`, 빈 객체 `{}`, day만 있는 객체 `{"day":1}`, 숫자 `5`) 가운데 하나면 `NullReferenceException`이 아니라 `FormatException`을 던진다
- [x] [예외] 「이미 동작」 `AttendanceRewardList.FromJson` — 서버의 7일치 JSON에서 3일차 행의 `type` 키를 뺀 7행이면 메시지에 「보상 종류」가 담긴 `FormatException`을 던진다
- [x] [예외] 「이미 동작」 `AttendanceRewardList.FromJson` — 서버의 7일치 JSON에서 3일차 행의 `amount` 키를 뺀 7행이면 메시지에 「수량」이 담긴 `FormatException`을 던진다

Red 결과: 첫 시나리오의 네 경우 가운데 `null`은 이미 `FormatException`을 던져 통과했다. `{}`, `{"day":1}`, `5`는 `FromJson`의 항목 수 검사(`rows.rewards.Length`)에서 `NullReferenceException`이 나 실패했다. 동작이 없어서 실패한 것이다. 키가 빠진 두 시나리오는 이미 통과한다.

## Play로 확인 (시나리오 아님)

- Given 서버가 켜져 있고 서버 CSV의 1일차를 `Gold 300`으로 바꿨다, When `GameScene`에서 출석 창을 연다, Then 1일차 칸에 300이 보인다(에셋의 1일차는 100이다). 확인 뒤 CSV를 되돌린다.
- Given 서버가 보상표를 주지 못한다(예: 서버 CSV가 없어 500), When 출석 창을 연다, Then 에셋의 보상(1일차 100)으로 창이 열리고 Console에는 경고 한 줄만 남으며 오류는 없다.
- Given 서버의 보상표를 받은 상태, When 1일차를 수령한다, Then 서버 보상만큼 재화가 늘고 칸이 체크된다.

`ServerAttendanceRewardTableRepository`의 경고와 `null`, `AttendanceManager`의 요청·교체·대체값, `UI_AttendancePopup`의 다시 그리기는 위 세 항목으로 확인한다.

### Play 확인 준비

공통 준비:

- 게임 서버는 `http://127.0.0.1:8000`이다. `capybara-server`의 `tables/AttendanceRewardTable.csv`를 요청마다 읽으므로 서버를 다시 켜지 않고 CSV만 바꾼다. 서버 프로세스는 끄거나 다시 켜지 않는다.
- 시험 계정은 새 이메일 `att6-play-20261211152446@test.com`과 비밀번호 `Att6play2026`이다. `LoginScene`에서 Play를 시작해 `UI_Login`의 이메일·비밀번호 칸에 글을 넣고 로그인 버튼을 누른다. 조건 1에서 가입하고 조건 2·3에서는 같은 계정으로 로그인한다. 조건 3 전까지는 수령하지 않으므로 세 조건 모두 수령 0칸에서 시작한다.
- 출석 창은 HUD의 출석 버튼(`UI_AttendanceButton`)으로 연다. 서버의 답을 기다리도록 `GameScene`에 들어오고 2초 뒤에 연다.
- 캡처는 Play 중의 Game 화면(1080×2400)을 `play/issue-6-{조건}.png`로 남긴다.
- 조건마다 Play를 멈추고 서버 CSV를 되돌린다(`git -C …/capybara-server checkout -- tables/AttendanceRewardTable.csv` 또는 이름 되돌리기, 그 뒤 `git status` 깨끗함 확인). 마지막에 이 계정으로 생긴 PlayerPrefs 키(`Auth_{이메일}`, `{이메일}_Currency_Gold`, `{이메일}_Currency_Gem`, `{이메일}_Attendance_ClaimedCount`, `{이메일}_Attendance_LastClaimDate`)만 지운다.

| 조건 | 순서 | 준비한 값 | 기대 관찰 |
| --- | --- | --- | --- |
| 1 | CSV의 `1,Gold,100` 행을 `1,Gold,300`으로 바꾼다(CRLF 유지) → curl로 1일차 `amount` 300 확인 → Play, 가입, 출석 창 열기 → 캡처 → Play 종료, CSV 되돌리기 | 서버 1일차 Gold 300, 에셋 1일차 Gold 100, 새 계정(수령 0칸) | 1일차 칸에 「1일차 +300 골드」가 보인다. 나머지 칸은 서버 값(2·4·5일 100 골드, 3·6일 5 젬, 7일 100 젬)이다. 게임 Console 오류·경고 없음 |
| 2 | CSV 이름을 `AttendanceRewardTable.csv.bak`으로 바꾼다 → curl로 500 확인 → Play, 로그인, 출석 창 열기 → 캡처 → Play 종료, 이름 되돌리고 curl 200 확인 | 서버 500, 에셋 1일차 Gold 100, 같은 계정(수령 0칸) | 1일차 칸에 에셋 값 「1일차 +100 골드」가 보인다. 게임 Console 경고는 「출석 보상표를 서버에서 받지 못해 에셋 보상을 씁니다(상태 500).」 한 줄이고 오류는 없다 |
| 3 | CSV 1일차를 다시 `1,Gold,300`으로 바꾸고 curl 확인 → Play, 로그인, 출석 창 열기(1일차 +300 골드 확인) → 수령 버튼 누르기 → 캡처 → Play 종료, CSV 되돌리기 | 서버 1일차 Gold 300(에셋 100과 구별), 같은 계정(수령 0칸), 수령 직전 골드 G | 골드가 G+300이 된다. 1일차 칸에 Check·DoneCover가 켜지고 수령 버튼이 비활성, 문구가 「오늘 보상을 받았어요. 내일 또 오세요!」로 바뀐다. 게임 Console 오류·경고 없음 |

오리의 자동 공격으로 골드가 계속 오르므로, 조건 3은 수령 버튼을 누르는 같은 프레임에서 누르기 앞뒤의 골드를 읽어 차이를 잰다.

## 완료 조건 대조

| 이슈의 EditMode 완료 조건 | 덮는 시나리오 |
| --- | --- |
| 서버가 보낸 7일치 JSON을 읽으면 1일차 Gold 100, 3일차 Gem 5, 7일차 Gem 100 | 정상 1 (`FromJson`과 `GetReward`, 1~7일차 전부) |
| 일차 순서가 뒤섞인 7일치 JSON은 행의 순서가 아니라 일차로 보상을 찾는다 | 정상 2 (3·7·1·5·2·6·4 순서, 일차×10) |
| 6일치만 있으면 항목 수가 틀렸다는 `FormatException` | 예외 1 (6일치, 「항목 수」) |
| 같은 일차가 두 번 있거나 1~7 밖의 일차가 있으면 일차가 틀렸다는 `FormatException` | 예외 2 (3일차 두 번, 「같은 일차」), 예외 3 (day 0·8, 「일차는 1~7」) |
| 종류가 `Gold`·`Gem`이 아닌 행이 있으면 종류가 틀렸다는 `FormatException` | 예외 4 (`Count`·`Silver`·`gold`·`0`, 「보상 종류」) |
| 수량이 0이나 음수인 행이 있으면 수량이 틀렸다는 `FormatException` | 예외 5 (0·-100, 「수량」) |
| 비었거나 JSON이 아닌 글자면 `FormatException` | 예외 6 (`null`·`""`·`"   "`·`not json`) |
| 읽은 보상표에 0일차나 8일차를 물으면 `ArgumentOutOfRangeException` | 예외 8 (`GetReward` 0·8, `ParamName` `day`) |

완료 조건 밖에서 더한 것 (시그니처의 경계·예외에서 나온 것):

- 경계 1: 1일차 수량 0.5는 그대로 쓴다. 「유한한 양수」 규칙의 경계이며, 에셋 보상 검사(이슈 1)와 같은 기준이다.
- 경계 2: 8행이면 「항목 수」 `FormatException`이다. 항목 수 규칙의 반대쪽 경계다(7+1).
- 경계 3: 빈 배열 `[]`이면 「항목 수」 `FormatException`이다. 읽을 수 있는 JSON이지만 행이 없는 경우다.
- 예외 7: 이유가 여럿이면 한 `FormatException`에 모은다. 「실패하는 경우」 표의 「위 이유가 여럿이다」 줄에서 나왔다.

## 자율 루프 STOP

- 단계: Play 확인 (조건 1)
- 시나리오 OK(13개), Red OK(신규 22개 미구현 실패, 기존 통과), Green OK(1회차, EditMode 130개 통과, 테스트 지문 변화 없음), 화면 연결 OK(`CapybaraClicker.Server` asmdef, `IAttendanceRewardTableRepository`, `ServerAttendanceRewardTableRepository`, `AttendanceManager`, `UI_AttendancePopup` 다시 그리기).
- 조건 1 관찰: 서버 CSV 1일차를 300으로 바꾸자 `AttendanceManager.GetReward(1)`이 Gold 300이고 출석 창 1일차 글이 `+300`이었다. Console 오류·경고 0.
- 중단 이유: `GameScene`에 켜진 채로 놓인 `UI_RoulettePopup`(커밋 `8a7c392`, Canvas Sorting Order 20)이 출석 창과 HUD 출석 버튼을 덮어, 1일차 칸을 화면에서 확인할 수 없고 출석 버튼 입력도 막힌다. 룰렛 창을 끄는 것은 이 이슈 밖의 씬 변경이라 사람이 판단한다.
- 정리: Play를 멈췄고 서버 CSV를 되돌렸다(git 깨끗, 1일차 100). 시험 계정 키 두 개만 지웠다. 조건 2·3은 실행하지 않았다.

## Play 확인 결과 (재실행)

커밋 `e5ffee7`로 `UI_RoulettePopup`이 처음에 꺼진 상태에서 다시 확인했다. 시험 계정은 새 이메일 `att6-play-20261211153336@test.com`(비밀번호 `Att6play2026`)이다. 조건 1에서 가입하고 조건 2·3에서 같은 계정으로 로그인했다. 조건마다 `LoginScene`에서 새 Play를 시작했다. `UI_Login`의 이메일·비밀번호 칸에 글을 넣고 로그인 버튼을 눌렀다. `GameScene`에 들어오고 2초가 지난 뒤 HUD 출석 버튼(`AttendanceButton`)으로 창을 열었다. 세 번 모두 그 자리의 UI 레이캐스트 맨 위가 `AttendanceButton`이어서, 덮는 창이 없었다. 캡처는 Play 중의 Game 화면(1080×2400)이다. Console은 조건마다 Play 전에 비웠다.

| 조건 | 관찰 | 캡처 | Console |
| --- | --- | --- | --- |
| 1. 서버 CSV 1일차 `Gold 300` → 출석 창 1일차 300 | CSV의 `1,Gold,100`을 `1,Gold,300`으로 바꿨다(CRLF 유지). curl의 1일차 `amount`는 300이었다. Play에서 `AttendanceManager`의 `_serverRewards`를 받았고 `GetReward(1)`은 Gold 300이었다. 창의 1일차 칸은 「1일차 +300 골드」(골드 아이콘, 받을 칸 강조)였다. 2·4·5일은 +100 골드, 3·6일은 +5 젬, 7일은 +100 젬으로 서버 값과 같았다. 수령 버튼은 켜져 있었고 문구는 「오늘 출석 보상을 받으세요.」였다. 확인 뒤 Play를 멈추고 `git checkout`으로 CSV를 되돌렸다(git 깨끗). | [play/issue-6-1.png](play/issue-6-1.png) | 로그 1(「로그인 성공! …」), 경고 0, 오류 0 |
| 2. 서버 500 → 에셋 보상(1일차 100), 경고 한 줄 | CSV 이름을 `AttendanceRewardTable.csv.bak`으로 바꾸자 curl이 `HTTP 500`을 돌려줬다. 새 Play에서 `_serverRewards`는 `null`이었고 `GetReward(1)`은 에셋 값 Gold 100이었다. 창의 1일차 칸은 「1일차 +100 골드」였다. 나머지는 2·4·5일 +100 골드, 3·6일 +5 젬, 7일 +100 젬(에셋)이었다. 확인 뒤 Play를 멈추고 이름을 되돌렸다. 그 뒤 curl은 200, 1일차 100이었고 git은 깨끗했다. | [play/issue-6-2.png](play/issue-6-2.png) | 경고 1: 「출석 보상표를 서버에서 받지 못해 에셋 보상을 씁니다(상태 500).」(`ServerAttendanceRewardTableRepository.cs:19`). 오류 0, 그 밖의 로그는 「로그인 성공! …」 1 |
| 3. 서버 보상표 받은 상태 → 1일차 수령 시 서버 보상만큼 증가, 칸 체크 | CSV 1일차를 다시 `1,Gold,300`으로 바꿨고 curl로 300을 확인했다. 새 Play에서 `_serverRewards`를 받았고, 창 1일차는 「1일차 +300 골드」, 수령 0칸이었다. 수령 버튼 자리의 레이캐스트 클릭 대상은 `ClaimButton`이었다. 수령 버튼을 누른 같은 프레임에서 골드는 66 → 366(+300)이었고 젬은 0 → 0이었다. 1일차 칸은 Check·DoneCover가 켜지고 Ready가 꺼졌다. 수령 버튼은 비활성이 됐다. 문구는 「오늘 보상을 받았어요. 내일 또 오세요!」였다. 수령한 칸은 1이고 받을 칸은 없으며, HUD 빨간 점은 꺼졌다. 캡처 때 HUD 골드 368은 오리의 자동 공격이 더한 값이다. 확인 뒤 Play를 멈추고 `git checkout`으로 CSV를 되돌렸다. | [play/issue-6-3.png](play/issue-6-3.png) | 로그 1(「로그인 성공! …」), 경고 0, 오류 0 |

정리:

- Play를 멈췄다. 서버 저장소의 `git status`가 깨끗하고, curl 1일차는 `amount` 100이다. 서버 프로세스는 건드리지 않았다.
- 이 계정으로 생긴 PlayerPrefs 키 네 개만 지웠다. `Auth_att6-play-20261211153336@test.com`과, 이메일 뒤에 `_Attendance_ClaimedCount`·`_Attendance_LastClaimDate`·`_Currency_Gold`가 붙은 키다. `_Currency_Gem`과 `_Upgrade_*` 키는 생기지 않았다.
- 씬은 저장하지 않았고 Editor에서 `GameScene`을 다시 열어 두었다.

## 리팩터

EditMode 테스트 136개 통과 유지, 고친 항목 2개, 포기한 항목 0개, 알림 5개. 항목마다 EditMode 테스트를 모두 돌렸다. 마지막 전체 실행도 136개 통과, 실패 0이다. Console 컴파일 오류는 0이고 `dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn`도 통과했다.

1. 중복 (`AttendanceRewardList.cs`의 `FromJson`)
   - 전: 「출석 보상표 JSON을 읽을 수 없습니다.」 문자열이 `FormatException` 세 곳에 같은 글자로 있었다.
   - 후: `private const string UnreadableJsonMessage` 하나로 모았다. 메시지 글자와 `InnerException`은 그대로다.
2. 규칙 위반: 단계마다 주석 (`UI_AttendancePopup.cs`의 `Refresh`)
   - 전: 이번 이슈가 칸 그리기 단계에 주석을 더했다. 그래서 이어지는 수령 버튼·문구 단계만 주석 없이 남았다.
   - 후: 그 단계 위에 한국어 주석 한 줄을 더했다. 코드는 그대로다.

Play 조건에 주는 영향: 항목 1은 같은 글자를 상수로 옮긴 것이다. 그래서 저장소의 경고 문구와 `null` 대체(조건 2)는 바뀌지 않는다. 항목 2는 주석만 더했다. 그래서 창 다시 그리기(조건 1·3)는 바뀌지 않는다. `AttendanceManager`는 고치지 않았다.

알림 (고치지 않음):

- `AttendanceRewardList.cs`의 `RewardRow`·`RewardRows`는 소문자 public 필드를 쓴다. 시그니처의 「내가 정한 것」이 `JsonUtility` 키를 맞추려고 정한 구조라 그대로 둔다.
- `AttendanceRewardList.GetReward`의 일차 범위 검사와 메시지는 `AttendanceRewardTableSO.GetReward`와 같다. 하나로 모으려면 이슈 밖 파일을 고쳐야 해서 그대로 둔다.
- 타입 이름에 `List`(`AttendanceRewardList`)와 `Table`(`IAttendanceRewardTableRepository`)이 섞여 있다. 시그니처가 정했고 테스트가 쓰는 이름이라 바꾸지 않는다.
- `IAttendanceRewardTableRepository`는 구현이 하나뿐이다. `outgame.md`가 「Repository는 Domain 인터페이스를 구현하고, Manager는 구현을 인터페이스로 보관한다」고 정해서 그대로 둔다.
- `AttendanceManager.LoadRewardTableAsync`의 두 조기 반환(`rewards == null`, `this == null`)은 이유가 달라 단계 주석을 따로 둔다. 합치지 않는다.

## 단계별 결과

| 단계 | 결과 | 근거 |
| --- | --- | --- |
| 시나리오 | OK | 시나리오 13개, EditMode 조건 8개, Play 조건 3개 |
| Red | OK | 새 테스트 22개 미구현 실패, 기존 테스트 통과 |
| Green | OK | 1회차, EditMode 130개 통과, 테스트 지문 변화 없음 |
| 화면 연결 | OK | `CapybaraClicker.Server` asmdef, 저장소, `AttendanceManager` 시작 요청, 출석 창 다시 그리기. 씬·프리팹 변경 없음 |
| Play 확인 | 1회차 STOP, 재실행 OK | 켜진 룰렛 창이 출석 창을 덮어 멈췄다. `e5ffee7`로 룰렛 창을 끈 뒤 조건 1~3 통과(`play/issue-6-1.png`~`issue-6-3.png`) |
| 완료 조건 검증 | OK | EditMode 8개, Play 3개 모두 근거 있음. 배열이 아닌 JSON에서 `NullReferenceException`이 날 수 있다는 위험을 찾았다 |
| 보충 Red | OK | 「검증에서 더한 시나리오」 6개: 3개 동작 누락으로 실패, 3개 이미 동작 |
| 보충 Green | OK | 1회차, EditMode 136개 통과, 테스트 지문 변화 없음 |
| 리팩터 | OK | 오류 문구 상수로 모으기, 출석 창 단계 주석. EditMode 136개 통과, 되돌린 항목 없음 |
