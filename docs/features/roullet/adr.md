# ADR: 룰렛 구조 — 누를 때 확정·저장하고, 화면은 회전이 끝난 뒤 보여 준다

상태: 확정

## 1. 맥락

- 휠은 약 3초 돌고, 화면의 젬·남은 횟수·`RedDot`·결과 문구는 휠이 멈춘 뒤에 함께 바뀌어야 한다([확정 스펙](spec-fixed.md) 「흐름」).
- 아웃게임 규칙(`.claude/rules/outgame.md`)은 UI → UseCase → Manager → Domain 방향이고, 여러 매니저(룰렛 횟수와 재화)를 바꾸는 일은 UseCase가 맡는다. Manager는 상태를 바꾸고 저장한 뒤 변경 이벤트를 발행한다.
- 출석은 버튼 한 번에 `ClaimAttendanceUseCase.Execute` 한 번이고, 기록을 먼저 저장한 뒤 재화를 준다. `CurrencyManager.Add`·`TrySpend`는 바뀐 즉시 `OnCurrencyChanged`를 일으켜 HUD가 바로 바뀐다.
- 3초 동안 "반영 대기 중인 결과"를 누가 드느냐가 문제다.

## 2. 고려한 대안

### 대안 A: 누를 때 뽑고 바로 저장·지급한다. 화면 반영만 회전이 끝날 때까지 미룬다

- `SpinRouletteUseCase.Execute`가 뽑기 → 횟수 차감·저장 → 젬 반영을 한 번에 끝내고 결과 값 객체를 돌려준다.
- UI는 결과로 휠을 멈출 칸과 결과 문구를 정한다. HUD 젬과 `RedDot`은 회전이 끝날 때까지 그리기를 보류한다.
- 좋은 점: 도메인과 매니저에 대기 상태가 없다. 출석과 같은 모양이다. 강제 종료로 결과를 다시 뽑을 수 없다.
- 나쁜 점: HUD 젬과 `RedDot`에 보류 장치가 필요하다. 회전 중 다른 경로(출석)로 받은 젬도 멈춘 뒤에 보인다.

### 대안 B: 누를 때 뽑아 팝업이 들고 있다가, 멈추면 UseCase로 저장·지급한다

- 스펙 원안(멈추는 순간 반영)에 가깝다.
- 나쁜 점: 도메인 결과를 UI가 3초 동안 들고 있다. 회전 중 강제 종료하면 다시 뽑을 수 있다. 회전 중 자정이 지나면 멈춘 날짜로 처리해야 해서 규칙이 복잡하다.

### 대안 C: 매니저가 회전 세션(결과, 시작 시각)을 들고, 시간이 다 되면 스스로 저장·지급한다

- 나쁜 점: 매니저가 연출 시간을 알아야 하고, 재화까지 바꾸게 되어 "Manager는 자기 도메인만"이라는 규칙과 부딪힌다.

## 3. 결정

**대안 A**를 채택한다.

### 근거

1. 3초 동안 도메인 상태를 들 자리가 필요 없다. 확정과 저장을 한 번에 끝낸다.
2. 계층 규칙을 어기지 않는다. 재화가 끼는 일은 UseCase가, 횟수는 매니저가 맡고, 매니저는 연출 시간을 모른다.
3. 출석과 같은 모양이다. 다른 점은 "뽑기", "음수 수량", "화면 반영 보류" 셋이다.
4. 강제 종료로 결과를 다시 뽑는 허점이 없다.
5. 대가는 UI 보류 장치 두 개(HUD 젬, `RedDot`)이고 둘 다 UI 안에서 끝난다.

### 스펙에 반영한 것

확정 스펙은 이 결정에 맞춰 썼다. 원안(멈추는 순간 반영)과 달라진 것은 셋이다.

| 항목 | 원안 | 이 결정 |
| --- | --- | --- |
| 횟수 차감과 젬 반영 시점 | 휠이 멈추는 순간 | 누른 순간 저장, 화면은 멈춘 뒤 |
| 회전 중 자정 | 멈춘 시점의 날짜 | 누른 시점의 날짜 |
| 회전 중 강제 종료 | 없던 일이 된다 | 이미 반영돼 있다 |

## 4. 구성

도메인 폴더는 `Assets/01_Script/Outgame/Roulette`, UI 폴더는 `Assets/01_Script/UI/Roulette`다.

### 공용 (선행 작업)

- 출석의 `IDateProvider`, `DeviceDateProvider`를 `Assets/01_Script/Outgame/Attendance/4.Domain`에서 `Assets/01_Script/Core/Time`으로 옮긴다. `Core/Time`에는 `CapybaraClicker.Domain` asmref를 둔다. 출석 코드와 테스트는 경로만 바뀌고 동작은 같다. 에셋 이동은 Unity Editor에서 `.meta`와 함께 한다.

### 4.Domain

| 이름 | 종류 | 맡는 일 |
| --- | --- | --- |
| `RouletteSlot` | `[Serializable]` 기획 값 | 재화 종류(젬), 수량(`double`, 0과 음수 허용), 가중치(`double`)를 든다. 음수 수량이 있어서 `Currency`로 담지 않는다. 빈 칸 여부를 알려 준다. |
| `RouletteTableSO` | ScriptableObject | `RouletteSlot` 목록을 든다. 에셋은 `Assets/07_Data/RouletteTable.asset`. 데이터 오류 보정(`GetSlots`), 뽑기(`Pick`), 경고(`LogWarnings`)를 맡는다. |
| `RouletteSpins` | 엔티티 (`IReadOnlyRouletteSpins`) | 사용 횟수(0~3)와 마지막으로 돌린 날짜(`DateTime?`)를 든다. 출석의 `Attendance`와 같은 모양이다. 하루 3회는 엔티티의 상수다. |
| `RouletteStatus` | enum | `Spinnable`, `NoSpinsLeft`, `BlockedFutureDate`. |
| `RouletteSpinResult` | `readonly struct` 값 객체 | `IsSuccess`, `SlotIndex`, `AppliedAmount`(받은 양 +, 잃은 양 −, 꽝 0). |
| `IRouletteRepository` | 저장소 인터페이스 | `Save(RouletteSpins)`, `Load()`. |
| `IRandomSource` | 인터페이스 | `double NextDouble()`(0 이상 1 미만). 뽑기를 테스트에서 고정한다. |

