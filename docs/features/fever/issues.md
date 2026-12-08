# 피버 모드 이슈

규칙과 화면은 [확정 스펙](spec-fixed.md), 구조와 기술 결정은 [PRD](prd.md)를 따른다. 두 문서가 어긋나면 PRD가 우선한다.

이슈마다 `GameScene`에서 확인할 수 있는 동작 하나를 만든다. 기존 씬·프리팹의 연결은 Unity Editor에서 저장한다. 전체 EditMode 통과, Unity Console 컴파일 오류 없음, `dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn` 통과, 조건별 Play 관찰을 공통 완료 조건으로 둔다. 화면은 1080×2400에서 확인한다.

| # | 제목 | 끝내면 화면에서 보이는 동작 | 선행 이슈 |
| --- | --- | --- | --- |
| 1 | 카피바라를 누르면 피버 게이지가 찬다 | 손으로 한 번 누르면 `3%`, 두 번 누르면 `6%`다. 오리가 공격해도 게이지는 그대로다. | 없음 |
| 2 | 30번 채우면 피버가 시작되어 대미지가 두 배가 된다 | 30번째 타격에 주황색 게이지, `MAX!`, 배너가 뜨고 다음 타격의 대미지와 골드가 두 배다. | 1 |
| 3 | 피버가 10초 동안 줄어들다 끝나면 비고 다시 모은다 | 게이지가 줄다가 `0%`로 비고 배너가 사라지며 다음 손 클릭부터 다시 충전된다. | 2 |

## 이슈 1. 카피바라를 누르면 피버 게이지가 찬다

### 설명

`FeverSpec.asset`을 기획 값의 출처로 사용한다. `Fever`는 충전 수, 게이지 비율과 표시 정수를 계산한다. `FeverManager`를 `--- Manager ---` 아래에 두어 초기화와 변경 알림을 맡긴다. `Capybara.Hit`의 유효한 손 타격을 충전에 연결한다. HUD의 `UI_FeverGauge`가 `Gauge/Fill`과 `Gauge/Percent`를 갱신한다. 이 이슈에서 충전의 상한은 30회와 `100%`이며 피버 발동은 이슈 2에서 다룬다.

### 완료 조건 (EditMode 테스트)

- Given 30회 충전 기획 값으로 처음 진입한 상태, When 피버 상태를 읽는다, Then 충전 수는 0, 비율은 0, 문구는 `0%`다.
- Given 초기 상태, When 손 타격으로 한 번 충전한다, Then 충전 수는 1, 비율은 1/30, 문구는 `3%`다.
- Given 한 번 충전한 상태, When 한 번 더 충전한다, Then 충전 수는 2, 비율은 2/30, 문구는 `6%`다.
- Given 스물아홉 번 충전한 상태, When 충전을 두 번 시도한다, Then 충전 수는 최대 30, 비율은 1이다.
- Given 필요한 클릭 수가 0 또는 음수, When 피버 상태를 만든다, Then 잘못된 클릭 수를 알리는 `ArgumentOutOfRangeException`이 발생한다.
- Given 지속 시간이 0 이하, NaN, 또는 무한대이거나 배수가 1 이하, NaN, 또는 무한대, When 피버 상태를 만든다, Then 잘못된 값을 알리는 `ArgumentOutOfRangeException`이 발생한다.

### 완료 조건 (Play로 확인)

- Given 로그인해 `GameScene`에 들어왔다, When 다른 입력 없이 HUD를 본다, Then `Gauge/Percent`는 `0%`, `Gauge/Fill` 비율은 0이고 `Banner`는 꺼져 있다.
- Given 충전량이 0인 상태, When 카피바라를 손으로 한 번씩 두 번 맞힌다, Then `Gauge/Percent`에 `3%`와 `6%`가 차례대로 표시되고 `Gauge/Fill`이 각 단계에서 자란다.
- Given 충전 중이고 손 타격을 멈췄다, When 오리가 한 번 공격한다, Then 골드는 공격만큼 오르고 `Gauge/Percent`와 `Gauge/Fill`은 그대로다.
- Given 1080×2400 HUD에서 게이지를 충전했다, When 출석 창을 연다, Then 게이지는 재화 바 아래에 있고 출석 창을 가리지 않는다.

## 이슈 2. 30번 채우면 피버가 시작되어 대미지가 두 배가 된다

### 설명

