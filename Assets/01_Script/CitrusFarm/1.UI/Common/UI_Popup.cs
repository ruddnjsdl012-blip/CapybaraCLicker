using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace CitrusFarm
{
    // 모든 팝업의 부모. 열고 닫는 연출, 소리, Esc 키를 한곳에서 맡는다.
    public abstract class UI_Popup : MonoBehaviour
    {
        private const float OpenSeconds = 0.25f;
        private const float CloseSeconds = 0.12f;

        // 지금 열려 있는 팝업. 마지막이 맨 위다.
        private static readonly List<UI_Popup> OpenPopups = new List<UI_Popup>();

        [Header("팝업 공통")]
        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField] private Transform _panel;
        [SerializeField] private Button[] _closeButtons;

        private bool _isClosing;

        // 팝업이 하나라도 열려 있는지. 알림은 이 동안 기다린다.
        public static bool IsAnyOpen => OpenPopups.Count > 0;

        // 완전히 닫힌 뒤 부른다.
        public event Action OnClosed;

        // 닫기 버튼과 Esc로 닫아도 되는지. 닫기 버튼이 없는 팝업은 Esc로도 닫히지 않는다.
        protected virtual bool CanCloseByUser => _closeButtons.Length > 0;

        private void Awake()
        {
            // 닫기 버튼을 모두 연결하고 상속한 클래스의 초기화를 부른다.
            foreach (Button button in _closeButtons)
            {
                button.onClick.AddListener(CloseByUser);
            }

            OnAwake();
        }

        private void OnEnable()
        {
            // 맨 위에 쌓는다.
            OpenPopups.Add(this);
        }

        private void OnDisable()
        {
            // 닫혔거나 씬이 끝났으면 목록에서 뺀다.
            OpenPopups.Remove(this);
        }

        private void Update()
        {
            // 맨 위에 있을 때만 Esc를 받는다.
            Keyboard keyboard = Keyboard.current;
            bool isTop = OpenPopups[OpenPopups.Count - 1] == this;
            if (isTop && keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
            {
                CloseByUser();
            }

            OnUpdate();
        }

        private void OnDestroy()
        {
            // 남은 Tween을 끊는다.
            DOTween.Kill(this);
            OnDestroyed();
        }

        public void Open()
        {
            // 이미 열려 있으면 그대로 둔다.
            if (gameObject.activeSelf && !_isClosing)
            {
                return;
            }

            // 켜고 내용을 채운 뒤 튀어나오게 한다.
            DOTween.Kill(this);
            _isClosing = false;
            gameObject.SetActive(true);
            transform.SetAsLastSibling();
            _canvasGroup.interactable = true;
            _canvasGroup.alpha = 0f;
            _panel.localScale = Vector3.one * 0.85f;
            OnOpened();
            AudioManager.Instance.Play(SoundId.PopupOpen, 0f, 0.6f);
            DOTween.To(() => _canvasGroup.alpha, value => _canvasGroup.alpha = value, 1f, OpenSeconds * 0.6f).SetTarget(this).SetUpdate(true);
            _panel.DOScale(1f, OpenSeconds).SetEase(Ease.OutBack).SetTarget(this).SetUpdate(true);
        }

        public void Close()
        {
            // 닫는 중에 다시 눌러도 한 번만 닫는다.
            if (_isClosing || !gameObject.activeSelf)
            {
                return;
            }

            // 흐려진 뒤 끄고 알린다.
            _isClosing = true;
            _canvasGroup.interactable = false;
            AudioManager.Instance.Play(SoundId.PopupClose, 0f, 0.5f);
            DOTween.Kill(this);
            DOTween.To(() => _canvasGroup.alpha, value => _canvasGroup.alpha = value, 0f, CloseSeconds).SetTarget(this).SetUpdate(true)
                .OnComplete(() =>
                {
                    _isClosing = false;
                    gameObject.SetActive(false);
                    OnClosed?.Invoke();
                });
        }

        private void CloseByUser()
        {
            // 지금 닫아도 되는 팝업만 닫는다.
            if (CanCloseByUser)
            {
                Close();
            }
        }

        // 상속한 클래스가 Awake 대신 초기화를 넣는 자리.
        protected virtual void OnAwake()
        {
        }

        // 열릴 때마다 내용을 채우는 자리.
        protected virtual void OnOpened()
        {
        }

        // 상속한 클래스가 Update 대신 쓰는 자리.
        protected virtual void OnUpdate()
        {
        }

        // 상속한 클래스가 OnDestroy 대신 정리를 넣는 자리.
        protected virtual void OnDestroyed()
        {
        }
    }
}
