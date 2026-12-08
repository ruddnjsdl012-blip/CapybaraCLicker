# 이슈 2. 오늘 출석 보상 받기

근거는 [이슈 목록](issues.md)과 [PRD](prd.md)다. 시그니처와 시나리오는 현재 프로젝트에 맞췄다.

## 시그니처

- `Attendance.TryClaim(DateTime today)`는 받은 칸과 날짜를 기록하고 그날 이미 받았다면 `false`를 돌려준다.
- `AttendanceManager.TryClaim(out Currency reward)`는 날짜를 한 번 읽고 일차 보상을 기억한 뒤 수령을 저장한다.
- `ClaimAttendanceUseCase.Execute()`는 출석 기록에 성공하면 `CurrencyManager.Add(Currency)`로 지급한다.
- `IAttendanceRepository.Save(IReadOnlyAttendance)`, `PlayerPrefsAttendanceRepository.Load()`는 이메일별 두 키를 쓴다.

## 테스트 시나리오

테스트 위치는 `Assets/01_Script/Tests/Editor/Attendance/`다.

- [x] [정상] 첫 수령은 1칸과 오늘을 저장한다. 문화권이 바뀌어도 날짜 문자열은 `yyyy-MM-dd`다.
- [x] [경계] 3칸을 받았다면 4일차 보상을 읽는다. 실제 표의 4·5일차 금액이 같아서 테스트 표에서 4일차를 골드 40으로 구별한다.
- [x] [예외] 같은 날 두 번째 수령은 막히고 칸 수와 마지막 수령 날짜가 모두 그대로다.
- [x] [경계] A 계정의 기록을 B 계정에서 읽으면 처음 상태다.

## Play로 확인 (시나리오 아님)

- Given 골드 0인 로그인한 새 계정과 열린 출석 창, When `ClaimButton`을 누른다, Then HUD 골드가 100이 된다.
- Given 위 수령 직후, When 창을 본다, Then 1일차 칸에 `Check`와 `DoneCover`가 켜지고 `ReadyBg`와 `Highlight`는 꺼진다. 2일차 칸은 아무 표시가 없다. `ClaimButton`은 비활성이고 `MessageText`는 「오늘 보상을 받았어요. 내일 또 오세요!」다.
- Given 위 수령 직후, When 창을 닫지 않고 본다, Then 체크, 버튼, 메시지가 수령 즉시 함께 바뀌어 있다.
- Given 오늘 수령을 마쳤다, When 비활성인 `ClaimButton`을 누르려 한다, Then 눌리지 않고 골드는 늘지 않는다.
- Given 오늘 수령을 마쳤다, When Play를 멈췄다가 같은 계정으로 다시 시작해 창을 연다, Then 1일차 체크와 비활성 버튼이 유지되고 골드도 100 그대로다.
- Given 수령 순간, When 화면을 본다, Then 수령 연출(`Confetti` 등)은 나타나지 않는다.
- Given 계정 A로 수령을 마쳤다, When Play를 다시 시작해 다른 계정 B로 로그인해 출석 창을 연다, Then B는 처음 출석(1일차가 오늘 받을 칸, 버튼 활성)이다. 다시 A로 로그인하면 A의 1일차 체크가 유지돼 있다.

## 완료 조건 대조

| 완료 조건 | 테스트 |
| --- | --- |
| 첫 수령과 같은 날 차단 | `AttendanceTests.수령하면_다음_칸으로_가고_같은_날은_막는다` |
| 날짜·키 형식, 다시 읽기, 계정 분리 | `PlayerPrefsAttendanceRepositoryTests.문화권과_무관하게_같은_계정의_값을_복원한다` |
| 수령 전 4일차 보상 읽기 | `AttendanceRewardTableTests.세_칸을_받은_상태에서는_다섯째가_아닌_넷째_보상을_읽는다` |

코어 지급은 자동 공격으로 늘어난 골드를 기준값에서 제외해 검증한다. 수령 기록을 먼저 저장하므로 같은 날 두 번째 요청에서 보상을 주지 않는다.
