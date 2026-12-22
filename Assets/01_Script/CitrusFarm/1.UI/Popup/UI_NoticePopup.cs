using System.Collections.Generic;
using CitrusFarm.Domain;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;

namespace CitrusFarm
{
    // 공지 목록과 고른 공지의 내용을 함께 보이는 팝업.
    public class UI_NoticePopup : UI_Popup
    {
        private const string LastReadKey = "CitrusFarm.LastReadNotice";

        [Header("공지")]
        [SerializeField] private UI_NoticeItem _itemPrefab;
        [SerializeField] private Transform _content;
        [SerializeField] private TMP_Text _detailTitleText;
        [SerializeField] private TMP_Text _detailDateText;
        [SerializeField] private TMP_Text _detailBodyText;

        private readonly List<UI_NoticeItem> _items = new List<UI_NoticeItem>();

        // 마지막으로 읽은 것보다 새 공지가 있는지. 팝업이 닫혀 있어도 쓴다.
        public bool HasUnread()
        {
            // 번호가 클수록 새 공지다.
            return GetNewestId() > PlayerPrefs.GetInt(LastReadKey, 0);
        }

        protected override void OnOpened()
        {
            // 처음에 공지를 못 받았으면 다시 받는다.
            if (FarmSession.Instance.Notices.Count == 0)
            {
                ReloadAsync().Forget();
                return;
            }

            ShowList();
        }

        private async UniTaskVoid ReloadAsync()
        {
            // 받는 동안과 실패했을 때 할 말을 보여 준다.
            ShowMessage("공지를 불러오고 있어요.");
            bool isLoaded = await FarmSession.Instance.ReloadNoticesAsync(destroyCancellationToken);
            if (!isLoaded)
            {
                ShowMessage("공지를 불러오지 못했어요. 잠시 뒤 다시 열어 주세요.");
            }
            else if (FarmSession.Instance.Notices.Count == 0)
            {
                ShowMessage("아직 공지가 없어요.");
            }
            else
            {
                ShowList();
            }
        }

        private void ShowList()
        {
            // 목록은 처음 열 때 한 번만 만든다.
            if (_items.Count == 0)
            {
                foreach (Notice notice in FarmSession.Instance.Notices)
                {
                    UI_NoticeItem item = Instantiate(_itemPrefab, _content);
                    item.Initialize(notice, Select);
                    _items.Add(item);
                }
            }

            // 가장 새 공지를 펴고 읽은 것으로 기억한다.
            Select(_items[0]);
            PlayerPrefs.SetInt(LastReadKey, (int)GetNewestId());
        }

        private void Select(UI_NoticeItem selected)
        {
            // 고른 줄의 색을 바꾸고 내용을 편다.
            foreach (UI_NoticeItem item in _items)
            {
                item.SetSelected(item == selected);
            }

            _detailTitleText.text = selected.Notice.Title;
            _detailDateText.text = $"{UI_NoticeItem.GetTypeName(selected.Notice.Type)} · {selected.Notice.Date}";
            _detailBodyText.text = selected.Notice.Body;
        }

        private void ShowMessage(string message)
        {
            // 제목 자리는 비우고 본문 자리에 적는다.
            _detailTitleText.text = string.Empty;
            _detailDateText.text = string.Empty;
            _detailBodyText.text = message;
        }

        private static long GetNewestId()
        {
            // 가장 큰 번호를 찾는다.
            long newest = 0;
            IReadOnlyList<Notice> notices = FarmSession.Instance.Notices;
            for (int i = 0; i < notices.Count; i++)
            {
                newest = System.Math.Max(newest, notices[i].Id);
            }

            return newest;
        }
    }
}
