---
paths:
  - "Assets/01_Script/Ingame/**/*.cs"
---

# 인게임 구조

- 대미지는 모두 `Capybara.Hit(ClickInfo)` 한 곳으로 들어간다. 입력을 받는 클래스는 `ClickInfo`를 만들어 `Hit`에 넘기기만 하고, 골드를 직접 바꾸거나 연출을 직접 부르지 않는다.
- 화면 입력(`Pointer`)을 처리할 때는 누른 화면 좌표를 `EventSystem`으로 검사한다. UI가 입력을 받는 위치면 `Hit`을 부르지 않는다.
- `ClickInfo`의 대미지는 `UpgradeManager`의 `ClickPower`와 `AutoPower`에서 읽는다.
- 골드는 `Capybara.Hit`에서 `CurrencyManager.Add`로 올린다. 재화와 화면의 규칙은 `.claude/rules/outgame.md`를 따른다.
- 새 연출을 추가할 때는 `IFeedback` 구현 컴포넌트를 더하고 `Capybara`, `FeedbackContainer`, `IFeedback`을 고치지 않는다. 순서는 `add-feedback` Skill을 따른다.
- 맞을 때마다 생기는 대미지 숫자(`DamageFloater`)와 타격 이펙트(`HitEffect`)는 `Instantiate`·`Destroy`하지 않는다. 그 피드백 컴포넌트가 가진 `ObjectPool`에서 `Get`으로 꺼내고, 연출이 끝나면 오브젝트가 스스로 `Release`해 풀로 돌아간다.
- 타격 이펙트 프리팹은 `Assets/02_Prefab/Effect`에 두고, 루트에 `HitEffect`를 붙이고 파티클의 Play On Awake를 끈다. 재생은 `HitEffect.Play`로만 하고, 끝나면 `OnParticleSystemStopped`에서 풀로 돌아간다.
- 화면에 보이는 큰 숫자는 `ToFormattedString()`으로 적는다.
