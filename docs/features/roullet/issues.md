# 룰렛 이슈

규칙과 화면은 [확정 스펙](spec-fixed.md), 구조와 기술 결정은 [PRD](prd.md)와 [ADR](adr.md)을 따른다. 문서가 어긋나면 PRD가 우선한다.

이슈마다 `GameScene`에서 확인할 수 있는 동작 하나를 만든다. 기존 씬·프리팹의 연결은 Unity Editor에서 저장한다. 전체 EditMode 통과, Unity Console 컴파일 오류 없음, `dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn` 통과, 조건별 Play 관찰을 공통 완료 조건으로 둔다. 화면은 1080×2400에서 확인한다. 테스트는 `Assets/01_Script/Tests/Editor/Roulette/`에 둔다.

날짜가 걸린 Play 확인은 기기 시계를 바꾸지 않는다. Play 전에 시험 계정의 PlayerPrefs 값을 준비하거나, Play 중 `RouletteManager`의 날짜 공급자를 시험용 날짜로 바꿔 확인한다.

| # | 제목 | 끝내면 화면에서 보이는 동작 | 선행 이슈 |
| --- | --- | --- | --- |
| 1 | 룰렛 창을 열어 휠과 남은 횟수 보기 | HUD 룰렛 버튼에 `RedDot`이 켜져 있고, 누르면 데이터의 수량이 적힌 휠과 "남은 횟수: 3/3"이 보인다. 저장된 기록에 따라 0/3과 안내 문구도 보인다. | 없음 |
| 2 | 돌려서 젬 받기 | 돌리기를 누르면 휠이 약 3초 돌아 당첨 칸에 멈추고, 그 순간 HUD 젬, 남은 횟수, `RedDot`, 결과 문구가 함께 바뀐다. 3번 돌리면 막힌다. | 1 |
| 3 | 꽝·벌칙 칸과 자정 갱신 | 꽝 칸은 젬이 그대로이고, 벌칙 칸은 젬을 0까지만 잃는다. 플레이 중 날짜가 바뀌면 `RedDot`과 열린 창이 바로 3/3으로 돌아온다. | 2 |

## 이슈 1. 룰렛 창을 열어 휠과 남은 횟수 보기

### 설명

룰렛의 읽기 경로를 끝까지 연결한다. 돌리기는 아직 하지 않는다.

- 선행 작업(별도 `refactor` 커밋, PRD ADR-2): `IDateProvider`, `DeviceDateProvider`를 `Assets/01_Script/Core/Time`으로 옮기고 `CapybaraClicker.Domain` asmref를 둔다. 출석 동작과 테스트는 그대로여야 한다.
- `4.Domain`: `RouletteSlot`, `RouletteTableSO`(`GetSlots`, `LogWarnings`), `RouletteSpins`(`IReadOnlyRouletteSpins`, 생성자 불변식, `GetRemaining`, `GetStatus`), `RouletteStatus`, `IRouletteRepository`.
- `5.Repository`: `PlayerPrefsRouletteRepository(email)`의 `Load`/`Save`(ADR 4장의 키, 깨진 값 복구, `PlayerPrefs.Save()`).
- `3.Manager`: `RouletteManager`의 `OnAwake`(테이블 확인, 경고, 날짜 공급자, 로그인 계정의 저장소와 불러오기), 읽기(`State`, `GetStatus`, `GetRemaining`, `GetSlots`), `OnRouletteChanged` 선언.
- `UI`: `UI_RouletteButton`(누르면 창을 열고, 남은 횟수가 1 이상일 때만 `RedDot`), `UI_RoulettePopup`(처음에는 꺼져 있음, 열 때 휠 기본 각도, `Amount0~5`를 데이터로, `RemainingText`, 0이면 `SpinButton`을 막고 "내일 다시 돌릴 수 있어요", `CloseButton`으로만 닫음).
- 에셋과 씬: `Assets/07_Data/RouletteTable.asset`(1·2·3·5·10·30젬, 가중치 35·25·20·12·6·2). `GameScene`의 `--- Manager ---`에 `RouletteManager`를 두고 테이블을 연결한다. HUD에 `UI_RouletteButton`을, `--- UI ---`의 HUD 안에 꺼진 `UI_RoulettePopup`을 배치하고 참조를 연결한다.

