using UnityEngine;
using UnityEngine.UI;

// HUD 공지 버튼으로 공지 목록 창을 연다.
public sealed class UI_NoticeButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private UI_NoticePopup _popup;

    private void Start()
    {
        // 버튼을 누르면 공지 목록 창을 연다.
        _button.onClick.AddListener(_popup.Open);
    }

    private void OnDestroy()
    {
        // 씬을 닫을 때 남아 있는 버튼 연결만 해제한다.
        if (_popup != null)
        {
            _button.onClick.RemoveListener(_popup.Open);
        }
    }
}
