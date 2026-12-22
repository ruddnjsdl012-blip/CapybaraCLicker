using CitrusFarm.Domain;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CitrusFarm
{
    // 받을 황금 씨앗을 보여 주고 새 농장을 시작하게 하는 팝업.
    public class UI_RebirthPopup : UI_Popup
    {
        [Header("환생")]
        [SerializeField] private TMP_Text _seedText;
        [SerializeField] private TMP_Text _multiplierText;
        [SerializeField] private TMP_Text _nextText;
        [SerializeField] private Button _rebirthButton;
        [SerializeField] private TMP_Text _buttonText;
        [SerializeField] private UI_Toast _toast;
        [SerializeField] private Sprite _seedSprite;

        private RebirthUseCase _rebirth;
        private bool _isConfirming;

        protected override void OnAwake()
        {
            // 되돌릴 수 없는 일이라 두 번 눌러야 한다.
            _rebirth = new RebirthUseCase();
            _rebirthButton.onClick.AddListener(HandleRebirthClicked);
        }

        protected override void OnOpened()
        {
            // 열 때마다 처음부터 다시 묻는다.
            _isConfirming = false;
            Refresh();
        }

        private void Refresh()
        {
            // 받을 씨앗과 늘어날 생산을 적는다.
            int seeds = _rebirth.GetSeeds();
            double owned = CurrencyManager.Instance.Get(CurrencyType.GoldenSeed).Amount;
            double before = _rebirth.Rule.GetMultiplier(owned) - 1;
            double after = _rebirth.Rule.GetMultiplier(owned + seeds) - 1;
            _seedText.text = $"황금 씨앗 +{NumberFormatter.Format(seeds)}개";
            _multiplierText.text = $"생산 보너스 +{before * 100:0.#}% → +{after * 100:0.#}%";
            _nextText.text = $"귤을 모두 {NumberFormatter.Format(_rebirth.Rule.GetNextGoal(StatisticsManager.Instance.RunEarned))}개 모으면 씨앗이 하나 더 열려요.";
            _rebirthButton.interactable = _rebirth.CanExecute();
            _buttonText.text = _isConfirming ? "정말 새로 시작할게요" : "새 농장 시작하기";
        }

        private void HandleRebirthClicked()
        {
            // 첫 번째 누름은 한 번 더 묻는다.
            if (!_isConfirming)
            {
                _isConfirming = true;
                Refresh();
                return;
            }

            // 두 번째 누름에 환생한다.
            int seeds = _rebirth.GetSeeds();
            if (_rebirth.Execute())
            {
                Close();
                AudioManager.Instance.Play(SoundId.Rebirth);
                _toast.Show(_seedSprite, "새 농장이 시작됐어요", $"황금 씨앗 {NumberFormatter.Format(seeds)}개를 심었어요. 이번에는 더 빨리 자라요.");
            }
        }
    }
}
