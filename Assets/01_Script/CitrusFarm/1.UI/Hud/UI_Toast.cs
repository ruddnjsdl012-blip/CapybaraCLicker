using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CitrusFarm
{
    // 짧은 소식을 차례로 띄웠다 지우는 화면.
    public class UI_Toast : MonoBehaviour
    {
        private const float MoveSeconds = 0.25f;

        // 이보다 밀리면 오래된 소식부터 버린다.
        private const int MaxWaiting = 4;

        [SerializeField] private RectTransform _panel;
        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField] private Image _icon;
        [SerializeField] private TMP_Text _titleText;
        [SerializeField] private TMP_Text _bodyText;
        [SerializeField] private float _showSeconds = 2.4f;

        private readonly Queue<(Sprite Icon, string Title, string Body)> _waiting = new Queue<(Sprite, string, string)>();
        private bool _isShowing;

        private void Awake()
        {
            // 소식이 올 때까지 숨긴다.
            _canvasGroup.alpha = 0f;
        }

        public void Show(Sprite icon, string title, string body)
        {
            // 너무 많이 밀렸으면 가장 오래된 것을 버린다.
            if (_waiting.Count >= MaxWaiting)
            {
                _waiting.Dequeue();
            }

            _waiting.Enqueue((icon, title, body));
        }

        private void Update()
        {
            // 이야기나 팝업을 가리지 않게, 모두 닫혔을 때 다음 소식을 띄운다.
            if (!_isShowing && _waiting.Count > 0 && !UI_Popup.IsAnyOpen)
            {
                ShowNext();
            }
        }

        private void ShowNext()
        {
            // 다음 소식을 적고 밀린 만큼 짧게 보여 준다.
            _isShowing = true;
            (_icon.sprite, _titleText.text, _bodyText.text) = _waiting.Dequeue();
            float showSeconds = _waiting.Count > 0 ? _showSeconds * 0.6f : _showSeconds;
            _panel.anchoredPosition = new Vector2(0f, -40f);
            DOTween.Sequence().SetTarget(this).SetUpdate(true)
                .Append(DOTween.To(() => _panel.anchoredPosition, value => _panel.anchoredPosition = value, Vector2.zero, MoveSeconds).SetEase(Ease.OutBack))
                .Join(DOTween.To(() => _canvasGroup.alpha, value => _canvasGroup.alpha = value, 1f, MoveSeconds))
                .AppendInterval(showSeconds)
                .Append(DOTween.To(() => _canvasGroup.alpha, value => _canvasGroup.alpha = value, 0f, MoveSeconds))
                .OnComplete(() => _isShowing = false);
        }

        private void OnDestroy()
        {
            // 남은 Tween을 끊는다.
            DOTween.Kill(this);
        }
    }
}