### 완료 조건 (EditMode 테스트)

- Given 기록이 없는(0회, 날짜 없음) 상태, When 오늘 날짜로 남은 횟수와 상태를 구한다, Then 3이고 `Spinnable`이다.
- Given 오늘 3회를 쓴 상태, When 오늘 날짜로 구한다, Then 0이고 `NoSpinsLeft`다.
- Given 어제 3회를 쓴 상태, When 오늘 날짜로 구한다, Then 3이고 `Spinnable`이다.
- Given 마지막 날짜가 내일인 상태, When 오늘 날짜로 구한다, Then 0이고 `BlockedFutureDate`다.
- Given 사용 횟수가 0~3 밖이거나, 0회인데 날짜가 있거나, 1회 이상인데 날짜가 없는 값, When 엔티티를 만든다, Then 예외가 난다.
- Given 8개 항목, When `GetSlots()`를 부른다, Then 앞 6개만 순서대로 돌려준다.
- Given 4개 항목, When `GetSlots()`를 부른다, Then 6칸을 돌려주고 4·5번은 빈 칸이다.
- Given 항목이 없음, When `GetSlots()`를 부른다, Then 6칸 모두 빈 칸이다.
- Given 수량이 0이나 음수이고 가중치가 정상인 6개 항목, When `LogWarnings()`를 부른다, Then 경고가 남지 않는다.
- Given 키가 없는 이메일, When `Load()`한다, Then 0회, 날짜 없음이다.
- Given 저장한 기록, When 같은 이메일로 `Load()`한다, Then 같은 횟수와 날짜다. 다른 이메일로 `Load()`하면 0회, 날짜 없음이다.
- Given 횟수가 범위 밖, 날짜를 읽을 수 없음, 횟수와 날짜 유무가 맞지 않는 저장 값, When `Load()`한다, Then 경고를 남기고 0회, 날짜 없음이다.

### 완료 조건 (Play로 확인)

- Given 처음 로그인한 시험 계정, When `GameScene`에 들어간다, Then 룰렛 창은 열려 있지 않고 HUD 룰렛 버튼의 `RedDot`이 켜져 있다.
- Given `GameScene`에 들어온 상태, When 룰렛 버튼을 누른다, Then 창이 열리고 `Amount0~5`가 1, 2, 3, 5, 10, 30이며 `RemainingText`는 "남은 횟수: 3/3", `SpinButton`은 누를 수 있고 `MessageText`는 비어 있다.
- Given 창을 연 상태, When `CloseButton`을 누른다, Then 창이 닫히고 `RedDot`은 켜져 있다.
- Given 시험 계정의 오늘 사용 횟수를 3으로 저장한 상태, When 창을 연다, Then `RedDot`은 꺼져 있고 `RemainingText`는 "남은 횟수: 0/3", `SpinButton`은 막혀 있으며 `MessageText`는 "내일 다시 돌릴 수 있어요"다.
- Given 마지막 날짜를 내일로 저장한 상태, When 창을 연다, Then 위와 같이 0/3으로 막히고 `RedDot`도 꺼져 있다.
- Given 날짜 값을 깨진 문자열로 저장한 상태, When `GameScene`에 들어간다, Then Console에 경고가 한 줄 남고 창은 3/3으로 열린다.
- 출석 창은 날짜 공급자 이동 전과 같이 열리고 출석 EditMode 테스트가 모두 통과한다.

## 이슈 2. 돌려서 젬 받기

### 설명

