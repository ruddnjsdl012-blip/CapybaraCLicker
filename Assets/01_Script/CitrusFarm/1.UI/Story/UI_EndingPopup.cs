using CitrusFarm.Domain;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CitrusFarm
{
    // 왕국을 선포한 농부의 기록을 보여 주는 엔딩 팝업.
    public class UI_EndingPopup : UI_Popup
    {
        [Header("기록")]
        [SerializeField] private TMP_Text _timeText;
        [SerializeField] private TMP_Text _bestText;
        [SerializeField] private TMP_Text _earnedText;
        [SerializeField] private TMP_Text _clickText;
        [SerializeField] private TMP_Text _buildingText;
        [SerializeField] private TMP_Text _yuzuText;
        [SerializeField] private Button _rebirthButton;
        [SerializeField] private UI_RebirthPopup _rebirthPopup;
        [SerializeField] private ParticleSystem _confetti;

        protected override void OnAwake()
        {
            // 새 농장 버튼은 엔딩을 닫고 환생 창을 연다.
            _rebirthButton.onClick.AddListener(() =>
            {
                Close();
                _rebirthPopup.Open();
            });
        }

        protected override void OnOpened()
        {
            // 이번 농장의 기록을 적는다.
            StatisticsManager statistics = StatisticsManager.Instance;
            _timeText.text = TimeFormatter.Format(statistics.EndingSeconds);
            _bestText.text = TimeFormatter.Format(statistics.BestRunSeconds);
            _earnedText.text = $"{NumberFormatter.Format(statistics.RunEarned)}개";
            _clickText.text = $"{NumberFormatter.Format(statistics.Clicks)}번";
            _buildingText.text = $"{statistics.TotalBuildingCount}채";
            _yuzuText.text = $"{statistics.YuzuCaught}개";
            _confetti.Play();
        }
    }
}
