using CitrusFarm.Domain;
using UnityEngine;

namespace CitrusFarm
{
    // 농장에 들어온 순간의 일을 맡는 클래스. 새 농장이면 첫 이야기를, 돌아왔으면 자란 귤을 보여 준다.
    public class FarmOpening : MonoBehaviour
    {
        [SerializeField] private UI_OfflinePopup _offlinePopup;

        private void Start()
        {
            // 처음이면 첫 장을 연다. 이야기 창은 매니저의 이벤트를 듣고 열린다.
            if (StoryManager.Instance.Current == Chapter.None)
            {
                StoryManager.Instance.TryAdvance();
                return;
            }

            // 자리를 비운 동안 자란 귤이 있으면 알려 준다.
            (Currency reward, double seconds) = new ClaimOfflineRewardUseCase().Execute();
            if (reward.Amount > 0)
            {
                _offlinePopup.Show(reward, seconds);
            }
        }
    }
}
