# CLAUDE.md

이 파일은 이 저장소에서 작업하는 Claude Code(와 AGENTS.md를 거쳐 읽는 다른 코딩 에이전트)가 지킬 프로젝트 규칙이다.

## 게임

세로 화면의 2D 클리커로, 카피바라를 눌러 골드를 벌고 골드로 업그레이드를 사는 게임을 만든다. HUD의 Canvas Scaler 기준 해상도는 1080×2400이다.

Unity 버전은 `ProjectSettings/ProjectVersion.txt` 기준 6000.3.22f1이다. URP 패키지와 `Assets/Settings/UniversalRP.asset`, `Assets/Settings/Renderer2D.asset`이 있으며, 전자는 후자를 렌더러로 참조한다. `Assets/00_Scene`의 `LoginScene`은 빌드 0번, `GameScene`은 빌드 1번이다. 게임은 `LoginScene`에서 시작한다.

## 범위

- 만드는 것: 카피바라 클릭, 오리 자동 공격, 골드와 젬, 손맛 연출과 대미지 플로터, 타격 이펙트, 대미지 플로터와 타격 이펙트의 오브젝트 풀링, 업그레이드 5종, 이메일 로그인과 회원가입, 출석체크 7칸, 피버 모드, 룰렛, 공지사항, 게임 서버 저장
- 만들지 않는 것: 동료 3종과 동료 탭, 상점·결제·광고, 퀘스트, 랭킹·펀챗, 소셜 로그인, 보너스 카피바라, 통계 화면
- 요청에 없는 기능은 추가하지 않는다.

## 용어

프로젝트에 존재하는 프리팹 이름을 기준으로 한다.

| 기획의 말 | 프리팹 이름 |
| --- | --- |
| 카피바라 | Capybara |
| 오리 | Duck |
| 계정 | Account |
| 회원가입 | Register |
| 로그인 | LogIn |
| 로그아웃 | LogOut |

## 파일 자리

- 새 에셋은 Assets 아래의 기존 번호 폴더에 둔다. 스크립트는 Assets/01_Script, 기획 값은 Assets/07_Data에 둔다.
- 프리팹은 Assets/02_Prefab의 Ingame(Stage, Capybara, Duck, DamageFloater), UI(HUD, UI_UpgradeItem, UI_Login, UI_AttendancePopup), Effect(ClickEffect, HeartEffect)로 나눈다. Assets/04_Animation의 클립과 Animator Controller는 요청 없이 고치지 않는다.
- GameScene의 Hierarchy는 --- Manager ---, --- Click ---, --- Game ---, --- UI --- 네 묶음이다. 새 오브젝트도 맞는 묶음 아래에 둔다. 씬 전환 후에도 유지되는 `AccountManager`는 `LoginScene`의 루트에 둔다. Main Camera와 Global Light 2D는 묶음 밖에, BGM은 Manager 아래에, EventSystem은 UI 아래에 있다.
- Stage, Capybara, Duck 프리팹은 --- Game --- 아래에 있다. Capybara의 루트에 Box Collider 2D가 있고 자식 Visual에 Sprite Renderer와 Animator가 있다.
- Unity가 생성한 파일과 폴더(*.csproj, *.sln, Library, Temp, Logs, UserSettings)는 손으로 고치지 않는다. 씬·프리팹 수정과 에셋 이동은 Unity Editor에서 하고 .meta 파일은 에셋과 함께 관리한다.

## UI

- 제공 UI 프리팹과 자식 이름을 그대로 사용한다. 코드로 UI를 새로 만들지 않는다.
- uGUI와 TextMeshPro를 사용한다. 기본 TMP 글꼴 대신 `Assets/06_Font`의 `LilitaOne SDF.asset`과 `ONE-Mobile-POP SDF.asset`을 쓰고 세로 화면에서 배치를 확인한다.

## 입력

- 프로젝트의 입력 설정은 신형 Input System이다. 누름 처리는 `Pointer.current`를 사용하고 `Input.GetMouseButtonDown`은 쓰지 않는다.
- 액션 파일은 Assets/Settings/InputSystem_Actions.inputactions다. uGUI의 EventSystem에는 InputSystemUIInputModule을 쓴다.

