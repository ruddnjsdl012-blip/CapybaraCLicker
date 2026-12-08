# 이슈 2. 오늘 출석 보상 받기

근거는 [이슈 목록](issues.md)과 [PRD](prd.md)다. 시그니처와 시나리오는 현재 프로젝트에 맞췄다.

## 시그니처

- `Attendance.TryClaim(DateTime today)`는 받은 칸과 날짜를 기록하고 그날 이미 받았다면 `false`를 돌려준다.
- `AttendanceManager.TryClaim(out Currency reward)`는 날짜를 한 번 읽고 일차 보상을 기억한 뒤 수령을 저장한다.
- `ClaimAttendanceUseCase.Execute()`는 출석 기록에 성공하면 `CurrencyManager.Add(Currency)`로 지급한다.
- `IAttendanceRepository.Save(IReadOnlyAttendance)`, `PlayerPrefsAttendanceRepository.Load()`는 이메일별 두 키를 쓴다.

## 테스트 시나리오

테스트 위치는 `Assets/01_Script/Tests/Editor/Attendance/`다.

- [x] [정상] 「이미 동작」 `Attendance.TryClaim` — 처음 출석하는 상태에서 오늘 수령하면 1칸과 오늘을 기록하고 오늘은 다시 받을 수 없다.
- [x] [정상] 「이미 동작」 `PlayerPrefsAttendanceRepository.Save` — 이메일로 구분되는 저장소에 1칸과 2026-03-05를 저장하면 해당 이메일의 `_Attendance_ClaimedCount`에 정수 1, `_Attendance_LastClaimDate`에 `2026-03-05`가 들어간다.
- [x] [정상] 「이미 동작」 `PlayerPrefsAttendanceRepository.Load` — 1칸과 2026-03-05를 저장한 이메일로 다시 불러오면 같은 두 값이 돌아온다.
- [x] [경계] 「이미 동작」 `PlayerPrefsAttendanceRepository.Save`와 `Load` — `ar-SA` 문화권에서도 날짜를 `2026-03-05`로 저장하고 같은 날짜로 불러온다.
- [x] [경계] 「이미 동작」 `PlayerPrefsAttendanceRepository.Load` — 이메일 A에 3칸과 2026-03-05를 저장하면 이메일 B는 0칸과 날짜 없음으로 읽히고 A는 저장한 두 값을 그대로 읽는다.
- [x] [경계] 「이미 동작」 `Attendance.GetClaimDay`와 `AttendanceRewardTableSO.GetReward` — 어제까지 3칸을 받았다면 수령 전에 4일차 보상을 읽는다. 테스트 표에서 4일차를 골드 40으로 구별한다.
- [x] [예외] 「이미 동작」 `Attendance.TryClaim` — 오늘 이미 받았다면 두 번째 수령은 거부되고 칸 수와 마지막 수령 날짜가 그대로다.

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
| 첫 수령 | `AttendanceTests.수령하면_다음_칸으로_가고_같은_날은_막는다(0, 1)` |
| 같은 날 두 번째 수령 거부 | `AttendanceTests.수령하면_다음_칸으로_가고_같은_날은_막는다` |
| 이메일별 날짜·키 형식, 같은 이메일 다시 읽기 | `PlayerPrefsAttendanceRepositoryTests.문화권과_무관하게_같은_계정의_값을_복원한다(1)`의 격리 이메일 |
| 문화권이 달라도 날짜를 동일하게 저장·복원 | `PlayerPrefsAttendanceRepositoryTests.문화권과_무관하게_같은_계정의_값을_복원한다(1)`의 `ar-SA` 설정 |
| 이메일 A 3칸과 B의 초기값 | `PlayerPrefsAttendanceRepositoryTests.문화권과_무관하게_같은_계정의_값을_복원한다(3)`이 A의 칸 수와 날짜, B의 0칸과 날짜 없음을 확인한다. |
| 수령 전 4일차 보상 읽기 | `AttendanceRewardTableTests.세_칸을_받은_상태에서는_다섯째가_아닌_넷째_보상을_읽는다` |

코어 지급은 자동 공격으로 늘어난 골드를 기준값에서 제외해 검증한다. 수령 기록을 먼저 저장하므로 같은 날 두 번째 요청에서 보상을 주지 않는다.

## 자율 루프 실행 결과

출석 구현은 기존 커밋 `4cdbe8d`와 `851872f`에서 이어받았다.

| 단계 | 결과 |
| --- | --- |
| 시나리오 | 7개를 완료 조건과 대조 |
| Red | 기존 동작을 고정하는 테스트 보완 및 통과 확인 |
| Green | 기존 구현에서 전체 EditMode 74개 통과 |
| 화면 연결 | 기존 씬과 프리팹 연결 확인 |
| Play | 7개 조건 확인, Console 오류 없음 |
| 완료 조건 검증 | 검증 에이전트가 EditMode 7개와 Play 7개를 대조 |
| 리팩터링 | 동작 검증 결과를 보존하고 전체 EditMode 74개 통과 |

### Play 관찰과 캡처

| 조건 | 관찰 | Game 화면 |
| --- | --- | --- |
| 1 | 새 계정 HUD 골드 0 → 100 | [issue-2-1.png](play/issue-2-1.png) |
| 2 | 1일차 Check·DoneCover, 준비 표시 꺼짐, 2일차 무표시, 버튼 비활성, 수령 완료 문구 | [issue-2-2.png](play/issue-2-2.png) |
| 3 | 창을 닫지 않고 누른 콜백 안에서 체크·버튼·메시지 갱신 확인 | [issue-2-3.png](play/issue-2-3.png) |
| 4 | 비활성 버튼에 클릭 이벤트를 보내도 골드 100 유지 | [issue-2-4.png](play/issue-2-4.png) |
| 5 | Play 재시작·동일 계정에서 1일차 체크·비활성 버튼·골드 100 유지 | [issue-2-5.png](play/issue-2-5.png) |
| 6 | 수령한 팝업의 지정 연출 오브젝트 전부 비활성 | [issue-2-6.png](play/issue-2-6.png) |
| 7 | B 계정에서 1일차 수령 가능, A로 재로그인하면 A의 체크 유지 | [issue-2-7.png](play/issue-2-7.png) |
