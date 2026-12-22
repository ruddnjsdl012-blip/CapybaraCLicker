using UnityEngine;

namespace CitrusFarm
{
    // 귤을 따는 소리를 내는 연출.
    public class SoundFeedback : MonoBehaviour, IFeedback
    {
        [SerializeField] private float _pitchRange = 0.12f;

        public void Play(HarvestInfo info)
        {
            // 누를 때마다 높이를 조금씩 바꾼다.
            AudioManager.Instance.Play(SoundId.Harvest, _pitchRange, 0.7f);
        }
    }
}
