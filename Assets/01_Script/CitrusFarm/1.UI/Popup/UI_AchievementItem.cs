using CitrusFarm.Domain;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CitrusFarm
{
    // 업적 하나의 이름과 진행 정도를 보이는 항목.
    public class UI_AchievementItem : MonoBehaviour
    {
        [SerializeField] private Image _background;
        [SerializeField] private Sprite _doneSprite;
        [SerializeField] private Sprite _normalSprite;
        [SerializeField] private TMP_Text _nameText;
        [SerializeField] private TMP_Text _descriptionText;
        [SerializeField] private TMP_Text _bonusText;
        [SerializeField] private UI_Gauge _gauge;
        [SerializeField] private TMP_Text _progressText;

        private AchievementSpec _spec;

        public void Initialize(AchievementSpec spec)
        {
            // 바뀌지 않는 내용은 한 번만 적는다.
            _spec = spec;
            _nameText.text = spec.Name;
            _descriptionText.text = spec.Description;
            _bonusText.text = $"+{spec.Bonus * 100:0.#}%";
        }

        public void Refresh()
        {
            // 이뤘으면 가득 찬 막대로 보인다.
            bool isDone = AchievementManager.Instance.Book.IsDone(_spec);
            double value = isDone ? _spec.Goal : System.Math.Min(AchievementBook.GetValue(_spec, StatisticsManager.Instance), _spec.Goal);
            _background.sprite = isDone ? _doneSprite : _normalSprite;
            _gauge.Show((float)(value / _spec.Goal));
            _progressText.text = isDone ? "달성!" : $"{NumberFormatter.Format(value)} / {NumberFormatter.Format(_spec.Goal)}";
        }
    }
}
