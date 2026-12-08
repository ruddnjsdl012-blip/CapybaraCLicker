# 이슈 4. HUD `RedDot`과 앱 복귀 갱신

근거는 [이슈 목록](issues.md)과 [PRD](prd.md)다. 시그니처와 시나리오는 현재 프로젝트에 맞췄다.

## 시그니처

- `AttendanceManager.RefreshToday()`는 수령 가능 상태가 바뀔 때만 `OnAttendanceChanged`를 발행한다. `OnApplicationFocus(bool)`가 복귀 때 이 메서드를 부른다.
- `UI_AttendanceButton`은 `RedDot`을, `UI_AttendancePopup`은 열린 창을 그린다. 두 화면은 시작 때 구독하고 파괴될 때 해제한다.

## 테스트 시나리오

테스트 위치는 `Assets/01_Script/Tests/Editor/Attendance/`다.

새 EditMode 시나리오는 없다. 날짜별 수령 가능 판정은 이슈 1·3에 있는 테스트를 재사용한다. 포커스와 UI 갱신은 Play로 확인한다.

## Play로 확인 (시나리오 아님)

기기 날짜는 시스템 시계를 바꿔서 확인한다. 날짜를 옮기는 도구는 넣지 않는다.

- Given 오늘 아직 수령하지 않은 계정, When `GameScene`이 시작된다, Then HUD 출석 버튼에 `RedDot`이 켜져 있다.
- Given `RedDot`이 켜져 있다, When 출석 창에서 수령한다, Then `RedDot`이 꺼진다.
- Given 오늘 수령을 마쳐 `RedDot`이 꺼져 있다, When 기기 날짜를 다음 날로 바꾸고 앱 창에서 다른 창으로 갔다가 돌아온다, Then `RedDot`이 한 번 켜진다(깜박이거나 두 번 갱신되지 않는다).
- Given 출석 창이 열려 있고 오늘 수령을 마친 상태, When 기기 날짜를 다음 날로 바꾸고 앱 포커스를 잃었다가 돌아온다, Then 열려 있는 창이 `RedDot`과 같은 시점에 갱신되어 새 오늘 받을 칸이 켜지고 `ClaimButton`이 활성이며 메시지가 기본 문구가 된다.
- Given 같은 날, When 앱 포커스를 잃었다가 돌아온다, Then `RedDot`과 창에 아무 변화가 없다(불필요한 갱신이 없다).
- Given Play를 시작한다, When 시작 때나 에디터에서 Game 뷰의 포커스가 바뀐다, Then 불필요한 갱신이나 오류가 나지 않는다.
- Given 출석 창을 연 채 앱이 계속 앞에 있고 그 사이 날짜가 바뀌었다, When 화면을 본다, Then 화면이 갱신되지 않아도 된다(허용된 한계). 이때 `ClaimButton`을 누르면 오늘 날짜로 다시 판정해 받을 수 있으면 수령되고 이미 받았으면 막힌다.
- Given 날짜가 바뀐 뒤 창을 닫았다 다시 연다, When 창이 열린다, Then 현재 값으로 맞는다.
- Given 세로 화면(1080×2400), When HUD를 본다, Then `RedDot`이 출석 버튼 위에서 잘리거나 겹치지 않는다.

## 완료 조건 대조

| 완료 조건 | 근거 |
| --- | --- |
| 현재 날짜 판정 | 이슈 1·3의 날짜 및 자정 테스트 |
| 포커스 복귀·갱신 이벤트·RedDot | `AttendanceManager.OnApplicationFocus`, `RefreshToday`, `UI_AttendanceButton.Refresh`; 실제 갱신은 Play로 확인 |

게임을 활성 상태로 계속 두는 동안 매 프레임 날짜를 검사하지 않는다. 이 저장소에서는 기존 구현대로 창을 다시 열 때도 날짜를 다시 확인하므로 필요한 경우 빨간 점까지 갱신된다.
