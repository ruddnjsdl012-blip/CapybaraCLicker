using CitrusFarm.Domain;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CitrusFarm
{
    // 건물 하나의 이름, 수, 생산, 비용을 보이고 사는 항목.
    public class UI_BuildingItem : MonoBehaviour
    {
        private static readonly Color HiddenColor = new Color(0.2f, 0.15f, 0.12f, 0.55f);

        [SerializeField] private Button _button;
        [SerializeField] private Image _background;
        [SerializeField] private Sprite _affordableSprite;
        [SerializeField] private Sprite _normalSprite;
        [SerializeField] private Image _icon;
        [SerializeField] private TMP_Text _nameText;
        [SerializeField] private TMP_Text _descriptionText;
        [SerializeField] private UI_NumberText _productionText;
        [SerializeField] private UI_NumberText _costText;
        [SerializeField] private TMP_Text _amountText;
        [SerializeField] private TMP_Text _countText;

        private readonly PurchaseBuildingUseCase _purchase = new PurchaseBuildingUseCase();
        private int _requestedAmount = 1;
        private int _shownAmount = -1;
        private int _shownCount = -1;
        private bool? _isRevealed;

        public IReadOnlyBuilding Building { get; private set; }

        private void Awake()
        {
            // 항목 전체가 사는 버튼이다.
            _button.onClick.AddListener(Purchase);
        }

        public void Initialize(IReadOnlyBuilding building, Sprite icon)
        {
            // 맡을 건물과 그림을 받는다.
            Building = building;
            _icon.sprite = icon;
        }

        public void SetRequestedAmount(int amount)
        {
            // 다음에 고칠 때 새 수로 비용을 계산한다.
            _requestedAmount = amount;
        }

        public void Refresh(bool isRevealed)
        {
            // 아직 모르는 건물은 그림자와 물음표로 보인다.
            if (_isRevealed != isRevealed)
            {
                _isRevealed = isRevealed;
                _icon.color = isRevealed ? Color.white : HiddenColor;
                _nameText.text = isRevealed ? Building.Spec.Name : "???";
                _descriptionText.text = isRevealed ? Building.Spec.Description : "귤을 더 모으면 알 수 있어요.";
                _productionText.gameObject.SetActive(isRevealed);
            }

            // 살 수와 비용, 한 채의 생산을 고친다.
            int amount = _purchase.ResolveAmount(Building, _requestedAmount);
            _costText.Show(Building.GetCost(amount).Amount);
            _productionText.Show(ProductionManager.Instance.Rates.GetPerBuilding(Building.Spec.Id));
            if (_shownAmount != amount)
            {
                _shownAmount = amount;
                _amountText.SetText("×{0}", amount);
            }

            if (_shownCount != Building.Count)
            {
                _shownCount = Building.Count;
                _countText.SetText("{0}", Building.Count);
            }

            // 살 수 있으면 밝은 카드로 바꾼다.
            bool canPurchase = isRevealed && _purchase.CanExecute(Building, amount);
            if (_button.interactable != canPurchase || _background.sprite == null)
            {
                _button.interactable = canPurchase;
                _background.sprite = canPurchase ? _affordableSprite : _normalSprite;
            }
        }

        private void Purchase()
        {
            // 누른 순간의 잔액으로 다시 계산해 산다.
            if (!_purchase.Execute(Building, _purchase.ResolveAmount(Building, _requestedAmount)))
            {
                AudioManager.Instance.Play(SoundId.Error);
                return;
            }

            // 샀으면 아이콘을 튕기고 소리를 낸다.
            AudioManager.Instance.Play(SoundId.Build, 0.06f, 0.8f);
            _icon.transform.DOKill();
            _icon.transform.localScale = Vector3.one;
            _icon.transform.DOPunchScale(Vector3.one * 0.25f, 0.25f, 6, 0.6f);
        }

        private void OnDestroy()
        {
            // 남은 Tween을 끊는다.
            _icon.transform.DOKill();
        }
    }
}
