# CLAUDE.md

이 파일은 이 저장소에서 작업하는 Claude Code(와 AGENTS.md를 거쳐 읽는 다른 코딩 에이전트)가 지킬 프로젝트 규칙이다.

## 게임

세로 화면의 2D 클리커로, 카피바라를 눌러 골드를 벌고 골드로 업그레이드를 사는 게임을 만든다. HUD의 Canvas Scaler 기준 해상도는 1080×2400이다.

Unity 버전은 `ProjectSettings/ProjectVersion.txt` 기준 6000.3.22f1이다. URP 패키지와 `Assets/Settings/UniversalRP.asset`, `Assets/Settings/Renderer2D.asset`이 있으며, 전자는 후자를 렌더러로 참조한다. `Assets/00_Scene`의 `LoginScene`은 빌드 0번, `GameScene`은 빌드 1번이다. 게임은 `LoginScene`에서 시작한다.

## 범위

- 만드는 것: 카피바라 클릭, 오리 자동 공격, 골드와 젬, 손맛 연출과 대미지 플로터, 타격 이펙트, 대미지 플로터와 타격 이펙트의 오브젝트 풀링, 업그레이드 5종, 이메일 로그인과 회원가입, 출석체크 7칸, 게임 서버 저장
- 만들지 않는 것: 피버, 동료 3종과 동료 탭, 상점·결제·광고, 룰렛·퀘스트, 랭킹·공지·펀챗, 소셜 로그인, 보너스 카피바라, 통계 화면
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

## 인게임 구조

- 대미지는 모두 `Capybara.Hit(ClickInfo)` 한 곳으로 들어간다. 입력을 받는 클래스는 `ClickInfo`를 만들어 `Hit`에 넘기기만 하고, 골드를 직접 바꾸거나 연출을 직접 부르지 않는다.
- 재화는 `CurrencyManager`로만 바꾼다. 화면은 `CurrencyManager`의 이벤트를 구독해 바뀔 때만 다시 그리고, `Update`에서 값을 읽지 않는다.
- 새 연출을 추가할 때는 `IFeedback` 구현 컴포넌트를 더하고 `Capybara`, `FeedbackContainer`, `IFeedback`을 고치지 않는다. 순서는 `add-feedback` Skill을 따른다.
- 맞을 때마다 생기는 대미지 숫자(`DamageFloater`)와 타격 이펙트(`HitEffect`)는 `Instantiate`·`Destroy`하지 않는다. 그 피드백 컴포넌트가 가진 `ObjectPool`에서 `Get`으로 꺼내고, 연출이 끝나면 오브젝트가 스스로 `Release`해 풀로 돌아간다.
- 타격 이펙트 프리팹은 `Assets/02_Prefab/Effect`에 두고, 루트에 `HitEffect`를 붙이고 파티클의 Play On Awake를 끈다. 재생은 `HitEffect.Play`로만 하고, 끝나면 `OnParticleSystemStopped`에서 풀로 돌아간다.
- 화면에 보이는 큰 숫자는 `ToFormattedString()`으로 적는다.
- C# 파일을 만들거나 고친 뒤에는 `dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn`을 돌려 통과시킨다.

## 작업 방식

- 요청받은 범위 밖의 파일을 고치지 않는다.
- 코드를 고친 뒤에는 Console에 컴파일 오류가 없는지 확인한다.
- `4.Domain`이나 명세를 고치면 EditMode 테스트를 실행한다. 테스트는 `Assets/01_Script/Tests/Editor`에 둔다.

## 아웃게임 구조

아웃게임 코드(`Assets/01_Script/Outgame`, `Assets/01_Script/UI`)를 만들거나 고치기 전에 `.claude/rules/outgame.md`를 읽고 따른다.
