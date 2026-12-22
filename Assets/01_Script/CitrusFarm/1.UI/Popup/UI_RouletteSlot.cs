using CitrusFarm.Domain;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CitrusFarm
{
    // 룰렛 판의 한 칸에 보상 그림과 이름을 보이는 클래스.
    public class UI_RouletteSlot : MonoBehaviour
    {
        [SerializeField] private Image _icon;
        [SerializeField] private TMP_Text _labelText;

        public void Initialize(DailyReward reward, Sprite icon)
        {
            // 서버의 보상을 그대로 적는다.
            _icon.sprite = icon;
            _labelText.text = reward.Label;
        }
    }
}
