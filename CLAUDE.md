# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

이 파일은 이 저장소에서 작업하는 Claude Code(와 AGENTS.md를 거쳐 읽는 다른 코딩 에이전트)가 지킬 프로젝트 규칙이다.

## 자주 쓰는 명령

프로젝트 루트에서 실행한다.

| 하는 일 | 명령 |
| --- | --- |
| 코드 규칙 검사 (pre-commit 훅과 같음) | `dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn` |
| 코드 규칙 자동 수정 | `dotnet format Tools/Lint/Lint.csproj --severity warn` |
| Unity 에디터 연결 상태 | `unity status` (`ready`면 연결됨) |
| Unity Console 읽기 | `unity command console get` (`compilationFailed`, `consoleErrors`로 컴파일 결과 확인) |

- 자동 수정은 들여쓰기·중괄호·접근 제한자는 고치지만 이름 규칙 위반(IDE1006)은 고치지 않는다. 이름은 직접 바꾼다.
- 검사 대상은 Assets/01_Script의 C# 파일뿐이다(.editorconfig와 Lint.csproj가 범위를 정한다).
- Claude Code에서는 같은 일을 unity-editor-mcp 도구(Console 읽기, 재컴파일)로도 할 수 있다.

## 게임

세로 화면(1080×2400) 2D 클리커다. 카피바라를 눌러 골드를 벌고, 골드로 업그레이드를 산다. Unity 6000.3.22f1과 URP 2D Renderer를 기준으로 하며, 씬은 Assets/00_Scene/GameScene.unity 하나다.

## 범위

- 만드는 것: 카피바라 클릭, 오리 자동 공격, 골드와 젬, 손맛 연출과 대미지 플로터, 업그레이드 5종, 이메일 로그인과 회원가입, 출석체크 7칸, 게임 서버 저장
- 만들지 않는 것: 피버, 동료 3종과 동료 탭, 상점·결제·광고, 룰렛·퀘스트, 랭킹·공지·펀챗, 소셜 로그인, 보너스 카피바라, 오브젝트 풀링, 통계 화면
- 요청에 없는 기능은 추가하지 않는다.

## 용어

| 기획의 말 | 코드 이름 |
| --- | --- |
| 카피바라 | Capybara |
| 오리의 자동 공격 | AutoClicker |
| 골드·젬 | CurrencyType.Gold, CurrencyType.Gem |
| 재화 | Currency |
| 클릭 파워·자동 파워 | ClickPower, AutoPower |
| 업그레이드 | UpgradeType, UpgradeSpec |
| 계정 | Account, PlayerId |
| 출석 | AttendanceManager |

## 파일 자리

- 새 에셋은 Assets 아래의 기존 번호 폴더에 둔다. 스크립트는 Assets/01_Script, 기획 값은 Assets/07_Data에 둔다.
- 프리팹은 Assets/02_Prefab의 Ingame(Stage, Capybara, Duck, DamageFloater)과 UI(HUD, UI_UpgradeItem, UI_Login, UI_AttendancePopup)로 나눈다. Assets/04_Animation의 클립과 Animator Controller는 요청 없이 고치지 않는다.
- GameScene의 Hierarchy는 --- Manager ---, --- Click ---, --- Game ---, --- UI --- 네 묶음이다. 새 오브젝트도 맞는 묶음 아래에 둔다. Main Camera와 Global Light 2D는 묶음 밖에, BGM은 Manager 아래에, EventSystem은 UI 아래에 있다.
- Stage, Capybara, Duck 프리팹은 --- Game --- 아래에 있다. Capybara의 루트에 Box Collider 2D가 있고 자식 Visual에 Sprite Renderer와 Animator가 있다.
- Unity가 생성한 파일과 폴더(*.csproj, *.sln, Library, Temp, Logs, UserSettings)는 손으로 고치지 않는다. 씬·프리팹 수정과 에셋 이동은 Unity Editor에서 하고 .meta 파일은 에셋과 함께 관리한다.

## UI

- 제공 UI 프리팹과 자식 이름을 그대로 사용한다. 코드로 UI를 새로 만들지 않는다.
- uGUI와 TextMeshPro를 사용한다. 기본 TMP 글꼴 대신 Assets/06_Font의 LILITAONE-REGULAR와 ONE-Mobile-POP SDF 에셋을 쓰고 세로 화면에서 배치를 확인한다.

## 입력

- 신형 Input System만 쓴다. 누름은 Pointer.current로 받고 Input.GetMouseButtonDown은 쓰지 않는다.
- 액션 파일은 Assets/Settings/InputSystem_Actions.inputactions다. uGUI의 EventSystem에는 InputSystemUIInputModule을 쓴다.

## 코드 규칙

Microsoft .NET 코딩 컨벤션을 따른다.

| 대상 | 규칙 | 예 |
| --- | --- | --- |
| 클래스·메서드·프로퍼티·이벤트 | PascalCase | Capybara, Hit, ClickPower |
| private 필드 | _camelCase | _clickPower |
| 매개변수·지역 변수 | camelCase | damage |
| const·static readonly | PascalCase | MaxLevel |
| 인터페이스 | I + PascalCase | IFeedback |
| 들여쓰기 | 공백 4칸 | |
| 중괄호 | 새 줄에서 연다 | |

Unity에서 더 지키는 것:

- 인스펙터로 내보낼 필드는 [SerializeField] private _camelCase로 쓴다. public 필드를 쓰지 않는다.
- Awake, Update 같은 Unity 메서드에도 private을 적는다.
- 코드에 한국어 주석을 단다. 클래스 위에 무엇을 하는 클래스인지 한 줄, 메서드 안에는 단계마다 한 줄을 적는다.

## 커밋

- Git 훅(Husky.Net, core.hooksPath = .husky)이 커밋을 검사한다. pre-commit은 위의 코드 규칙 검사를, commit-msg는 `type: 설명` 형식(feat, fix, refactor, asset, docs, test, chore 등)을 검사한다.
- 훅을 건너뛰지(--no-verify) 않는다. 검사에 걸리면 코드나 메시지를 고친다.
- 새로 Clone한 뒤에는 프로젝트 루트에서 `dotnet tool restore`와 `dotnet husky install`을 한 번 실행한다.

## 작업 방식

- 요청받은 범위 밖의 파일을 고치지 않는다.
- 코드를 고친 뒤에는 Console에 컴파일 오류가 없는지 확인한다.
