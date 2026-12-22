using CitrusFarm.Domain;
using UnityEngine;

namespace CitrusFarm
{
    // 욕조에 앉은 농부 카피바라. 누르면 귤을 따고 붙어 있는 연출을 모두 재생한다.
    [RequireComponent(typeof(FeedbackContainer))]
    public class Farmer : MonoBehaviour, IClickTarget
    {
        private readonly HarvestUseCase _harvest = new HarvestUseCase();
        private FeedbackContainer _feedbacks;

        private void Awake()
        {
            // 같은 오브젝트의 연출 묶음을 찾아 둔다.
            _feedbacks = GetComponent<FeedbackContainer>();
        }

        public void Click(Vector2 worldPosition)
        {
            // 귤을 따고, 딴 양과 자리를 연출에 넘긴다.
            Currency amount = _harvest.Execute();
            _feedbacks.PlayAll(new HarvestInfo(amount.Amount, worldPosition, FeverManager.Instance.IsActive(FeverKind.Hand)));
        }
    }
}
