using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CitrusFarm
{
    // 안내 글과 버튼 하나나 둘을 보여 주는 팝업.
    public class UI_MessagePopup : UI_Popup
    {
        [Header("안내")]
        [SerializeField] private TMP_Text _titleText;
        [SerializeField] private TMP_Text _bodyText;
        [SerializeField] private Button _confirmButton;
        [SerializeField] private TMP_Text _confirmText;
        [SerializeField] private Button _cancelButton;

        private Action _onConfirmed;

        protected override void OnAwake()
        {
            // 확인은 할 일을 하고 닫고, 취소는 그냥 닫는다.
            _confirmButton.onClick.AddListener(Confirm);
            _cancelButton.onClick.AddListener(Close);
        }

        // 꼭 확인해야 하는 안내면 canCancel을 false로 둔다.
        public void Show(string title, string body, string confirm, Action onConfirmed, bool canCancel = false)
        {
            // 글과 할 일을 바꾼 뒤 연다.
            _titleText.text = title;
            _bodyText.text = body;
            _confirmText.text = confirm;
            _onConfirmed = onConfirmed;
            _cancelButton.gameObject.SetActive(canCancel);
            Open();
        }

        private void Confirm()
        {
            // 닫기 시작한 뒤 할 일을 부른다.
            Close();
            _onConfirmed?.Invoke();
        }
    }
}
