using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CitrusFarm
{
    // 버튼을 누르는 느낌과 소리를 더하는 클래스.
    [RequireComponent(typeof(Button))]
    public class UI_ButtonEffect : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        private const float Seconds = 0.08f;

        [SerializeField] private float _pressedScale = 0.94f;

        // 구매처럼 따로 소리를 내는 버튼은 끈다.
        [SerializeField] private bool _hasSound = true;

        private Button _button;

        private void Awake()
        {
            // 눌렸을 때 소리를 내도록 연결한다.
            _button = GetComponent<Button>();
            if (_hasSound)
            {
                _button.onClick.AddListener(() => AudioManager.Instance.Play(SoundId.Button, 0.05f, 0.6f));
            }
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            // 누를 수 있는 버튼만 작아진다.
            if (_button.interactable)
            {
                transform.DOKill();
                transform.DOScale(_pressedScale, Seconds).SetUpdate(true);
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            // 손을 떼면 원래 크기로 돌아온다.
            transform.DOKill();
            transform.DOScale(1f, Seconds).SetUpdate(true);
        }

        private void OnDisable()
        {
            // 누른 채 꺼져도 다음에 원래 크기로 보이게 한다.
            transform.DOKill();
            transform.localScale = Vector3.one;
        }
    }
}
