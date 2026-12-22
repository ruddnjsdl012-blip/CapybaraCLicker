using CitrusFarm.Domain;
using UnityEngine;
using UnityEngine.UI;

namespace CitrusFarm
{
    // 팝업을 여는 버튼과, 할 일이 있다고 알리는 빨간 점을 맡는 메뉴.
    public class UI_SideMenu : MonoBehaviour
    {
        private const float RefreshSeconds = 0.5f;

        [Header("버튼")]
        [SerializeField] private Button _attendanceButton;
        [SerializeField] private Button _rouletteButton;
        [SerializeField] private Button _achievementButton;
        [SerializeField] private Button _noticeButton;
        [SerializeField] private Button _rebirthButton;
        [SerializeField] private Button _settingsButton;

        [Header("빨간 점")]
        [SerializeField] private GameObject _attendanceDot;
        [SerializeField] private GameObject _rouletteDot;
        [SerializeField] private GameObject _noticeDot;

        [Header("팝업")]
        [SerializeField] private UI_AttendancePopup _attendancePopup;
        [SerializeField] private UI_RoulettePopup _roulettePopup;
        [SerializeField] private UI_AchievementPopup _achievementPopup;
        [SerializeField] private UI_NoticePopup _noticePopup;
        [SerializeField] private UI_RebirthPopup _rebirthPopup;
        [SerializeField] private UI_SettingsPopup _settingsPopup;

        private float _elapsed = RefreshSeconds;

        private void Awake()
        {
            // 버튼마다 자기 팝업을 연다.
            _attendanceButton.onClick.AddListener(_attendancePopup.Open);
            _rouletteButton.onClick.AddListener(_roulettePopup.Open);
            _achievementButton.onClick.AddListener(_achievementPopup.Open);
            _noticeButton.onClick.AddListener(_noticePopup.Open);
            _rebirthButton.onClick.AddListener(_rebirthPopup.Open);
            _settingsButton.onClick.AddListener(_settingsPopup.Open);
        }

        private void Update()
        {
            // 점은 늦게 바뀌어도 되므로 가끔만 확인한다.
            _elapsed += Time.unscaledDeltaTime;
            if (_elapsed < RefreshSeconds)
            {
                return;
            }

            _elapsed = 0f;
            _attendanceDot.SetActive(DailyManager.Instance.CanClaimAttendance);
            _rouletteDot.SetActive(DailyManager.Instance.CanSpin);
            _noticeDot.SetActive(_noticePopup.HasUnread());

            // 환생은 왕국을 선포한 뒤에만 보인다.
            _rebirthButton.gameObject.SetActive(StoryManager.Instance.Current == Chapter.Kingdom);
        }
    }
}
