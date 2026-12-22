using CitrusFarm.Domain;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CitrusFarm
{
    // 출석판의 하루 칸.
    public class UI_AttendanceSlot : MonoBehaviour
    {
        [SerializeField] private Image _background;
        [SerializeField] private Sprite _normalSprite;
        [SerializeField] private Sprite _todaySprite;
        [SerializeField] private Sprite _stampedSprite;
        [SerializeField] private TMP_Text _dayText;
        [SerializeField] private Image _icon;
        [SerializeField] private TMP_Text _rewardText;
        [SerializeField] private Transform _stamp;

        public void Initialize(int day, DailyReward reward, Sprite icon)
        {
            // 며칠째인지와 보상을 적는다.
            _dayText.SetText("{0}일", day);
            _icon.sprite = icon;
            _rewardText.text = reward.Label;
        }

        public void Show(bool isStamped, bool isToday)
        {
            // 받은 칸, 오늘 받을 칸, 남은 칸을 다른 색으로 보인다.
            _background.sprite = isStamped ? _stampedSprite : isToday ? _todaySprite : _normalSprite;
            _stamp.gameObject.SetActive(isStamped);
        }

        public void PlayStamp()
        {
            // 도장이 크게 나타났다 찍힌다.
            _stamp.DOKill();
            _stamp.localScale = Vector3.one * 2.2f;
            _stamp.DOScale(1f, 0.3f).SetEase(Ease.InBack).SetUpdate(true);
        }

        private void OnDestroy()
        {
            // 남은 Tween을 끊는다.
            _stamp.DOKill();
        }
    }
}
