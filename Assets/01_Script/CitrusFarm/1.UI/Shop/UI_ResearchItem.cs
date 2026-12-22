using CitrusFarm.Domain;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CitrusFarm
{
    // 연구 하나의 이름, 효과, 비용을 보이고 마치는 항목.
    public class UI_ResearchItem : MonoBehaviour
    {
        [SerializeField] private Button _button;
        [SerializeField] private Image _background;
        [SerializeField] private Sprite _affordableSprite;
        [SerializeField] private Sprite _normalSprite;
        [SerializeField] private Sprite _doneSprite;
        [SerializeField] private Image _icon;
        [SerializeField] private TMP_Text _nameText;
        [SerializeField] private TMP_Text _descriptionText;
        [SerializeField] private GameObject _costRoot;
        [SerializeField] private UI_NumberText _costText;
        [SerializeField] private GameObject _lockRoot;
        [SerializeField] private TMP_Text _lockText;
        [SerializeField] private GameObject _doneRoot;

        private ResearchSpec _spec;
        private PurchaseResearchUseCase _purchase;

        private void Awake()
        {
            // 항목 전체가 연구하는 버튼이다.
            _button.onClick.AddListener(Purchase);
        }

        public void Initialize(ResearchSpec spec, Sprite icon, PurchaseResearchUseCase purchase)
        {
            // 바뀌지 않는 내용은 한 번만 적는다.
            _spec = spec;
            _purchase = purchase;
            _icon.sprite = icon;
            _nameText.text = spec.Name;
            _descriptionText.text = spec.Description;
            _costText.Show(spec.Cost.Amount);
            if (spec.RequiredCount > 0)
            {
                _lockText.text = $"{BuildingManager.Instance.Get(spec.TargetId).Spec.Name} {spec.RequiredCount}";
            }
        }

        // 목록에서의 차례. 0은 할 수 있음, 1은 잠김, 2는 마침이다.
        public int GetRank()
        {
            // 마친 연구가 가장 아래로 간다.
            if (ResearchManager.Instance.Book.IsDone(_spec))
            {
                return 2;
            }

            return ResearchManager.Instance.IsUnlocked(_spec) ? 0 : 1;
        }

        public void Refresh()
        {
            // 상태에 맞는 표시만 켠다.
            int rank = GetRank();
            bool canPurchase = _purchase.CanExecute(_spec);
            _costRoot.SetActive(rank == 0);
            _lockRoot.SetActive(rank == 1);
            _doneRoot.SetActive(rank == 2);
            _button.interactable = canPurchase;
            _background.sprite = rank == 2 ? _doneSprite : canPurchase ? _affordableSprite : _normalSprite;
        }

        private void Purchase()
        {
            // 비용이 모자라면 소리로 알린다.
            AudioManager.Instance.Play(_purchase.Execute(_spec) ? SoundId.Research : SoundId.Error);
        }
    }
}
