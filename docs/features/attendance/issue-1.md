# 이슈 1. 출석 창을 열고 7일 보상 보기

근거는 [이슈 목록](issues.md)과 [PRD](prd.md)다. 시그니처와 시나리오는 현재 프로젝트에 맞췄다.

## 시그니처

| 위치 | 시그니처 또는 연결 |
| --- | --- |
| `Outgame/Attendance/4.Domain` | `Attendance(int claimedCount = 0, DateTime? lastClaimDate = null)`, `CycleLength`, `ClaimedCount`, `LastClaimDate`, `CanClaim(DateTime)`, `GetClaimDay(DateTime)`, `GetCheckedCount(DateTime)`, `IReadOnlyAttendance` |
| `Outgame/Attendance/4.Domain` | `AttendanceRewardTableSO.GetReward(int day)`, 정적 `Validate(AttendanceRewardTableSO)`, 시작 시 오류를 한 번에 던지는 인스턴스 `Validate()`, `IDateProvider.Today`, `DeviceDateProvider` |
| `Outgame/Attendance/5.Repository` | `PlayerPrefsAttendanceRepository(string email)`, `Load()`; 이메일이 비어 있으면 `ArgumentException` |
| `Outgame/Attendance/3.Manager` · `2.UseCase` | `AttendanceManager.OnAwake()`, `GetDisplayState()`, `GetReward(int day)`, `ClaimAttendanceUseCase.CanExecute()` |
| `UI/Attendance` · `Assets/07_Data` | `UI_AttendanceButton`, `UI_AttendancePopup.Open()`, `AttendanceRewardTable.asset` |

## 테스트 시나리오

테스트 위치는 `Assets/01_Script/Tests/Editor/Attendance/`다.

- [x] [정상] 첫 상태는 받을 수 있고 받을 칸은 1이며 체크 수는 0이다.
- [x] [정상] 3칸을 오늘 받았으면 받을 칸이 없고 체크 3개를 유지한다. 어제 3칸을 받았으면 다음 칸은 4이며 체크 수는 3이다.
- [x] [정상] 실제 표를 검증하고 1~7일차의 재화 종류와 수량을 각각 확인한다.
- [x] [경계] 마지막 수령이 7일 전 또는 내일이어도 오늘이면 받을 수 있다. 시각이 다른 같은 날짜에는 받을 수 없다.
- [x] [경계] 생성자는 수령 날짜의 시각을 제거한다. 7칸의 표시와 다음 바퀴의 경계도 확인한다.
- [x] [경계] 양수 소수 보상 0.5를 그대로 읽는다. 항목이 6개 또는 8개면 항목 수 오류가 난다.
- [x] [예외] 보상 조회의 0일차와 8일차가 `ArgumentOutOfRangeException`을 던지고 허용 범위를 알려 준다.
- [x] [예외] 표가 연결되지 않았거나 0, 음수, NaN, 무한대, Gold·Gem 이외의 종류를 넣으면 원인을 알린다. 항목 수와 칸의 수량이 모두 잘못되면 두 원인을 함께 알린다.
- [x] [예외] -1칸과 8칸은 범위 예외, 날짜와 칸 수가 어긋나면 조합 예외가 난다. 이메일이 없는 저장소를 거부한다.

## Play로 확인 (시나리오 아님)

- Given 로그인한 새 계정, When `GameScene`에서 출석 버튼을 누른다, Then 출석 창이 열리고 7칸에 `1일차\n+100 골드`부터 `7일차\n+100 젬`까지 보상 표의 글이 보인다(프리팹에 박힌 임시 글이 아니다).
- Given 출석 창이 열린 새 계정, When 칸을 본다, Then 1일차 칸에 `ReadyBg`와 `Highlight`가 켜지고 나머지 6칸은 아무 표시가 없으며 `Check`와 `DoneCover`는 없다.
- Given 출석 창이 열린 새 계정, When 버튼과 메시지를 본다, Then `ClaimButton`이 활성이고 `MessageText`가 「오늘 출석 보상을 받으세요.」다.
- Given 출석 창이 열렸다, When 화면을 본다, Then `Confetti`, `Sparkle`, `FxGlow`, `FxRays`가 보이지 않는다.
- Given 출석 창이 열렸다, When `CloseButton`을 누른다, Then 창이 닫힌다. 닫은 뒤 출석 버튼을 다시 누르면 다시 열린다.
- Given 로그인 없이 `GameScene`을 바로 Play한다, When 시작한다, Then 경고 로그가 남고 `LoginScene`이 열린다.
- Given 로그인 후 `GameScene`이 시작된다, When 창을 열지 않고 그냥 둔다, Then 출석 창은 자동으로 열리지 않는다.
- Given 보상 표 에셋의 항목을 6개로 줄였다, When `GameScene`을 Play한다, Then 시작할 때 Console에 어떤 규칙을 어겼는지 적힌 예외가 난다. 에셋을 정상 값으로 되돌리면 예외 없이 창이 정상으로 열린다.

수령 버튼의 동작은 이미 반영된 이슈 2의 완료 조건으로 확인한다.

## 완료 조건 대조

| 완료 조건 | 테스트 |
| --- | --- |
| 첫 상태, 오늘·어제 3칸, 과거·미래 날짜 | `AttendanceTests.날짜와_받은_칸으로_표시를_정한다` |
| 날짜의 시각 무시, 받지 않은 상태와 7칸 | `AttendanceTests`의 날짜 및 경계 사례 |
| 1·3·7일차와 정상 표 | `교안의_일차별_보상을_읽는다` |
| 6·8개, 수량과 종류 오류, 누락 | `잘못된_개수_종류_수량을_이유와_함께_거부한다`, `보상_표가_연결되지_않으면_그_이유를_알린다` |
| 시그니처 예외와 보상 값의 경계 | 범위 0·8, 소수·NaN, 두 오류의 동시 보고, 이메일과 칸 수 예외 테스트 |

0·8일차 회귀 테스트에서 기존 코드가 배열 예외를 던지는 실패를 확인한 뒤, 인자 이름과 범위를 포함한 예외로 고쳤다. TMP의 `Day`와 `Amount`는 Linked로 연결돼 두 줄을 `Day`에 넣는다. 견본의 반투명 동전은 보상을 그릴 때 알파를 1로 맞춘다.
