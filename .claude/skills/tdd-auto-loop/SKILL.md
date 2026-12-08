---
name: tdd-auto-loop
description: Unity 기능의 이슈 하나 또는 범위를 테스트 시나리오부터 화면 연결, Play 확인, 완료 조건 검증, 리팩터링, 이슈별 커밋까지 승인 질문 없이 순서대로 실행한다.
---

# 자율 TDD 루프

입력은 `$ARGUMENTS`의 이슈 번호(예: `2`) 또는 오름차순 범위(예: `2-5`)다. 앞에 기능 이름을 줄 수 있다(`fever 1-3`). 생략할 때는 `docs/features/*/issues.md`가 한 곳일 때만 그 기능을 쓴다. 이름은 기존 기능 폴더의 한 경로 요소여야 한다. 이슈 번호는 양의 정수다. 해당 범위의 이슈를 작은 번호부터 한 이슈씩 처리하며 STOP이면 그 뒤 이슈는 시작하지 않는다.

## 사전 점검

1. `CLAUDE.md`, 기능의 `issues.md`와 `prd.md`를 읽는다. 요청한 이슈와 완료 조건이 모두 있음을 확인한다.
2. `git status --porcelain --untracked-files=all`이 비어 있어야 한다. 커밋되지 않은 변경이나 스테이징한 파일이 있으면 STOP이다.
3. `unity status --project-path . --json`에서 이 프로젝트 Editor가 `ready`인지 확인한다. Play 중이거나 씬에 저장하지 않은 사용자 수정이 있으면 STOP이다.
4. 기존 `issue-{N}.md`가 있으면 내용과 현재 단계의 근거를 대조한다. 검증 가능한 승인 산출물은 재사용한다. 이전 완료를 입증할 수 없는 실행 단계는 다시 수행한다. 이미 커밋된 기능은 현재 코드와 실제 Play로 재검증하고, 이 실행에서 얻은 자료와 필요한 보완만 커밋한다.

## 실행과 상태

- 조정 세션은 문서, Git 경로·상태, 테스트 파일 지문, 결과 JSON을 읽는다. `Assets/` 아래 C# 본문을 읽거나 수정하는 작업은 서브에이전트에 맡긴다.
- 각 단계를 Task(Agent) 도구의 새 서브에이전트로 한 번에 하나씩 실행한다. 단계별 문서 경로와 직전 단계에서 확인된 결과를 전달한다. 호출마다 아래 자율 모드 문구를 끝에 그대로 붙인다. 이 호출을 사용할 수 없으면 STOP이다.
- 서브에이전트의 응답은 아래 단계별 JSON 객체 하나다. 키, 자료형, 현재 기능과 번호, 상태를 검증한다. 응답이 JSON 한 객체가 아니거나 계약이 다르면 그 단계만 한 번 다시 요청한다. 파일·Editor·Git을 바꾼 단계는 상태부터 대조하고 끝난 작업을 중복 실행하지 않는다. 다시 틀리면 STOP이다.
- 결과마다 `[Red] OK`, `[Green] STOP(3번 실패)`처럼 한 줄을 남긴다. `SKIP`은 완료 조건에 EditMode 항목이 없는 이슈의 Red와 Green에만 쓴다.
- Green의 구현 시도는 처음을 포함해 최대 3회다. 회귀가 있는 시도는 해당 시도의 구현 변경만 되돌려 직전 기준을 확인하고, 실패 원인을 반영해 다음 시도를 한다. 실제 검증 실패를 근거 없이 통과로 바꾸거나 다른 단계의 검증 실패를 재시도하지 않는다.
- 유효한 STOP이나 후속 단계 자체의 실패는 `issue-{N}.md` 끝 `## 자율 루프 STOP`에 단계와 근거를 적고 종료한다. 파일이 없고 이슈를 식별할 수 있으면 해당 문서를 만든다. 식별할 수 없는 입력은 경로를 추측하지 않고 진행 결과에 이유를 적는다. 사용자 변경을 덮어써야만 기록할 수 있으면 현재 응답에 이유를 남긴다. Play를 켠 경우 STOP에서도 Play를 끄고 시험 데이터를 정리한다.

### 자율 모드 문구

> 하위 Skill의 사람 승인은 확정 스펙, PRD, 이슈와 검증 근거로 스스로 판단한다. 묻지 마라. 모호하면 STOP, 추측 금지. 기능과 이슈 범위를 지킨다. 출력은 지정된 JSON 객체 한 블록만, 그 밖의 글은 쓰지 않는다.

## 단계별 작업과 응답

