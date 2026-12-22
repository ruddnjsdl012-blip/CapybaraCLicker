---
paths:
  - "Assets/01_Script/CitrusFarm/**/*.cs"
  - "Assets/01_Script/Tests/Editor/CitrusFarm/**/*.cs"
  - "Tools/CitrusFarm/**"
---

# 카피바라 귤 왕국 구조

가로 1920×1080의 별도 게임이다. 기존 카피바라 클리커의 코드, 씬, 프리팹을 참조하지도 고치지도 않는다. 설계 이유는 `docs/citrus-farm/architecture.md`에 있다.

## 참조 방향

- UI → UseCase → Manager → Domain ← Repository. Ingame은 UseCase와 Manager를 쓴다.
- `CitrusFarm.Domain`은 UnityEngine을 참조하지 않는다. 시간, 난수, 서버가 필요하면 값이나 인터페이스로 받는다.
- 어셈블리 참조를 늘려야만 풀리는 문제라면 멈추고 자리가 맞는지 먼저 본다.
- 여러 매니저를 바꾸는 일은 UseCase에서 한다. 매니저끼리는 이벤트로 알린다.

## 서버

- 실패는 예외 대신 `Result<T>`와 `FailReason`으로 돌려준다.
- 다시 보내도 결과가 같은 요청만 `canRetry`를 켠다. 보상 요청은 같은 `request_id`로 보낼 때만 켠다.
- 저장 충돌(409)을 최신 번호로 바꿔 다시 저장하지 않는다. 다른 창의 진행을 지운다.
- 출석 날짜와 자리를 비운 시간은 서버 시각으로만 계산한다.
- 기획 값은 서버 저장소의 `src/citrus/data`에서 고친다. 게임 코드에 숫자를 적지 않는다.
- 배포용 서버 주소는 `ServerConfig.asset`에 둔다. Supabase 키는 이 게임에 넣지 않는다.

## 화면과 성능

- 매 프레임 바뀌는 숫자는 `UI_NumberText`로 그린다. `Update`에서 문자열을 만들지 않는다.
- 클릭마다 생기는 것은 `ObjectPool`로 돌려 쓴다.
- DOTween의 UI 확장(`DOFade` 등)은 어셈블리 밖이라 쓸 수 없다. `DOTween.To`를 쓴다.
- 도메인 다시 불러오기가 꺼져 있다. 정적 필드는 플레이를 시작할 때 직접 비운다.

## 확인

- 도메인이나 통신을 고치면 `CitrusFarm.EditModeTests`를 돌린다.
- 기획 값을 고치면 `citrus-balance` 스킬로 엔딩 시간을 확인한다.
- 화면에 새 글자를 쓰면 `Tools/CitrusFarm/Builder/build.py assets`로 글꼴을 다시 굽는다.
