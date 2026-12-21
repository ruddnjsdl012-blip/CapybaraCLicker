using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 룰렛 창의 휠 칸 숫자와 남은 횟수, 돌리기 버튼, 안내 문구를 그리고 닫기 버튼을 연결한다.
public sealed class UI_RoulettePopup : MonoBehaviour
{
    [SerializeField] private RectTransform _wheel;          // Wheel
    [SerializeField] private TMP_Text[] _amountTexts;       // Amount0~5 순서
    [SerializeField] private TMP_Text _remainingText;       // RemainingText
    [SerializeField] private TMP_Text _messageText;         // MessageText
    [SerializeField] private Button _spinButton;            // SpinButton
    [SerializeField] private Button _closeButton;           // CloseButton

    // CloseButton에 Close를 연결한다. 처음 꺼져 있으므로 첫 Open 때 불린다.
    private void Awake()
    {
        // 닫기 버튼에만 창 닫기를 연결한다.
        _closeButton.onClick.AddListener(Close);
    }

    // CloseButton 연결을 해제한다.
    private void OnDestroy()
    {
        // 씬을 닫을 때 닫기 버튼 연결을 해제한다.
        _closeButton.onClick.RemoveListener(Close);
    }

    // 창을 켜고, 휠을 기본 각도로 돌려놓고, 칸 숫자·남은 횟수·SpinButton·문구를 그린다.
    public void Open()
    {
        // 창을 켜고 휠을 기본 각도로 돌려놓는다.
        gameObject.SetActive(true);
        _wheel.localRotation = Quaternion.identity;

        // 칸마다 데이터의 수량을 쓰고, 빈 칸은 숫자를 비운다.
        RouletteManager roulette = RouletteManager.Instance;
        IReadOnlyList<RouletteSlot> slots = roulette.GetSlots();
        for (int i = 0; i < _amountTexts.Length; i++)
        {
            _amountTexts[i].text = slots[i].IsEmpty ? string.Empty : slots[i].Amount.ToFormattedString();
        }

        // 남은 횟수를 쓰고, 돌릴 수 있을 때만 돌리기 버튼을 켜며 안내 문구를 맞춘다.
        _remainingText.text = $"남은 횟수: {roulette.GetRemaining()}/{RouletteSpins.SpinsPerDay}";
        _spinButton.interactable = roulette.GetStatus() == RouletteStatus.Spinnable;
        _messageText.text = _spinButton.interactable ? string.Empty : "내일 다시 돌릴 수 있어요";
    }

    // 창을 끈다.
    private void Close()
    {
        // 창을 숨긴다.
        gameObject.SetActive(false);
    }
}
