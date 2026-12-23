using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 공지 종류에 맞는 태그의 그림과 글자를 그린다. 목록의 한 줄과 상세 창이 함께 쓴다.
public sealed class UI_NoticeTag : MonoBehaviour
{
    [SerializeField] private Image _image;
    [SerializeField] private TMP_Text _label;
    [SerializeField] private Sprite _noticeSprite;
    [SerializeField] private Sprite _eventSprite;
    [SerializeField] private Sprite _updateSprite;

    public void Draw(NoticeType type)
    {
        // 종류에 따라 그림과 글자를 함께 바꾼다.
        (_image.sprite, _label.text) = type switch
        {
            NoticeType.Event => (_eventSprite, "이벤트"),
            NoticeType.Update => (_updateSprite, "업데이트"),
            _ => (_noticeSprite, "공지"),
        };
    }
}
