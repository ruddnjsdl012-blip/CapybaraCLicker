using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

// 공지를 한 줄씩 보이고, 한 줄을 누르면 상세 창으로 넘긴다. 공지를 받지 못하면 안내 문구를 보인다.
public sealed class UI_NoticePopup : MonoBehaviour
{
    [SerializeField] private GameObject _noticeList;
    [SerializeField] private RectTransform _content;
    [SerializeField] private UI_NoticeItem _itemPrefab;
    [SerializeField] private GameObject _errorText;
    [SerializeField] private Button _closeButton;
    [SerializeField] private UI_NoticeDetailPopup _detailPopup;

    private bool _isLoading;

    private void Awake()
    {
        // 처음 꺼져 있으므로 첫 Open 때 닫기 버튼과 상세 창의 「목록으로」를 연결한다.
        _closeButton.onClick.AddListener(Close);
        _detailPopup.OnListClicked += Show;
    }

    private void OnDestroy()
    {
        // 씬을 닫을 때 연결을 해제한다.
        _closeButton.onClick.RemoveListener(Close);
        _detailPopup.OnListClicked -= Show;
    }

    public void Open()
    {
        // 창을 켜고 공지를 새로 받는다. 받는 동안에는 앞서 그린 목록을 그대로 둔다.
        Show();
        RefreshAsync().Forget();
    }

    private async UniTaskVoid RefreshAsync()
    {
        // 답을 기다리는 중에 다시 열면 먼저 보낸 요청의 답을 쓴다.
        if (_isLoading)
        {
            return;
        }

        _isLoading = true;
        IReadOnlyList<Notice> notices = await NoticeManager.Instance.LoadNoticesAsync();

        // 기다리는 사이 씬이 바뀌어 화면이 사라졌으면 더 하지 않는다.
        if (this == null)
        {
            return;
        }

        _isLoading = false;

        // 받지 못했으면 목록 대신 안내 문구를 보인다.
        _noticeList.SetActive(notices != null);
        _errorText.SetActive(notices == null);
        if (notices == null)
        {
            return;
        }

        // 앞서 그린 줄을 지우고 공지마다 한 줄씩 넣는다.
        foreach (Transform item in _content)
        {
            Destroy(item.gameObject);
        }

        foreach (Notice notice in notices)
        {
            Instantiate(_itemPrefab, _content).Init(notice, OpenDetail);
        }
    }

    private void OpenDetail(Notice notice)
    {
        // 목록을 숨기고 누른 공지의 상세 창을 연다.
        Close();
        _detailPopup.Open(notice);
    }

    private void Show()
    {
        // 창을 켠다.
        gameObject.SetActive(true);
    }

    private void Close()
    {
        // 창을 숨긴다.
        gameObject.SetActive(false);
    }
}
