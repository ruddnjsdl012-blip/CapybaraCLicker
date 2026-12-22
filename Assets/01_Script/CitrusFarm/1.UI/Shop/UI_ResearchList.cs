using System.Collections.Generic;
using CitrusFarm.Domain;
using UnityEngine;

namespace CitrusFarm
{
    // 연구 목록을 만들고, 할 수 있는 연구가 위로 오게 늘어놓는 화면.
    public class UI_ResearchList : MonoBehaviour
    {
        [SerializeField] private UI_ResearchItem _itemPrefab;
        [SerializeField] private Transform _content;
        [SerializeField] private FarmArtSO _art;

        private readonly List<UI_ResearchItem> _items = new List<UI_ResearchItem>();
        private readonly PurchaseResearchUseCase _purchase = new PurchaseResearchUseCase();
        private bool _isDirty;
        private bool _isOrderDirty;

        private void Awake()
        {
            // 서버의 연구 수만큼 항목을 만든다.
            foreach (ResearchSpec spec in ResearchManager.Instance.Book.Specs)
            {
                UI_ResearchItem item = Instantiate(_itemPrefab, _content);
                item.Initialize(spec, _art.GetResearch(spec), _purchase);
                _items.Add(item);
            }
        }

        private void OnEnable()
        {
            // 보이는 동안에만 값의 변화를 듣는다.
            CurrencyManager.Instance.OnChanged += HandleCurrencyChanged;
            BuildingManager.Instance.OnChanged += HandleBuildingChanged;
            ResearchManager.Instance.OnChanged += HandleResearchChanged;
            HandleResearchChanged();
        }

        private void OnDisable()
        {
            // 매니저가 먼저 사라졌으면 해제할 것이 없다.
            if (CurrencyManager.Instance != null)
            {
                CurrencyManager.Instance.OnChanged -= HandleCurrencyChanged;
            }

            if (BuildingManager.Instance != null)
            {
                BuildingManager.Instance.OnChanged -= HandleBuildingChanged;
            }

            if (ResearchManager.Instance != null)
            {
                ResearchManager.Instance.OnChanged -= HandleResearchChanged;
            }
        }

        private void LateUpdate()
        {
            // 연구나 건물이 바뀌었을 때만 순서를 다시 정한다.
            if (_isOrderDirty)
            {
                _isOrderDirty = false;
                SortItems();
            }

            if (!_isDirty)
            {
                return;
            }

            _isDirty = false;
            foreach (UI_ResearchItem item in _items)
            {
                item.Refresh();
            }
        }

        // 지금 살 수 있는 연구가 하나라도 있는지. 목록이 꺼져 있어도 쓴다.
        public bool HasAffordable()
        {
            // 값이 싼 순서라 앞에서부터 찾으면 금방 끝난다.
            IReadOnlyList<ResearchSpec> specs = ResearchManager.Instance.Book.Specs;
            for (int i = 0; i < specs.Count; i++)
            {
                if (_purchase.CanExecute(specs[i]))
                {
                    return true;
                }
            }

            return false;
        }

        private void SortItems()
        {
            // 할 수 있는 연구, 잠긴 연구, 마친 연구 순서로 차례를 매긴다.
            int next = 0;
            for (int rank = 0; rank < 3; rank++)
            {
                foreach (UI_ResearchItem item in _items)
                {
                    if (item.GetRank() == rank)
                    {
                        item.transform.SetSiblingIndex(next++);
                    }
                }
            }
        }

        private void HandleCurrencyChanged(CurrencyType type)
        {
            // 살 수 있는지가 바뀌었을 수 있다.
            _isDirty = true;
        }

        private void HandleBuildingChanged(IReadOnlyBuilding building)
        {
            // 새 연구가 열렸을 수 있다.
            HandleResearchChanged();
        }

        private void HandleResearchChanged()
        {
            // 순서와 내용을 모두 다시 정한다.
            _isOrderDirty = true;
            _isDirty = true;
        }
    }
}
