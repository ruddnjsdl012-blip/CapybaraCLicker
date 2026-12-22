# 구조

## 계층

```
1.UI ─→ 2.UseCase ─→ 3.Manager ─→ 4.Domain ←─ 5.Repository
              Ingame ──────┘
```

| 어셈블리 | 폴더 | 아는 것 |
| --- | --- | --- |
| `CitrusFarm.Domain` | `4.Domain` | 순수 C#과 UniTask. UnityEngine은 참조하지 못하게 막았다 |
| `CitrusFarm.Infrastructure` | `5.Repository` | Domain, UniTask, UnityWebRequest, JSON |
| `CitrusFarm.Game` | 나머지 | 위의 둘과 uGUI, TMP, DOTween |

참조 방향을 폴더 이름의 약속으로만 두지 않고 어셈블리로 나눴습니다. 도메인에서 화면이나 서버 코드를 부르면 컴파일되지 않습니다.

## 계층마다 하는 일

- **Domain**: 재화, 건물, 연구, 피버, 환생, 이야기의 규칙입니다. `Currency`는 바뀌지 않는 값 객체이고, `Building`과 `Wallet`은 자기 상태를 지키는 엔티티입니다. 저장소와 인증은 `Ports` 폴더의 인터페이스로만 압니다.
- **Repository**: `Ports`의 인터페이스를 서버 통신으로 구현합니다. DTO는 이 계층 밖으로 나가지 않습니다.
- **Manager**: 도메인 객체를 하나씩 들고 바뀌면 이벤트를 냅니다. 저장할 것이 있는 매니저는 `ISaveSection`을 구현합니다.
- **UseCase**: 플레이어가 하는 일 하나를 끝까지 처리합니다. 예를 들어 건물 사기는 재화를 쓰고 건물을 늘립니다. 이야기와 생산량은 건물 이벤트를 듣고 스스로 바뀝니다.
- **UI, Ingame**: 값을 그리고 입력을 받습니다. 규칙을 계산하지 않습니다.

## 쓴 패턴과 이유

| 패턴 | 자리 | 이유 |
| --- | --- | --- |
| Repository | `Ports`, `5.Repository` | 테스트에서 가짜 통신으로 바꿔 끼운다 |
| Specification | `EmailSpecification`, `PasswordSpecification` | 입력 규칙과 안내 문구를 한곳에 둔다 |
| Result | `Result<T>`, `FailReason` | 연결 끊김, 충돌, 만료는 예외가 아니라 자주 있는 결과라 값으로 다룬다 |
| Observer | 매니저의 이벤트 | 매니저가 화면을 모르게 한다 |
| Strategy | `IFeedback` 구현 네 가지 | 클릭 연출을 컴포넌트로 더하고 뺀다 |
| Object Pool | 숫자 플로터 | 클릭할 때마다 생기는 가비지를 줄인다. 과일은 파티클 하나를, 효과음은 정해 둔 AudioSource를 돌려 쓴다 |
| Singleton | `SingletonBehaviour<T>` | 씬마다 하나인 매니저에만 쓴다 |

## 저장 데이터가 모이는 길

`SaveManager`는 각 매니저의 속사정을 모릅니다. `ISaveSection`을 구현한 매니저를 돌며 자기 몫을 `FarmSave`에 적게 하고, 불러올 때는 반대로 읽게 합니다. 저장할 것이 늘어도 `SaveManager`는 고치지 않습니다.

## 만드는 도구

프리팹과 씬은 `Tools/CitrusFarm/Builder`의 에디터 스크립트가 조립합니다. 게임이 켜진 뒤에 코드로 UI를 만들지는 않습니다. 그림과 소리도 `Tools/CitrusFarm/Art`, `Tools/CitrusFarm/Audio`의 스크립트로 다시 만들 수 있습니다.

씬이나 프리팹을 Unity에서 손으로 고쳤다면 조립 스크립트를 다시 돌리지 않습니다. 손으로 고친 내용이 사라집니다.
