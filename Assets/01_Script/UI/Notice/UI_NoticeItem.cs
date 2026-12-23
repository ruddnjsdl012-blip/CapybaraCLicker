using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 공지 목록의 한 줄에 태그, 제목, 내용을 그리고 누르면 알린다.
public sealed class UI_NoticeItem : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private UI_NoticeTag _tag;
    [SerializeField] private TMP_Text _titleText;
    [SerializeField] private TMP_Text _descriptionText;

    // 줄을 만든 뒤 한 번 부른다.
    public void Init(Notice notice, Action<Notice> onClicked)
    {
        // 공지의 값을 그린다.
        _tag.Draw(notice.Type);
        _titleText.text = notice.Title;
        _descriptionText.text = notice.Description;

        // 누르면 어떤 공지인지 함께 알린다.
        _button.onClick.AddListener(() => onClicked(notice));
    }
}
