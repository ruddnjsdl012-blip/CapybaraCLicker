using System;
using CitrusFarm.Domain;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CitrusFarm
{
    // 공지 목록의 한 줄.
    public class UI_NoticeItem : MonoBehaviour
    {
        [SerializeField] private Button _button;
        [SerializeField] private Image _background;
        [SerializeField] private Sprite _selectedSprite;
        [SerializeField] private Sprite _normalSprite;
        [SerializeField] private TMP_Text _typeText;
        [SerializeField] private TMP_Text _titleText;
        [SerializeField] private TMP_Text _dateText;

        public Notice Notice { get; private set; }

        public void Initialize(Notice notice, Action<UI_NoticeItem> onSelected)
        {
            // 내용을 적고, 누르면 자신을 알린다.
            Notice = notice;
            _typeText.text = GetTypeName(notice.Type);
            _titleText.text = notice.Title;
            _dateText.text = notice.Date;
            _button.onClick.AddListener(() => onSelected(this));
        }

        public void SetSelected(bool isSelected)
        {
            // 고른 줄만 색을 바꾼다.
            _background.sprite = isSelected ? _selectedSprite : _normalSprite;
        }

        public static string GetTypeName(NoticeType type)
        {
            // 종류를 읽기 쉬운 말로 바꾼다.
            switch (type)
            {
                case NoticeType.Event:
                    return "이벤트";
                case NoticeType.Update:
                    return "업데이트";
                default:
                    return "공지";
            }
        }
    }
}
