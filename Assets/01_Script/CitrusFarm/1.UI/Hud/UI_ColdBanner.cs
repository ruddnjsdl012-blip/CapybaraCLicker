using CitrusFarm.Domain;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace CitrusFarm
{
    // 한파가 왔을 때 마을을 얼마나 데웠는지 보여 주는 띠.
    public class UI_ColdBanner : MonoBehaviour
    {
        [SerializeField] private Transform _root;
        [SerializeField] private UI_Gauge _gauge;
        [SerializeField] private TMP_Text _countText;

        private void Start()
        {
            // 지금 상태로 맞추고 한 번 데울 때마다 고친다.
            _root.gameObject.SetActive(false);
            StoryManager.Instance.OnColdChanged += Refresh;
            Refresh();
        }

        private void OnDestroy()
        {
            // 남은 Tween과 이벤트를 정리한다.
            _root.DOKill();
            if (StoryManager.Instance != null)
            {
                StoryManager.Instance.OnColdChanged -= Refresh;
            }
        }

        private void Refresh()
        {
            // 새로 시작했으면 튀어나오게 한다.
            ColdWave coldWave = StoryManager.Instance.ColdWave;
            if (coldWave.IsActive && !_root.gameObject.activeSelf)
            {
                _root.DOKill();
                _root.localScale = Vector3.one * 0.6f;
                _root.DOScale(1f, 0.4f).SetEase(Ease.OutBack);
            }

            // 남은 횟수와 막대를 고친다.
            _root.gameObject.SetActive(coldWave.IsActive);
            _gauge.Show((float)coldWave.WarmthRatio);
            _countText.SetText("{0}번 남음", coldWave.ClicksLeft);
        }
    }
}
