using UnityEngine;
using UnityEngine.UI;

namespace CitrusFarm
{
    // 건물 탭과 연구 탭을 바꾸고, 살 수 있는 연구가 있으면 빨간 점을 보이는 상점.
    public class UI_Shop : MonoBehaviour
    {
        [SerializeField] private Button _buildingTab;
        [SerializeField] private Button _researchTab;
        [SerializeField] private Image _buildingTabImage;
        [SerializeField] private Image _researchTabImage;
        [SerializeField] private Sprite _selectedSprite;
        [SerializeField] private Sprite _normalSprite;
        [SerializeField] private UI_BuildingList _buildingList;
        [SerializeField] private UI_ResearchList _researchList;
        [SerializeField] private GameObject _researchDot;

        private void Awake()
        {
            // 탭을 누르면 그 목록만 보인다.
            _buildingTab.onClick.AddListener(() => ShowTab(false));
            _researchTab.onClick.AddListener(() => ShowTab(true));
        }

        private void Start()
        {
            // 건물 탭부터 보인다.
            ShowTab(false);
        }

        private void Update()
        {
            // 연구 목록이 닫혀 있어도 살 수 있는 것이 생기면 알린다.
            bool hasAffordable = !_researchList.gameObject.activeSelf && _researchList.HasAffordable();
            if (_researchDot.activeSelf != hasAffordable)
            {
                _researchDot.SetActive(hasAffordable);
            }
        }

        private void ShowTab(bool isResearch)
        {
            // 고른 탭의 색과 목록을 바꾼다.
            _buildingList.gameObject.SetActive(!isResearch);
            _researchList.gameObject.SetActive(isResearch);
            _buildingTabImage.sprite = isResearch ? _normalSprite : _selectedSprite;
            _researchTabImage.sprite = isResearch ? _selectedSprite : _normalSprite;
        }
    }
}
