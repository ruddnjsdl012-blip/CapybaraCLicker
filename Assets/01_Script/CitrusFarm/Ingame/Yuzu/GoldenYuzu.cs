using System;
using DG.Tweening;
using UnityEngine;

namespace CitrusFarm
{
    // 잠깐 나타났다 사라지는 황금 유자. 누르면 잡힌다.
    public class GoldenYuzu : MonoBehaviour, IClickTarget
    {
        private const float ShowSeconds = 0.5f;

        [SerializeField] private Collider2D _collider;
        [SerializeField] private Transform _visual;

        private Vector3 _scale;
        private float _secondsLeft;

        // 잡혔을 때 잡힌 자리를 알린다.
        public event Action<Vector2> OnCaught;

        // 놓쳤을 때 알린다.
        public event Action OnMissed;

        private void Awake()
        {
            // 원래 크기를 기억해 둔다.
            _scale = _visual.localScale;
        }

        public void Appear(Vector2 position, float lifetime)
        {
            // 다른 것보다 앞에서 눌리도록 z를 당겨 놓고 켠다.
            transform.position = new Vector3(position.x, position.y, -1f);
            gameObject.SetActive(true);
            _collider.enabled = true;
            _secondsLeft = lifetime;

            // 튀어나온 뒤 흔들리며 눈에 띄게 한다.
            _visual.DOKill();
            _visual.localScale = Vector3.zero;
            _visual.localRotation = Quaternion.Euler(0f, 0f, -12f);
            _visual.DOScale(_scale, ShowSeconds).SetEase(Ease.OutBack);
            _visual.DOLocalRotate(new Vector3(0f, 0f, 12f), 0.7f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
        }

        public void Click(Vector2 worldPosition)
        {
            // 한 번만 잡히게 바로 끄고 알린다.
            Hide(0.15f);
            OnCaught?.Invoke(transform.position);
        }

        private void Update()
        {
            // 남은 시간이 지나면 조용히 사라진다.
            if (_secondsLeft <= 0f)
            {
                return;
            }

            _secondsLeft -= Time.deltaTime;
            if (_secondsLeft <= 0f)
            {
                Hide(ShowSeconds);
                OnMissed?.Invoke();
            }
        }

        private void Hide(float seconds)
        {
            // 누를 수 없게 하고 작아진 뒤 끈다.
            _secondsLeft = 0f;
            _collider.enabled = false;
            _visual.DOKill();
            _visual.DOScale(Vector3.zero, seconds).SetEase(Ease.InBack).OnComplete(() => gameObject.SetActive(false));
        }

        private void OnDestroy()
        {
            // 남은 Tween을 끊는다.
            _visual.DOKill();
        }
    }
}
