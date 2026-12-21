using UnityEngine;
using UnityEngine.UI;

// HUD 룰렛 버튼으로 룰렛 창을 열고 남은 횟수가 있는지 RedDot으로 보인다.
public sealed class UI_RouletteButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private GameObject _redDot;
    [SerializeField] private UI_RoulettePopup _popup;

    // 버튼에 _popup.Open을 연결하고, RedDot을 남은 횟수가 1 이상일 때만 켠다.
    private void Start()
    {
        // 버튼을 누르면 룰렛 창을 연다.
        _button.onClick.AddListener(_popup.Open);

        // 남은 횟수가 1 이상일 때만 빨간 점을 켠다.
        _redDot.SetActive(RouletteManager.Instance.GetRemaining() >= 1);
    }

    // 버튼 연결을 해제한다.
    private void OnDestroy()
    {
        // 씬을 닫을 때 남아 있는 버튼 연결만 해제한다.
        if (_popup != null)
        {
            _button.onClick.RemoveListener(_popup.Open);
        }
    }
}
