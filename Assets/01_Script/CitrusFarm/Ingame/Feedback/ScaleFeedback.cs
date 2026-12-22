using DG.Tweening;
using UnityEngine;

namespace CitrusFarm
{
    // 누르면 찌그러졌다 돌아오는 연출.
    public class ScaleFeedback : MonoBehaviour, IFeedback
    {
        [SerializeField] private Vector3 _punch = new Vector3(0.08f, -0.08f, 0f);
        [SerializeField] private float _duration = 0.2f;

        private Vector3 _originalScale;

        private void Awake()
        {
            // 원래 크기를 기억해 둔다.
            _originalScale = transform.localScale;
        }

        public void Play(HarvestInfo info)
        {
            // 이어 누르면 처음 크기에서 다시 시작한다.
            transform.DOKill();
            transform.localScale = _originalScale;
            transform.DOPunchScale(Vector3.Scale(_originalScale, _punch) * (info.IsPowerful ? 1.8f : 1f), _duration, 6, 0.6f);
        }

        private void OnDestroy()
        {
            // 남은 Tween을 끊는다.
            transform.DOKill();
        }
    }
}
