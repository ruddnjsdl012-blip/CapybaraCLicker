using System.Collections.Generic;
using CitrusFarm.Domain;
using TMPro;
using UnityEngine;

namespace CitrusFarm
{
    // 업적 목록과 모은 보너스를 보이는 팝업.
    public class UI_AchievementPopup : UI_Popup
    {
        [Header("업적")]
        [SerializeField] private UI_AchievementItem _itemPrefab;
        [SerializeField] private Transform _content;
        [SerializeField] private TMP_Text _summaryText;

        private readonly List<UI_AchievementItem> _items = new List<UI_AchievementItem>();

        protected override void OnAwake()
        {
            // 서버의 업적 수만큼 항목을 만든다.
            foreach (AchievementSpec spec in AchievementManager.Instance.Book.Specs)
            {
                UI_AchievementItem item = Instantiate(_itemPrefab, _content);
                item.Initialize(spec);
                _items.Add(item);
            }
        }

        protected override void OnOpened()
        {
            // 열 때마다 진행 정도를 새로 고친다.
            foreach (UI_AchievementItem item in _items)
            {
                item.Refresh();
            }

            AchievementBook book = AchievementManager.Instance.Book;
            _summaryText.text = $"{book.DoneIds.Count} / {book.Specs.Count}개 달성   모든 생산 +{book.TotalBonus * 100:0.#}%";
        }
    }
}
