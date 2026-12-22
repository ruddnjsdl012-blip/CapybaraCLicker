using UnityEngine;

namespace CitrusFarm
{
    // 비율만큼 가로로 차오르는 막대. 9-slice 그림의 둥근 모서리가 찌그러지지 않게 너비를 바꾼다.
    public class UI_Gauge : MonoBehaviour
    {
        // 이보다 짧으면 둥근 모서리가 겹쳐 보여 숨긴다.
        private const float MinimumRatio = 0.02f;

        [SerializeField] private RectTransform _fill;

        private float _ratio = -1f;

        public void Show(float ratio)
        {
            // 눈에 띄지 않는 변화는 넘겨 캔버스를 다시 그리지 않는다.
            ratio = Mathf.Clamp01(ratio);
            if (Mathf.Abs(ratio - _ratio) < 0.002f && ratio > 0f && ratio < 1f)
            {
                return;
            }

            // 오른쪽 앵커를 옮겨 채운다.
            _ratio = ratio;
            _fill.gameObject.SetActive(ratio > 0f);
            _fill.anchorMax = new Vector2(Mathf.Max(MinimumRatio, ratio), _fill.anchorMax.y);
        }
    }
}
