using CitrusFarm.Domain;
using UnityEngine;

namespace CitrusFarm
{
    // 가진 귤과 초당 생산, 황금 씨앗을 보여 주는 화면.
    public class UI_CurrencyHud : MonoBehaviour
    {
        [SerializeField] private UI_NumberText _tangerineText;
        [SerializeField] private UI_NumberText _perSecondText;
        [SerializeField] private GameObject _seedRoot;
        [SerializeField] private UI_NumberText _seedText;

        private bool _isDirty = true;

        private void Start()
        {
            // 값이 바뀌면 다음 LateUpdate에서 한 번만 고친다.
            CurrencyManager.Instance.OnChanged += HandleCurrencyChanged;
            ProductionManager.Instance.OnRatesChanged += MarkDirty;
            FeverManager.Instance.OnChanged += MarkDirty;
        }

        private void OnDestroy()
        {
            // 매니저가 먼저 사라졌으면 해제할 것이 없다.
            if (CurrencyManager.Instance != null)
            {
                CurrencyManager.Instance.OnChanged -= HandleCurrencyChanged;
            }

            if (ProductionManager.Instance != null)
            {
                ProductionManager.Instance.OnRatesChanged -= MarkDirty;
            }

            if (FeverManager.Instance != null)
            {
                FeverManager.Instance.OnChanged -= MarkDirty;
            }
        }

        private void LateUpdate()
        {
            // 한 프레임에 여러 번 바뀌어도 화면은 한 번만 고친다.
            if (!_isDirty)
            {
                return;
            }

            _isDirty = false;
            double seeds = CurrencyManager.Instance.Get(CurrencyType.GoldenSeed).Amount;
            _tangerineText.Show(CurrencyManager.Instance.Get(CurrencyType.Tangerine).Amount);
            _perSecondText.Show(ProductionManager.Instance.CurrentPerSecond);

            // 씨앗은 처음 얻은 뒤부터 보인다.
            _seedRoot.SetActive(seeds > 0);
            _seedText.Show(seeds);
        }

        private void HandleCurrencyChanged(CurrencyType type)
        {
            // 어떤 재화든 함께 고친다.
            MarkDirty();
        }

        private void MarkDirty()
        {
            // 이번 프레임의 끝에 고치게 한다.
            _isDirty = true;
        }
    }
}