이슈 1의 충전 상한에 도달하는 손 타격으로 `Fever`가 활성화된다. `Capybara.Hit`은 충전 직전의 배수를 읽어 골드와 타격 피드백에 같은 값을 보낸다. `UI_FeverGauge`는 활성 상태에서 `Gauge/Fill` 스프라이트를 `FeverGaugeFill_Fever`로 바꾸고 `Gauge/Percent`에 `MAX!`를 표시하며 `Banner`를 켠다. 피버 중 추가 충전을 거부한다. 시간 경과와 종료는 이슈 3이 맡는다.

### 완료 조건 (EditMode 테스트)

- Given 기획 배수가 2인 초기 상태, When 현재 공격 배수를 읽는다, Then 1이다.
- Given 29번 충전했다, When 상태를 읽는다, Then 피버가 꺼져 있고 공격 배수는 1이다.
- Given 29번 충전했다, When 한 번 더 충전한다, Then 피버가 켜지고 남은 시간은 10초다.
- Given 피버가 켜졌다, When 파생 표시를 읽는다, Then 배수는 2, 비율은 1, 문구는 `MAX!`다.
- Given 피버가 켜졌다, When 추가 충전한다, Then 충전은 거부되고 충전 수와 남은 시간은 그대로다.

### 완료 조건 (Play로 확인)

- Given 기본 클릭 대미지가 1이고 충전량 29인 상태, When 30번째 손 타격을 한다, Then 골드와 대미지 숫자는 +1이며, 주황색 `FeverGaugeFill_Fever`와 `MAX!`, `FEVER MODE` 배너가 나온다.
- Given 피버가 켜져 있고 손 클릭의 기본 대미지가 1이다, When 카피바라를 손으로 한 번 더 맞힌다, Then 골드와 대미지 숫자가 +2이고 충전 수는 그대로다.
- Given 피버가 켜져 있고 오리의 기본 대미지가 1이다, When 오리가 한 번 공격한다, Then 골드와 대미지 숫자가 +2이며 충전 수는 그대로다.

## 이슈 3. 피버가 10초 동안 줄어들다 끝나면 비고 다시 모은다

### 설명

`FeverManager.Update`에서 실제 게임 프레임의 `Time.deltaTime`을 `Fever`에 넘긴다. 활성 상태의 `Gauge/Fill`은 남은 시간에 비례해 줄면서 문구와 배너를 유지한다. 시간이 다 흐르면 피버와 비율, 충전 수를 한 번에 초기화한다. `UI_FeverGauge`가 변경 알림을 받아 충전 화면으로 돌아간다.

### 완료 조건 (EditMode 테스트)

- Given 피버가 꺼진 채 충전 수가 5다, When 3초를 흘려보낸다, Then 충전 수와 게이지 비율이 그대로다.
- Given 피버 시작 직후 남은 시간이 10초다, When 3초를 흘려보낸다, Then 남은 시간은 7초, 비율은 0.7, 배수는 2, 문구는 `MAX!`다.
- Given 남은 시간이 7초다, When 피버 중 손 타격으로 충전을 시도한다, Then 남은 시간과 게이지 비율은 그대로다.
- Given 남은 시간이 1초다, When 정확히 1초를 흘려보낸다, Then 충전 수와 남은 시간이 0이며 피버가 꺼지고 배수는 1, 문구는 `0%`다.
- Given 남은 시간이 1초다, When 2초를 한 번에 흘려보낸다, Then 남은 시간과 비율이 0에서 멈춘다.
- Given 피버가 켜져 있다, When 0 이하, NaN 또는 무한대의 시간값을 받는다, Then 현재 피버 상태와 표시가 유지된다.
- Given 피버가 방금 끝났다, When 한 번 충전한다, Then 충전 수는 1, 문구는 `3%`다.

### 완료 조건 (Play로 확인)

- Given 피버를 방금 발동했다, When 게임 시간으로 약 3초 지난 상태에서 손으로 한 번 더 맞힌다, Then `Gauge/Fill`은 줄어든 상태이고 `MAX!`와 `Banner`가 유지되며 남은 시간은 늘지 않는다.
- Given 피버가 진행 중이다, When 발동 뒤 게임 시간으로 10초가 지난다, Then `Gauge/Fill`은 원래 그림으로 돌아와 비고 `Gauge/Percent`는 `0%`, `Banner`는 꺼지며 다음 공격의 배수는 1이다.
- Given 피버가 끝난 상태다, When 손으로 한 번 맞힌다, Then 골드·대미지는 평소 값이며 `Gauge/Percent`는 `3%`다.

**기기에서 별도 확인** · 피버 중 앱을 백그라운드로 보냈다가 돌아온 뒤 게임 프레임이 진행되는 상태에서 시간·게이지가 다시 갱신되는지 관찰한다.
