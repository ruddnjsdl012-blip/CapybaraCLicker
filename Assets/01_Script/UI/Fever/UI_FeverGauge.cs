using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 피버 상태를 HUD의 막대, 문구, 배너에 표시한다.
public sealed class UI_FeverGauge : MonoBehaviour
{
    [SerializeField] private Image _fill;
    [SerializeField] private TMP_Text _percent;
    [SerializeField] private GameObject _banner;
    [SerializeField] private Sprite _normalFillSprite;
    [SerializeField] private Sprite _feverFillSprite;

    private FeverManager _manager;

    private void Start()
    {
        // 충전 이벤트를 구독하고 초기 화면을 맞춘다.
        _manager = FeverManager.Instance;
        _manager.OnFeverChanged += Refresh;
        Refresh();
    }

    private void OnDestroy()
    {
        // 화면이 사라질 때 충전 이벤트 구독을 해제한다.
        if (_manager != null)
        {
            _manager.OnFeverChanged -= Refresh;
        }
    }

    private void Refresh()
    {
        // 같은 피버 상태를 기준으로 막대, 문구, 배너를 갱신한다.
        IReadOnlyFever fever = _manager.Fever;
        _fill.fillAmount = fever.GaugeRatio;
        _fill.sprite = fever.IsActive ? _feverFillSprite : _normalFillSprite;
        _percent.text = fever.PercentText;
        _banner.SetActive(fever.IsActive);
    }
}
