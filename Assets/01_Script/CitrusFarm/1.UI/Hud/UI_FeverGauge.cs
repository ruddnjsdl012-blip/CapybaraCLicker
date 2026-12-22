using CitrusFarm.Domain;
using TMPro;
using UnityEngine;

namespace CitrusFarm
{
    // 피버 하나의 남은 시간을 보여 주는 게이지.
    public class UI_FeverGauge : MonoBehaviour
    {
        [SerializeField] private FeverKind _kind;
        [SerializeField] private GameObject _root;
        [SerializeField] private UI_Gauge _gauge;
        [SerializeField] private TMP_Text _titleText;
        [SerializeField] private TMP_Text _secondsText;

        private int _shownSeconds = -1;

        private void Start()
        {
            // 배수는 서버의 기획 값을 그대로 적는다.
            FarmBalance balance = FarmSession.Instance.Specs.Balance;
            _titleText.text = _kind == FeverKind.Hand ? $"신들린 손 ×{balance.HandMultiplier:0.#}" : $"대풍년 ×{balance.HarvestMultiplier:0.#}";
            _root.SetActive(false);
        }

        private void Update()
        {
            // 켜져 있을 때만 보이고 막대를 줄인다.
            bool isActive = FeverManager.Instance.IsActive(_kind);
            if (_root.activeSelf != isActive)
            {
                _root.SetActive(isActive);
            }

            if (!isActive)
            {
                return;
            }

            _gauge.Show(FeverManager.Instance.GetRemainingRatio(_kind));

            // 초가 바뀔 때만 글자를 고친다.
            int seconds = Mathf.CeilToInt((float)FeverManager.Instance.GetRemaining(_kind));
            if (seconds != _shownSeconds)
            {
                _shownSeconds = seconds;
                _secondsText.SetText("{0}초", seconds);
            }
        }
    }
}