## 코드 규칙

Microsoft .NET 코딩 컨벤션을 따른다.

| 대상 | 규칙 |
| --- | --- |
| 클래스·메서드·프로퍼티·이벤트 | PascalCase |
| private 필드 | _camelCase |
| 매개변수·지역 변수 | camelCase |
| const·static readonly | PascalCase |
| 인터페이스 | I + PascalCase |
| 들여쓰기 | 공백 4칸 |
| 중괄호 | 새 줄에서 연다 |

`.editorconfig`와 `Tools/Lint/Lint.csproj`의 검사 대상은 `Assets/01_Script` 아래 C# 파일이다.

Unity에서 더 지키는 것:

- 인스펙터로 내보낼 필드는 `[SerializeField] private`으로 선언하고 이름은 `_camelCase`로 쓴다. public 필드를 쓰지 않는다.
- Awake, Update 같은 Unity 메서드에도 private을 적는다.
- 코드에 한국어 주석을 단다. 클래스 위에 무엇을 하는 클래스인지 한 줄, 메서드 안에는 단계마다 한 줄을 적는다.
- 함수를 나눌 때 다른 곳에서 다시 쓰지 않는 코드는 잘게 쪼개지 않는다. 호출 깊이는 Unity 메서드에서 1~2단계까지만 나눈다. 예를 들어 `Update` → `HandleClick`까지만 나눈다.
- 싱글톤은 클래스마다 `_instance`, `Instance`, 중복 파괴 코드를 직접 짜지 않고 `SingletonBehaviour`를 상속해 만든다.
- 매니저 싱글톤은 `SingletonBehaviour<T>`를 상속한다. 초기화는 `Awake` 대신 `OnAwake`를 재정의해 넣는다.

## 커밋

- `.husky/pre-commit`에는 코드 규칙 검사가, `.husky/commit-msg`에는 `type: 설명` 형식(feat, fix, refactor, asset, docs, test, chore 등)의 메시지 검사가 정의되어 있다.
- 훅을 건너뛰지 않는다. 검사에 걸리면 코드나 메시지를 고친다.

## 작업 방식

- 요청받은 범위 밖의 파일을 고치지 않는다.
- 코드를 고친 뒤에는 Console에 컴파일 오류가 없는지 확인한다.
- `4.Domain`이나 명세를 고치면 EditMode 테스트를 실행한다. 테스트는 `Assets/01_Script/Tests/Editor`에 둔다.
- C# 파일을 만들거나 고친 뒤에는 `dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn`을 돌려 통과시킨다.

## TDD 이슈 사이클

`docs/features/{기능}/issues.md`의 이슈는 한 이슈씩 이 순서로 만든다. N은 이슈 번호다.

1. `/test-scenarios N`으로 시그니처와 테스트 시나리오를 정한다.
2. `/tdd-red N`으로 실패하는 테스트와 필요한 스텁을 쓴다.
3. `/tdd-green N`으로 테스트가 통과하는 만큼 구현한다.
4. Green에서 남긴 화면을 연결하고, 완료 조건의 「Play로 확인」 항목을 확인한다.
5. `ac-verifier` 에이전트로 완료 조건을 코드와 대조한다.
6. `/tdd-refactor N`으로 테스트를 지키며 구조를 다듬는다.
7. 해당 이슈의 변경만 커밋한다.

각 단계와 스킬에 명시된 승인 절차를 따른다. Play나 검증에서 빠진 동작을 발견했고 EditMode로 확인할 수 있다면, 실패하는 테스트부터 추가한다.

## 인게임 구조

인게임 코드(`Assets/01_Script/Ingame`)를 만들거나 고치기 전에 `.claude/rules/ingame.md`를 읽고 따른다.

## 아웃게임 구조

아웃게임 코드(`Assets/01_Script/Outgame`, `Assets/01_Script/UI`)를 만들거나 고치기 전에 `.claude/rules/outgame.md`를 읽고 따른다.
