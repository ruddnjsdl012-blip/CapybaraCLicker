using CitrusFarm.Domain;
using TMPro;
using UnityEngine;

namespace CitrusFarm
{
    // 자리를 비운 동안 자란 귤을 알려 주는 팝업.
    public class UI_OfflinePopup : UI_Popup
    {
        [Header("오프라인 보상")]
        [SerializeField] private TMP_Text _timeText;
        [SerializeField] private UI_NumberText _rewardText;
        [SerializeField] private TMP_Text _ruleText;

        public void Show(Currency reward, double seconds)
        {
            // 비운 시간과 받은 귤, 규칙을 적고 연다.
            FarmBalance balance = FarmSession.Instance.Specs.Balance;
            _timeText.text = $"{TimeFormatter.Format(seconds)} 동안 농장이 쉬지 않고 일했어요.";
            _rewardText.Show(reward.Amount);
            _ruleText.text = $"자리를 비우면 최대 {TimeFormatter.Format(balance.OfflineMaxSeconds)}까지 생산의 {balance.OfflineRatio * 100:0.#}%로 자라요.";
            Open();
            AudioManager.Instance.Play(SoundId.Reward);
        }
    }
}