- `RouletteSpins.GetRemaining(today)`: 마지막 날짜가 오늘이면 `3 - 사용 횟수`, 과거이거나 없으면 3, 미래면 0.
- `RouletteSpins.GetStatus(today)`: 마지막 날짜가 미래면 `BlockedFutureDate`, 남은 횟수가 0이면 `NoSpinsLeft`, 아니면 `Spinnable`.
- `RouletteSpins.TryConsume(today)`: 돌릴 수 있으면 날짜가 바뀐 경우 사용 횟수를 0으로 돌린 뒤 1 올리고 마지막 날짜를 오늘로 바꾼다. 돌릴 수 없으면 아무것도 바꾸지 않고 `false`.
- `RouletteTableSO.GetSlots()`: 항상 6칸. 6개보다 많으면 앞 6개, 모자라면 빈 칸(수량 표시 없음, 가중치 0), 음수 가중치는 0.
- `RouletteTableSO.Pick(roll)`: 보정한 가중치의 누적합에서 `roll`이 떨어진 칸. 가중치 합이 0이면 빈 칸이 아닌 칸끼리 같은 확률. 항목이 없으면 `-1`.
- 벌칙으로 잃을 양(`min(잔액, |수량|)`)은 EditMode로 확인할 수 있게 4.Domain의 작은 함수로 둔다.

### 5.Repository

- `PlayerPrefsRouletteRepository(string email)`: 키 `{이메일}_Roulette_UsedCount`(int), `{이메일}_Roulette_LastSpinDate`(`yyyy-MM-dd`, `CultureInfo.InvariantCulture`). 키가 없으면 0회·날짜 없음. 깨진 값(횟수 범위 밖, 날짜를 읽을 수 없음, 횟수와 날짜 유무가 맞지 않음)은 경고를 한 줄 남기고 0회·날짜 없음. `Save` 안에서 `PlayerPrefs.Save()`를 부른다.
- `UnityRandomSource : IRandomSource`: `UnityEngine.Random.value`를 1 미만으로 맞춰 돌려준다.

### 3.Manager

- `RouletteManager : SingletonBehaviour<RouletteManager>`, `--- Manager ---` 아래.
  - `OnAwake`: 테이블 연결 확인(없으면 `InvalidOperationException`), `LogWarnings()`, `DeviceDateProvider`·`UnityRandomSource` 생성, 로그인 계정이면 저장소 생성과 `Load()`.
  - `Update`: 오늘 날짜를 마지막으로 본 날짜와 비교해 바뀌었으면 `OnRouletteChanged`. 저장하지 않는다.
  - 읽기 `State`, `GetStatus()`, `GetRemaining()`, `GetSlots()`. `Draw()`는 칸 번호만 돌려준다. `TryConsume()`은 성공하면 저장하고 `OnRouletteChanged`.

### 2.UseCase

- `SpinRouletteUseCase`(일반 클래스, 상태 없음)
  - `CanExecute()`: `Spinnable`이고 빈 칸이 아닌 칸이 하나 이상.
  - `Execute()`: `CanExecute` 재확인 → `Draw()` → `TryConsume()`(기록 먼저) → 양수면 `CurrencyManager.Add`, 0이면 그대로, 음수면 잃을 양만큼 `TrySpend`(잔액 0이면 부르지 않음) → `RouletteSpinResult`.

### 1.Presentation

- `UI_Currency`(기존): `HoldGem()`은 젬 글자를 지금 값으로 고정하고, `ReleaseGem()`은 보류를 풀고 다시 그린다. 보류 중에도 골드는 갱신한다.
- `UI_RouletteButton`: 누르면 창을 연다. `RedDot`은 남은 횟수가 1 이상일 때만. `HoldRedDot()`/`ReleaseRedDot()`.
- `UI_RoulettePopup`: 처음에는 꺼져 있다. 열 때 휠을 기본 각도로, `Amount0~5`를 데이터로, 상태에 맞는 문구를 그린다. 돌리기 순서는 ① `CanExecute` ② 문구를 지우고 `SpinButton`·`CloseButton`을 막음 ③ `HoldGem`·`HoldRedDot` ④ `Execute`(실패면 되돌림) ⑤ DOTween으로 `Time.unscaledDeltaTime` 기준 약 3초, 한 바퀴 이상 돌다 `SlotIndex` 칸이 `Pin` 아래에 오게 감속 ⑥ 보류를 풀고 `RemainingText`·버튼·결과 문구를 그린다. 회전 중에 온 `OnRouletteChanged`는 멈춘 뒤 한 번 반영한다. `OnDisable`에서 회전 중이었다면 보류를 푼다.

## 5. 결과

- 좋음: 도메인·매니저가 단순하고 테스트하기 쉽다. 결과 재추첨이 불가능하다.
- 나쁨: 회전 중 출석으로 받은 젬도 HUD에는 멈춘 뒤에 보인다. 받아들인다.