ADR의 핵심 흐름(누를 때 확정·저장, 화면은 회전이 끝난 뒤)을 연결한다. 이 이슈에서는 기본 데이터(모두 양수)로 젬을 받는 경로를 만든다. 꽝·벌칙의 반영은 이슈 3에서 한다.

- `4.Domain`: `RouletteTableSO.Pick(roll)`, `RouletteSpins.TryConsume(today)`, `IRandomSource`, `RouletteSpinResult`.
- `5.Repository`: `UnityRandomSource`.
- `3.Manager`: `Draw()`, `TryConsume()`(성공하면 저장하고 `OnRouletteChanged`).
- `2.UseCase`: `SpinRouletteUseCase`의 `CanExecute()`와 `Execute()`(뽑기 → 횟수 차감·저장 → 양수면 `CurrencyManager.Add` → 결과). 0·음수 칸은 결과만 돌려준다.
- `UI`: `UI_Currency.HoldGem/ReleaseGem`, `UI_RouletteButton.HoldRedDot/ReleaseRedDot`과 `OnRouletteChanged` 구독, `UI_RoulettePopup`의 돌리기 순서(ADR 4장, 보류를 `Execute`보다 먼저), DOTween 회전, 회전 중 버튼 막기, "젬 N개 획득!".

### 완료 조건 (EditMode 테스트)

- Given 기본 데이터(가중치 35·25·20·12·6·2), When `roll`이 0, 0.3499, 0.35, 0.98, 0.9999다, Then 각각 0, 0, 1, 5, 5번 칸이다.
- Given 2번 칸 가중치가 음수, When 원래 2번 칸 구간의 `roll`을 넣는다, Then 2번 칸은 나오지 않는다.
- Given 4개 항목과 빈 칸 2개, When `roll`을 0부터 1 미만까지 고르게 넣는다, Then 4·5번 칸은 나오지 않는다.
- Given 6개 항목의 가중치 합이 0, When `roll` 0, 0.5, 0.99를 넣는다, Then 각각 0, 3, 5번 칸이다.
- Given 3개 항목의 가중치 합이 0, When `roll`을 넣는다, Then 0~2번 칸만 같은 확률로 나온다.
- Given 항목이 없음, When `Pick`한다, Then `-1`이다.
- Given 오늘 0회, When 오늘 날짜로 세 번 `TryConsume`한다, Then 모두 `true`이고 남은 횟수가 2, 1, 0이 된다.
- Given 오늘 3회, When `TryConsume`한다, Then `false`이고 횟수와 날짜가 그대로다.
- Given 어제 3회, When 오늘 날짜로 `TryConsume`한다, Then `true`이고 오늘 남은 횟수는 2다.
- Given 마지막 날짜가 미래, When `TryConsume`한다, Then `false`이고 아무것도 바뀌지 않는다.

### 완료 조건 (Play로 확인)

- Given 3/3이고 젬이 G개, When `SpinButton`을 누른다, Then 직전 문구가 지워지고, 휠이 한 바퀴 이상 돌다 약 3초 뒤 멈추며, 회전 중에는 `SpinButton`·`CloseButton`을 누를 수 없고 HUD 젬은 G, `RemainingText`는 "3/3" 그대로다.
- Given 위 회전 중, When 카피바라를 누른다, Then HUD 골드는 바로 오른다.
- Given 휠이 멈춘 순간, When 화면을 본다, Then `Pin` 아래 칸의 수량 N만큼 HUD 젬이 G+N, `RemainingText`는 "남은 횟수: 2/3", `MessageText`는 "젬 N개 획득!"이다.
- Given 2/3, When 두 번 더 돌린다, Then 마지막 회전이 멈추는 순간 `RedDot`이 꺼지고 `RemainingText`는 "0/3", `SpinButton`은 막히며 `MessageText`는 결과 문구다.
- Given 0/3에서 창을 닫은 상태, When 다시 연다, Then 휠은 기본 각도이고 `MessageText`는 "내일 다시 돌릴 수 있어요"다.
- Given 회전 중, When Play를 멈췄다가 다시 로그인해 창을 연다, Then 횟수는 이미 1 줄어 있고 HUD 젬도 당첨 수량만큼 바뀌어 있다.