아래 예시와 같은 키와 자료형을 쓴다. `status`는 `OK`, `STOP`, 해당 단계가 허용하는 `SKIP` 중 하나다. STOP이면 `reason`에 검증 근거를 적고, 산출되지 않은 목록에는 빈 배열, 횟수에는 0을 쓴다. `feature`와 `issue`에는 현재 값을 넣는다.

### 1. 시나리오

`test-scenarios`에 기능과 번호를 전달한다. 승인된 용어·수치·실패 동작을 문서와 대조하고 시그니처, 테스트 시나리오, Play 조건, 완료 조건 대조표를 `issue-{N}.md`에 적는다. EditMode 조건을 모두 덮고, 이미 동작하는 시나리오는 코드와 기준선 근거를 확인해 미리 「이미 동작」으로 표시한다. EditMode 조건이 있는데 시나리오가 5개보다 적거나, 명세가 모호하거나, 완료 조건을 덮지 못하면 STOP이다. Play 전용 이슈에는 시나리오 0개와 이유를 남긴다.

```json
{"stage":"scenarios","feature":"attendance","issue":2,"status":"OK","reason":"","scenario_count":7,"editmode_conditions":7,"already_working":["시나리오 식별자"],"play_conditions":7}
```

### 2. Red

EditMode 조건이 없으면 SKIP한다. 그 외에는 `tdd-red`로 기존 테스트 기준선을 확인하고 시나리오를 테스트로 만든다. 기존 구현은 보존하고, 새 타입의 스텁이 필요할 때만 추가한다. 새 테스트의 실패는 `not_implemented`(미구현), `behavior_missing`(기존 코드에 필요한 동작 누락), `other`(컴파일 오류, 준비 예외, 잘못된 Assert, 분류 불가)로 센다. 기존 테스트 실패, `other`가 하나 이상, 미표시 조기 통과는 STOP이다. 조기 통과는 시나리오에서 「이미 동작」으로 표시한 것만 허용한다.

조정 세션은 Red 직후 `Assets/01_Script/Tests/Editor`의 추적·미추적 테스트 파일 경로와 `git hash-object -- <파일>` 지문을 수집한다. Green 요청 전후마다 경로와 지문을 비교한다. 추가·삭제·이름 변경·본문 변경이 있으면 서브에이전트의 보고와 관계없이 STOP이다.

```json
{"stage":"red","feature":"attendance","issue":2,"status":"OK","reason":"","not_implemented":3,"behavior_missing":1,"other":0,"already_working_passed":3,"unexpected_passed":0,"baseline_failed":0}
```

### 3. Green

EditMode 조건이 없으면 SKIP한다. 그 외에는 `tdd-green`으로 실패하는 테스트를 통과시키는 최소 구현을 쓰고 전체 EditMode 및 컴파일·서식 검사를 한다. 통과한 시나리오 체크를 표시한다. 테스트 변경을 시도했거나 테스트 변경 없이는 통과할 수 없으면 즉시 STOP이다. 마지막 시도까지 실패하면 이유를 기록한다. Red에서 모두 이미 통과한 경우 전체 통과를 다시 확인한다.

```json
{"stage":"green","feature":"attendance","issue":2,"status":"OK","reason":"","attempt":1,"editmode_passed":140,"editmode_failed":0,"tests_changed":false,"compile_ok":true,"format_ok":true}
```

### 4. 화면 연결

관련 규칙을 읽고 Green에서 남은 화면 스크립트와 Manager·UseCase를 연결한다. Unity Editor에서 기존 프리팹과 버튼, 컴포넌트를 사용한다. 현재 명령의 `--help`를 확인하고 `unity command component set_field`로 직렬화된 참조를 채운 뒤 `component get_fields`로 읽어 값과 대상이 맞는지 확인한다. 씬은 `scene save`로 저장한다. 프리팹은 `prefab save_contents`가 지원하는 편집을 사용한다. 설치된 CLI에서 해당 편집을 지원하지 않으면 Unity Editor API의 `PrefabUtility.LoadPrefabContents`, `SaveAsPrefabAsset`, `UnloadPrefabContents`를 `script eval`로 호출한다. 컴포넌트, 영속 버튼 이벤트, 씬·프리팹의 참조를 다시 읽는다. 연결 누락, 컴파일 오류, 서식 검사 실패는 STOP이다.

```json
{"stage":"wiring","feature":"attendance","issue":2,"status":"OK","reason":"","changed_assets":["Assets/00_Scene/GameScene.unity"],"verified_fields":["HUD/AttendanceButton"],"missing_fields":[],"compile_ok":true,"format_ok":true}
```

### 5. Play 확인

