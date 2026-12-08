using UnityEngine;
using UnityEngine.UI;

// HUD 출석 버튼으로 팝업을 열고 오늘 받을 보상이 있는지 표시한다.
public sealed class UI_AttendanceButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private GameObject _redDot;
    [SerializeField] private UI_AttendancePopup _popup;

    private readonly ClaimAttendanceUseCase _claimUseCase = new ClaimAttendanceUseCase();
    private AttendanceManager _attendance;

    private void Start()
    {
        // 출석 가능 상태가 바뀌면 HUD를 다시 그린다.
        _attendance = AttendanceManager.Instance;
        _attendance.OnAttendanceChanged += Refresh;
        _button.onClick.AddListener(_popup.Open);
        Refresh();
    }

    private void OnDestroy()
    {
        // 씬을 닫을 때 이벤트와 버튼 연결을 해제한다.
        if (_attendance != null)
        {
            _attendance.OnAttendanceChanged -= Refresh;
        }

        if (_popup != null)
        {
            _button.onClick.RemoveListener(_popup.Open);
        }
    }

    private void Refresh()
    {
        // 오늘 받을 수 있을 때만 빨간 점을 표시한다.
        _redDot.SetActive(_claimUseCase.CanExecute());
    }
}