## 이슈 3. 꽝·벌칙 칸과 자정 갱신

### 설명

수량이 0이거나 음수인 칸의 반영과 플레이 중 날짜가 바뀌는 경우를 완성한다.

- `4.Domain`: 벌칙으로 잃을 양을 구하는 작은 함수(잔액과 수량 → 실제로 바뀐 양).
- `2.UseCase`: `Execute()`의 반영을 완성한다. 0이면 그대로, 음수면 잃을 양만큼 `TrySpend`(잔액 0이면 부르지 않음)하고 `AppliedAmount`에 음수로 담는다. 반영이 실패하면 오류 로그를 남긴다.
- `3.Manager`: `Update`에서 오늘 날짜를 마지막으로 본 날짜와 비교해 바뀌면 `OnRouletteChanged`.
- `UI`: 결과 문구 "꽝! 다음 기회에", "젬 N개를 잃었어요". 회전 중이 아닐 때 날짜 변경 알림이 오면 `RemainingText`·`SpinButton`을 다시 그리고 "내일 다시 돌릴 수 있어요"를 지운다. 회전 중이면 멈춘 뒤 한 번 다시 그린다. `UI_RouletteButton`은 날짜 변경으로 `RedDot`을 다시 켠다.

### 완료 조건 (EditMode 테스트)

- Given 잔액 10, 수량 -5, When 반영할 양을 구한다, Then -5다.
- Given 잔액 3, 수량 -5, When 반영할 양을 구한다, Then -3이다.
- Given 잔액 0, 수량 -5, When 반영할 양을 구한다, Then 0이다.
- Given 수량 0, When 반영할 양을 구한다, Then 0이다.
- Given 잔액 10, 수량 5, When 반영할 양을 구한다, Then 5다.
- Given 어제 3회째를 쓴 기록, When 오늘 날짜로 남은 횟수를 구한다, Then 3이다.

### 완료 조건 (Play로 확인)

- Given `RouletteTable.asset`의 한 칸 수량을 0으로 바꾸고 그 칸에만 가중치를 준 상태, When 돌린다, Then 멈춘 뒤 HUD 젬은 그대로, `RemainingText`는 1 줄고 `MessageText`는 "꽝! 다음 기회에"다.
- Given 한 칸 수량을 -5로 바꾸고 그 칸에만 가중치를 준 상태에서 젬이 10개, When 돌린다, Then 회전 중 HUD 젬은 10이고 멈춘 뒤 5가 되며 "젬 5개를 잃었어요"가 뜬다.
- Given 같은 설정에서 젬이 3개, When 돌린다, Then 멈춘 뒤 HUD 젬은 0이고 "젬 3개를 잃었어요"가 뜬다.
- Given 0/3으로 창을 열어 둔 상태, When Play 중 날짜 공급자를 다음 날로 바꾼다, Then 바로 `RemainingText`가 "남은 횟수: 3/3"이 되고 `SpinButton`이 켜지며 "내일 다시 돌릴 수 있어요"가 지워지고 HUD `RedDot`이 켜진다.
- Given 0/3으로 창을 닫아 둔 상태, When 날짜 공급자를 다음 날로 바꾼다, Then HUD `RedDot`이 바로 켜진다.
- 테스트를 위해 바꾼 `RouletteTable.asset` 값은 원래대로 되돌린다.

**기기에서 별도 확인** · 회전 중 앱을 백그라운드로 보냈다가 돌아오면 회전이 이어지거나 멈춘 상태이고, 멈춘 뒤 젬, 횟수, 문구가 정상으로 보인다.
