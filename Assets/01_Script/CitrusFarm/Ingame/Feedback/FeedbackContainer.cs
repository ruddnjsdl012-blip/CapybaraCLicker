using UnityEngine;

namespace CitrusFarm
{
    // 자신과 자식에 붙은 연출을 모아 한꺼번에 재생하는 클래스. 연출이 늘어도 고치지 않는다.
    public class FeedbackContainer : MonoBehaviour
    {
        private IFeedback[] _feedbacks;

        private void Awake()
        {
            // 붙어 있는 연출을 모두 찾아 둔다.
            _feedbacks = GetComponentsInChildren<IFeedback>(true);
        }

        public void PlayAll(HarvestInfo info)
        {
            // 연출마다 같은 정보를 넘긴다.
            foreach (IFeedback feedback in _feedbacks)
            {
                feedback.Play(info);
            }
        }
    }
}
