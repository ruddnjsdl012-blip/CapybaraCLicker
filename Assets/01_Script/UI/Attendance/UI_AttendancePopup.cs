using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 출석 팝업의 보상과 수령 상태를 그리고 버튼을 연결한다.
public sealed class UI_AttendancePopup : MonoBehaviour
{
    [Serializable]
    private struct Slot
    {
        [SerializeField] private TMP_Text _day;
        [SerializeField] private Image _coin;
        [SerializeField] private GameObject _check;
        [SerializeField] private GameObject _doneCover;
        [SerializeField] private GameObject _highlight;
        [SerializeField] private GameObject _ready;

        public void DrawReward(int day, Currency reward, Sprite gold, Sprite gem)
        {
            // 일차와 보상은 연결된 Day·Amount 글 영역에 함께 표시한다.
            bool isGold = reward.Type == CurrencyType.Gold;
            string amount = reward.Amount.ToFormattedString();
            _day.text = $"{day}일차\n+{amount} {(isGold ? "골드" : "젬")}";
            _coin.sprite = isGold ? gold : gem;
            Color color = _coin.color;
            color.a = 1f;
            _coin.color = color;
        }

        public void DrawState(bool done, bool ready)
        {
            // 수령과 대기 사이의 세 가지 상태를 표시한다.
            _check.SetActive(done);
            _doneCover.SetActive(done);
            _highlight.SetActive(ready);
            _ready.SetActive(ready);
        }
    }

    [SerializeField] private Slot[] _slots;
    [SerializeField] private Button _claimButton;
    [SerializeField] private Button _closeButton;
    [SerializeField] private TMP_Text _messageText;
    [SerializeField] private Sprite _goldIcon;
    [SerializeField] private Sprite _gemIcon;
    [SerializeField] private GameObject[] _effects;

    private readonly ClaimAttendanceUseCase _claimUseCase = new ClaimAttendanceUseCase();
    private AttendanceManager _attendance;

    private void Start()
    {
        // 이번 출석에서 사용하지 않는 프리팹 연출을 끈다.
        foreach (GameObject effect in _effects)
        {
            effect.SetActive(false);
        }

        // 시작할 때 보상과 현재 상태를 한 번 그린다.
        _attendance = AttendanceManager.Instance;
        _attendance.OnAttendanceChanged += Refresh;
        _claimButton.onClick.AddListener(_claimUseCase.Execute);
        _closeButton.onClick.AddListener(Close);
        Refresh();
    }

    private void OnDestroy()
    {
        // 씬 전환 중에도 유효한 구독만 해제한다.
        if (_attendance != null)
        {
            _attendance.OnAttendanceChanged -= Refresh;
        }

        _claimButton.onClick.RemoveListener(_claimUseCase.Execute);
        _closeButton.onClick.RemoveListener(Close);
    }

    public void Open()
    {
        // 창을 여는 시점의 날짜를 다시 확인한다.
        gameObject.SetActive(true);
        AttendanceManager attendance = AttendanceManager.Instance;
        attendance.RefreshToday();
        if (_attendance != null)
        {
            Refresh();
        }
    }

    private void Close()
    {
        // 수령 상태는 남겨 두고 창을 숨긴다.
        gameObject.SetActive(false);
    }

    private void Refresh()
    {
        // 열린 창을 현재 보상, 날짜의 칸, 메시지, 버튼 상태로 맞춘다.
        if (!isActiveAndEnabled)
        {
            return;
        }

        // 칸마다 현재 보상(서버 표 또는 에셋)과 수령 상태를 함께 그린다.
        (int checkedCount, int? claimDay) = _attendance.GetDisplayState();
        for (int i = 0; i < _slots.Length; i++)
        {
            _slots[i].DrawReward(i + 1, _attendance.GetReward(i + 1), _goldIcon, _gemIcon);
            _slots[i].DrawState(i < checkedCount, i + 1 == claimDay);
        }

        // 받을 수 있는지로 수령 버튼을 켜고 끄며 문구를 맞춘다.
        _claimButton.interactable = _claimUseCase.CanExecute();
        _messageText.text = _claimButton.interactable
            ? "오늘 출석 보상을 받으세요."
            : "오늘 보상을 받았어요. 내일 또 오세요!";
    }
}
