using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CitrusFarm
{
    // 음량을 바꾸고, 바로 저장하거나 로그아웃하는 팝업.
    public class UI_SettingsPopup : UI_Popup
    {
        [Header("설정")]
        [SerializeField] private Slider _musicSlider;
        [SerializeField] private Slider _soundSlider;
        [SerializeField] private TMP_Text _accountText;
        [SerializeField] private Button _saveButton;
        [SerializeField] private TMP_Text _saveText;
        [SerializeField] private Button _logOutButton;
        [SerializeField] private UI_MessagePopup _messagePopup;
        [SerializeField] private UI_SceneFader _fader;

        protected override void OnAwake()
        {
            // 지금 음량으로 맞춘 뒤 연결해 여는 순간 소리가 나지 않게 한다.
            _musicSlider.value = AudioManager.Instance.MusicVolume;
            _soundSlider.value = AudioManager.Instance.SoundVolume;
            _musicSlider.onValueChanged.AddListener(AudioManager.Instance.SetMusicVolume);
            _soundSlider.onValueChanged.AddListener(AudioManager.Instance.SetSoundVolume);
            _saveButton.onClick.AddListener(() => SaveAsync().Forget());
            _logOutButton.onClick.AddListener(() => LogOutAsync().Forget());
        }

        protected override void OnOpened()
        {
            // 로그인한 계정을 보인다.
            _accountText.text = FarmSession.Instance.Email;
            _saveText.text = "지금 저장";
        }

        private async UniTask<bool> SaveAsync()
        {
            // 저장하는 동안 버튼을 막고 결과를 버튼에 적는다.
            _saveButton.interactable = false;
            _logOutButton.interactable = false;
            _saveText.text = "저장하는 중";
            bool isSaved = await SaveManager.Instance.SaveAsync();
            _saveButton.interactable = true;
            _logOutButton.interactable = true;
            _saveText.text = isSaved ? "저장했어요" : "저장하지 못했어요";
            return isSaved;
        }

        private async UniTaskVoid LogOutAsync()
        {
            // 저장에 성공했을 때만 바로 나간다.
            if (await SaveAsync())
            {
                await new LeaveFarmUseCase().ExecuteAsync(_fader);
                return;
            }

            // 저장하지 못했으면 잃을 수 있다고 알리고 한 번 더 묻는다.
            _messagePopup.Show(
                "저장하지 못했어요",
                "지금 나가면 마지막 저장 뒤의 귤을 잃을 수 있어요.\n그래도 나갈까요?",
                "그래도 나가기",
                () => new LeaveFarmUseCase().ExecuteAsync(_fader).Forget(),
                true);
        }
    }
}
