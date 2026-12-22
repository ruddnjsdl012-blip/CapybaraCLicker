using DG.Tweening;
using TMPro;
using UnityEngine;

namespace CitrusFarm
{
    // 농장에서 건물 한 종류가 서는 자리. 많이 지을수록 그림이 늘어난다.
    public class FarmPlot : MonoBehaviour
    {
        // 그림이 하나씩 늘어나는 건물 수.
        private static readonly int[] Thresholds = { 1, 10, 25, 50 };

        [SerializeField] private string _buildingId;

        // 앞에서부터 차례로 켜는 그림.
        [SerializeField] private Transform[] _visuals;
        [SerializeField] private GameObject _badge;
        [SerializeField] private TextMeshPro _countText;

        private Vector3[] _scales;

        public string BuildingId => _buildingId;

        private void Awake()
        {
            // 원래 크기를 기억해 둔다.
            _scales = new Vector3[_visuals.Length];
            for (int i = 0; i < _visuals.Length; i++)
            {
                _scales[i] = _visuals[i].localScale;
            }
        }

        public void Show(int count, bool isAnimated)
        {
            // 수에 맞는 만큼만 그림을 켜고, 새로 켜진 그림은 튀어나오게 한다.
            for (int i = 0; i < _visuals.Length; i++)
            {
                bool isVisible = i < Thresholds.Length && count >= Thresholds[i];
                bool isNew = isVisible && !_visuals[i].gameObject.activeSelf;
                _visuals[i].gameObject.SetActive(isVisible);
                _visuals[i].DOKill();
                _visuals[i].localScale = _scales[i];
                if (!isVisible || !isAnimated)
                {
                    continue;
                }

                if (isNew)
                {
                    _visuals[i].localScale = Vector3.zero;
                    _visuals[i].DOScale(_scales[i], 0.45f).SetEase(Ease.OutBack);
                }
                else
                {
                    _visuals[i].DOPunchScale(_scales[i] * 0.1f, 0.25f, 5, 0.5f);
                }
            }

            // 지은 수를 이름표에 적는다.
            _badge.SetActive(count > 0);
            _countText.SetText("{0}", count);
        }

        private void OnDestroy()
        {
            // 남은 Tween을 끊는다.
            foreach (Transform visual in _visuals)
            {
                visual.DOKill();
            }
        }
    }
}
