using UnityEngine;

// 클릭으로 맞는 카피바라. 맞으면 대미지만큼 골드를 올리고, 붙어 있는 연출을 모두 재생한다.
[RequireComponent(typeof(FeedbackContainer))]
public class Capybara : MonoBehaviour
{
    private FeedbackContainer _feedbackContainer;

    private void Awake()
    {
        // 같은 오브젝트의 연출 묶음을 찾아 둔다.
        _feedbackContainer = GetComponent<FeedbackContainer>();
    }

    public void Hit(ClickInfo clickInfo)
    {
        // 대미지가 0 이하면 아무것도 하지 않는다.
        if (clickInfo.Damage <= 0)
        {
            return;
        }

        // 충전을 시도하기 전의 배수로 이번 타격의 대미지를 계산한다.
        FeverManager feverManager = FeverManager.Instance;
        float multiplier = feverManager?.Fever?.DamageMultiplier ?? 1f;
        ClickInfo effectiveClickInfo = new ClickInfo(clickInfo.Damage * multiplier, clickInfo.HitPosition, clickInfo.ClickType);

        // 계산한 대미지만큼 골드를 올린다.
        CurrencyManager.Instance.Add(new Currency(CurrencyType.Gold, effectiveClickInfo.Damage));

        // 손으로 누른 타격만 피버를 충전한다.
        if (clickInfo.ClickType == ClickType.Manual)
        {
            feverManager?.TryCharge();
        }

        // 클릭 정보를 넘겨 연출을 모두 재생한다.
        _feedbackContainer.PlayAll(effectiveClickInfo);
    }
}
