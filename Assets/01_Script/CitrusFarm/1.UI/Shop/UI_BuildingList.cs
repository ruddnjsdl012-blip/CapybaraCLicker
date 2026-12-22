using System.Collections.Generic;
using CitrusFarm.Domain;
using UnityEngine;
using UnityEngine.UI;

namespace CitrusFarm
{
    // 건물 목록을 만들고 한 번에 살 수를 고르는 화면.
    public class UI_BuildingList : MonoBehaviour
    {
        // 버튼마다 살 수. 마지막은 살 수 있는 만큼이다.
        private static readonly int[] Amounts = { 1, 10, PurchaseBuildingUseCase.Max };

        [SerializeField] private UI_BuildingItem _itemPrefab;
        [SerializeField] private Transform _content;
        [SerializeField] private FarmArtSO _art;

        [Header("한 번에 살 수")]
        [SerializeField] private Button[] _amountButtons;
        [SerializeField] private Image[] _amountImages;
        [SerializeField] private Sprite _selectedSprite;
        [SerializeField] private Sprite _normalSprite;

        private readonly List<UI_BuildingItem> _items = new List<UI_BuildingItem>();
        private bool _isDirty;

        private void Awake()
        {
            // 서버의 건물 수만큼 항목을 만든다.
            foreach (IReadOnlyBuilding building in BuildingManager.Instance.Buildings)
            {
                UI_BuildingItem item = Instantiate(_itemPrefab, _content);
                item.Initialize(building, _art.GetBuilding(building.Spec.Id));
                _items.Add(item);
            }

            // 수를 고르는 버튼을 연결한다.
            for (int i = 0; i < _amountButtons.Length; i++)
            {
                int index = i;
                _amountButtons[i].onClick.AddListener(() => SelectAmount(index));
            }

            SelectAmount(0);
        }

        private void OnEnable()
        {
            // 보이는 동안에만 값의 변화를 듣는다.
            CurrencyManager.Instance.OnChanged += HandleCurrencyChanged;
            ProductionManager.Instance.OnRatesChanged += MarkDirty;
            _isDirty = true;
        }

        private void OnDisable()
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
        }

        private void LateUpdate()
        {
            // 한 프레임에 여러 번 바뀌어도 한 번만 고친다.
            if (!_isDirty)
            {
                return;
            }

            // 앞 건물을 하나라도 지었거나 살 만큼 모아 본 건물부터 이름을 보인다.
            _isDirty = false;
            bool isPreviousBuilt = true;
            foreach (UI_BuildingItem item in _items)
            {
                IReadOnlyBuilding building = item.Building;
                bool isRevealed = isPreviousBuilt || building.Count > 0 || StatisticsManager.Instance.LifetimeEarned >= building.Spec.BaseCost;
                item.Refresh(isRevealed);
                isPreviousBuilt = building.Count > 0;
            }
        }

        private void SelectAmount(int index)
        {
            // 고른 버튼의 색을 바꾸고 모든 항목에 알린다.
            for (int i = 0; i < _amountImages.Length; i++)
            {
                _amountImages[i].sprite = i == index ? _selectedSprite : _normalSprite;
            }

            foreach (UI_BuildingItem item in _items)
            {
                item.SetRequestedAmount(Amounts[index]);
            }

            _isDirty = true;
        }

        private void HandleCurrencyChanged(CurrencyType type)
        {
            // 살 수 있는지가 바뀌었을 수 있다.
            MarkDirty();
        }

        private void MarkDirty()
        {
            // 이번 프레임의 끝에 고치게 한다.
            _isDirty = true;
        }
    }
}
