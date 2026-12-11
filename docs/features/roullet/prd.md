# 룰렛 PRD

동작의 근거는 [확정 스펙](spec-fixed.md)이고, 구조는 [ADR](adr.md)이다. 두 문서와 이 문서가 어긋나면 이 문서가 우선한다.

## 1. 개요

로그인 후 `GameScene`의 HUD 오른쪽 위 룰렛 버튼으로 룰렛 창을 연다. 하루 3번 돌려 6칸 중 가중치로 뽑힌 칸의 젬을 받는다. 수량이 0인 칸은 꽝, 음수인 칸은 벌칙이다. 결과는 누른 순간 저장되고 화면은 휠이 약 3초 돌다 멈춘 뒤 함께 바뀐다. 자정이 지나면 다시 3/3이다.

성공 기준은 전체 EditMode 통과, Unity Console 컴파일 오류 없음, `dotnet format` 통과, 이슈별 Play 조건 충족이다. 1080×2400에서 창과 HUD 버튼을 확인한다.

## 2. 사용자 스토리

- 플레이어로서 하루 3번 무료로 룰렛을 돌려 젬을 받고 싶다.
- 플레이어로서 휠이 멈춘 칸과 실제로 받은 젬이 항상 같기를 바란다.
- 플레이어로서 남은 횟수와 돌릴 수 있는지를 HUD `RedDot`과 창에서 바로 알고 싶다.
- 기획자로서 칸의 수량과 확률을 `RouletteTable.asset`에서 코드 수정 없이 바꾸고 싶다.

## 3. 기술 결정

### ADR-1 · 결과 확정 시점과 구조

상태: 확정. 근거와 대안은 [adr.md](adr.md)다. 누를 때 확정·저장하고 화면은 회전이 끝난 뒤 보여 준다(대안 A). 계층 구성도 adr.md 4장을 따른다.

### ADR-2 · 날짜 공급의 위치

상태: 확정

- Context: 룰렛도 출석처럼 기기 날짜로 하루를 판정한다. `IDateProvider`·`DeviceDateProvider`는 지금 `Outgame/Attendance/4.Domain`에 있다.
- Decision: 두 파일을 `Assets/01_Script/Core/Time`으로 옮기고 `CapybaraClicker.Domain` asmref를 둔다. 룰렛 이슈 1 전에 `refactor` 커밋으로 한다. 이름과 동작은 그대로다.
- Alternatives: 출석 폴더에 둔 채 룰렛이 참조한다. 고르지 않은 이유: 두 기능이 쓰는 공용 코드가 한 기능 폴더에 있게 된다.

### ADR-3 · 기획 값과 데이터 오류

상태: 확정

- Decision: `RouletteTableSO`가 칸 목록을 들고, 데이터 오류는 예외가 아니라 보정과 경고로 처리한다(스펙 「데이터 오류」). 테이블이 연결되지 않은 것만 씬 설정 오류로 보고 `RouletteManager.OnAwake`에서 예외를 던진다. 하루 3회는 `RouletteSpins`의 상수다.

### ADR-4 · 뽑기의 난수

상태: 확정

- Decision: `IRandomSource`를 Domain에 두고 `UnityRandomSource`를 Repository에 둔다. 매니저가 만들어 인터페이스로 든다. 테스트는 `Pick(roll)`에 `roll` 값을 직접 넘긴다.

### ADR-5 · 회전 연출

상태: 확정

- Decision: 휠 회전은 프로젝트에 있는 DOTween으로 `Wheel`의 Z 회전을 약 3초, 감속 곡선으로 돌린다. `SetUpdate(true)`로 `timeScale`의 영향을 받지 않는다. 끝 각도는 `SlotIndex` 칸의 중심이 `Pin` 아래에 오는 각도에 한 바퀴 이상을 더한 값이다.

## 4. 이번 범위 밖

- 효과음과 추가 연출, 확률 표시, 다음 충전까지 남은 시간 표시
- 유료·광고로 횟수 추가
- 서버 시각 검증과 서버 저장

## 5. 용어

| 기획의 말 | 코드 |
| --- | --- |
| 룰렛 버튼 | `UI_RouletteButton` |
| 룰렛 창 | `UI_RoulettePopup` |
| 칸 | `RouletteSlot` |
| 남은 횟수 | `RouletteSpins.GetRemaining` |
| 돌리기 | `SpinRouletteUseCase` |
