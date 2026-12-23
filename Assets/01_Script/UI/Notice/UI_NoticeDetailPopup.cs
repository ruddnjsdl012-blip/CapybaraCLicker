using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 공지 하나의 태그, 제목, 내용을 보이고 목록으로·닫기 버튼을 연결한다.
public sealed class UI_NoticeDetailPopup : MonoBehaviour
{
    [SerializeField] private UI_NoticeTag _tag;
    [SerializeField] private TMP_Text _subjectText;
    [SerializeField] private TMP_Text _bodyText;
    [SerializeField] private ScrollRect _bodyScroll;
    [SerializeField] private Button _listButton;
    [SerializeField] private Button _closeButton;

    // 「목록으로」를 눌렀을 때 호출되는 이벤트.
    public event Action OnListClicked;

    private void Awake()
    {
        // 처음 꺼져 있으므로 첫 Open 때 버튼을 연결한다.
        _listButton.onClick.AddListener(BackToList);
        _closeButton.onClick.AddListener(Close);
    }

    private void OnDestroy()
    {
        // 씬을 닫을 때 버튼 연결을 해제한다.
        _listButton.onClick.RemoveListener(BackToList);
        _closeButton.onClick.RemoveListener(Close);
    }

    public void Open(Notice notice)
    {
        // 창을 켜고 공지의 값을 그린다.
        gameObject.SetActive(true);
        _tag.Draw(notice.Type);
        _subjectText.text = notice.Title;
        _bodyText.text = notice.Description;

        // 앞서 본 공지에서 내린 스크롤을 맨 위로 돌려놓는다.
        _bodyScroll.content.anchoredPosition = Vector2.zero;
    }

    private void BackToList()
    {
        // 창을 숨기고 목록을 다시 보이라고 알린다.
        Close();
        OnListClicked?.Invoke();
    }

    private void Close()
    {
        // 창을 숨긴다.
        gameObject.SetActive(false);
    }
}
