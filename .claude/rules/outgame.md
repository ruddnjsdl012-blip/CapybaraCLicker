---
paths:
  - "Assets/01_Script/Outgame/**/*.cs"
  - "Assets/01_Script/UI/**/*.cs"
---

# 아웃게임 구조

도메인마다 `Outgame/{도메인}` 아래에 필요한 번호 폴더만 만든다. 1계층 화면은 `UI/{도메인}`에 두고 클래스 이름은 `UI_`로 시작한다.

1. **Presentation(UI)**는 화면을 그리고 버튼 입력을 받는다. 시작할 때 값을 한 번 맞추고 변경 이벤트를 구독하며, 파괴될 때 구독을 해제한다.
2. **UseCase**는 플레이어가 하는 일 하나를 끝까지 처리한다. 여러 매니저를 순서대로 호출하며 `CanExecute`와 `Execute`를 둔다.
3. **Manager**는 도메인 상태를 관리한다. 상태를 바꾸고 저장한 뒤 변경 이벤트를 발행한다.
4. **Domain**은 값 객체, 엔티티, 명세, 저장소 인터페이스와 기획 값의 규칙을 둔다. 값 객체는 불변이며 엔티티는 자기 상태를 바꾸는 규칙을 가진다.
5. **Repository**는 Domain의 저장소 또는 서비스 인터페이스를 구현한다. PlayerPrefs 저장소는 계정별 키로 바뀐 값을 기록한다.

## 참조 방향

- 기본 방향은 UI → UseCase → Manager → Domain이다. Repository 구현도 Domain의 인터페이스를 참조한다. Manager는 초기화할 때 자신이 사용할 구현을 만들고 인터페이스로 보관한다.
- 화면은 값을 읽거나 이벤트를 구독할 때 Manager를 바로 사용할 수 있다. 입력 안내용으로 Domain 명세의 `ErrorMessage`를 읽을 수 있다. 버튼의 활성 여부는 UseCase의 `CanExecute`로 정한다.
- 인증 세션의 이메일은 계정별 저장소가 필요한 Manager가 초기화할 때 `AccountManager`에서 읽는다. 여러 도메인 상태를 바꾸는 일은 UseCase에서 조율한다.
- 인게임은 Manager를 통해 재화와 업그레이드 상태를 사용한다. Domain끼리는 값 객체와 종류 열거형을 공유할 수 있다.
- 재화는 `CurrencyManager`로 바꾸며, 큰 숫자는 `ToFormattedString()`으로 표시한다.