- `issue-{N}.md`의 Play 완료 조건마다 순서, 준비 값, 기대 관찰을 적는다. 격리한 시험 계정의 PlayerPrefs를 사용한다. 날짜·저장 조건은 기기 시계 대신 Play 시작 전에 `script eval`로 시험 계정의 저장 날짜나 값을 준비한다. 앱 복귀 자체가 조건이면 현재 세션에서 포커스 경로와 이벤트 횟수를 별도로 검증한다. 저장 초기 상태의 재현만으로 실시간 전이의 통과를 기록하지 않는다.
- `unity command editor.playmode start` 뒤 LoginScene이면 시험 계정으로 로그인한다. `script eval`로 버튼의 활성 상태를 확인하고 클릭 이벤트를 호출하며, 활성 오브젝트, UI 글, 재화 및 저장 값을 읽는다. 사용자 입력 차단이 조건이면 클릭 이벤트 직접 호출 외에 해당 조건을 실제 입력 경로로 다시 확인한다.
- 각 조건에 새로 생긴 Console 로그를 `console get`으로 읽고 `capture game_view`로 `docs/features/{기능}/play/issue-{N}-{조건 번호}.png`를 남긴다. 세로 화면이 조건이면 1080×2400으로 확인한다. 기대한 경고는 내용과 횟수도 대조한다. 오류, 예상 밖 경고, 기대값 불일치, 빠진 증거가 있으면 STOP이다. 성공과 실패 모두 `editor.playmode stop`으로 종료한 다음 시험 계정에서 건드린 키만 원래대로 복원한다.

```json
{"stage":"play","feature":"attendance","issue":2,"status":"OK","reason":"","conditions":[{"number":1,"result":"OK","observed":"골드 0에서 100","capture":"docs/features/attendance/play/issue-2-1.png","warnings":[]}],"console_errors":[],"play_stopped":true}
```

### 6. 완료 조건 검증

Green과 다른 인스턴스의 `ac-verifier` 에이전트에 기능, 번호와 두 이슈 문서 경로를 준다. 조건의 의미를 코드·테스트와 대조하고 단계별 실행 증거의 관찰과 캡처를 확인한다. 구현자의 결론을 전달하지 않는다. 빠진 조건과 근거가 없는 판정은 STOP이다.

```json
{"stage":"verify","feature":"attendance","issue":2,"status":"OK","reason":"","verified":["EditMode 1 — AttendanceTests.cs:20","Play 1 — UI_AttendancePopup.cs:42"],"missing":[]}
```

### 7. Refactor

`tdd-refactor`로 이슈 범위에서 동작을 유지하는 항목만 다듬고, 변경이 없어도 최종 EditMode·컴파일·서식 검사를 한다. 항목을 고친 뒤 테스트가 깨지거나 결과가 줄면 그 항목을 되돌리고 STOP이다. 동작에 영향을 줄 수 있는 Play 조건은 다시 확인한다.

```json
{"stage":"refactor","feature":"attendance","issue":2,"status":"OK","reason":"","changed_items":[],"editmode_passed":140,"editmode_failed":0,"rolled_back":[],"compile_ok":true,"format_ok":true}
```

### 8. 이슈별 커밋

현재 단계별 결과 표와 Play 조건별 관찰·캡처 경로를 `issue-{N}.md`에 남긴다. 커밋 서브에이전트에 해당 이슈의 경로를 전달한다. 이슈의 테스트, 코드, 기획 값, 씬·프리팹, 대응 .meta, 이슈 문서와 Play 캡처만 명시적으로 스테이징한다. Unity가 갱신한 `LilitaOne SDF.asset`과 `ONE-Mobile-POP SDF.asset`은 제외한다. 스테이지를 대조하고 출석은 `feat: 출석 이슈 N ...`, 다른 기능은 PRD의 기능 이름으로 커밋한다. Git 훅 실패, 예상 밖 스테이징, 커밋 결과 불일치는 STOP이다. 이미 검증과 기록이 모두 있어 새 변경이 없으면 해당 근거 커밋을 확인하고 재사용한다. 다음 이슈의 작업은 현재 이슈의 커밋 해시를 확인한 뒤 시작한다. 푸시는 하지 않는다.

```json
{"stage":"commit","feature":"attendance","issue":2,"status":"OK","reason":"","commit":"7a144ce","files":["docs/features/attendance/issue-2.md","docs/features/attendance/play/issue-2-1.png"]}
```

마지막에는 이슈별 단계 결과와 커밋, Play 조건별 관찰·캡처 경로, 사람이 한 번 직접 볼 항목을 보고한다.
