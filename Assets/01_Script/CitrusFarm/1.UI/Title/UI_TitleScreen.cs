using CitrusFarm.Domain;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CitrusFarm
{
    // 로그인과 가입을 받고 농장 씬으로 보내는 첫 화면.
    public class UI_TitleScreen : MonoBehaviour
    {
        private const string LastEmailKey = "CitrusFarm.LastEmail";

        [Header("입력")]
        [SerializeField] private TMP_InputField _emailInput;
        [SerializeField] private TMP_InputField _passwordInput;
        [SerializeField] private TMP_InputField _confirmInput;

        [Header("버튼")]
        [SerializeField] private Button _submitButton;
        [SerializeField] private TMP_Text _submitText;
        [SerializeField] private Button _modeButton;
        [SerializeField] private TMP_Text _modeText;
        [SerializeField] private TMP_Text _titleText;

        [Header("안내")]
        [SerializeField] private TMP_Text _messageText;
        [SerializeField] private GameObject _progress;
        [SerializeField] private UI_Gauge _progressGauge;
        [SerializeField] private Color _errorColor = new Color(0.85f, 0.2f, 0.15f);
        [SerializeField] private Color _infoColor = new Color(0.45f, 0.32f, 0.2f);

        [Header("서버 상태")]
        [SerializeField] private TMP_Text _serverText;
        [SerializeField] private Button _retryButton;

        [Header("전환")]
        [SerializeField] private UI_SceneFader _fader;

        private readonly StartFarmUseCase _startFarm = new StartFarmUseCase();
        private bool _isNewAccount;
        private bool _isBusy;

        private void Awake()
        {
            // 버튼과 Enter 키를 연결한다.
            _submitButton.onClick.AddListener(() => SubmitAsync().Forget());
            _modeButton.onClick.AddListener(() => SetMode(!_isNewAccount));
            _retryButton.onClick.AddListener(() => WakeServerAsync().Forget());
            _emailInput.onSubmit.AddListener(_ => SubmitAsync().Forget());
            _passwordInput.onSubmit.AddListener(_ => SubmitAsync().Forget());
            _confirmInput.onSubmit.AddListener(_ => SubmitAsync().Forget());
        }

        private void Start()
        {
            // 지난번에 쓴 이메일을 채우고 음악을 튼다. 비밀번호는 저장하지 않는다.
            _emailInput.text = PlayerPrefs.GetString(LastEmailKey, string.Empty);
            AudioManager.Instance.PlayMusic(MusicId.Farm);
            SetMode(false);
            WakeServerAsync().Forget();
        }

        private void Update()
        {
            // Tab을 누르면 다음 칸으로 옮긴다.
            if (Keyboard.current == null || !Keyboard.current.tabKey.wasPressedThisFrame)
            {
                return;
            }

            if (_emailInput.isFocused)
            {
                _passwordInput.ActivateInputField();
            }
            else if (_passwordInput.isFocused && _isNewAccount)
            {
                _confirmInput.ActivateInputField();
            }
            else
            {
                _emailInput.ActivateInputField();
            }
        }

        private void SetMode(bool isNewAccount)
        {
            // 가입할 때만 비밀번호 확인 칸을 보인다.
            _isNewAccount = isNewAccount;
            _confirmInput.gameObject.SetActive(isNewAccount);
            _titleText.text = isNewAccount ? "새 농부 등록" : "농장 들어가기";
            _submitText.text = isNewAccount ? "가입하고 시작" : "시작하기";
            _modeText.text = isNewAccount ? "이미 계정이 있어요" : "처음이에요, 가입할래요";
            ShowMessage(string.Empty, false);
        }

        private async UniTaskVoid WakeServerAsync()
        {
            // 쉬던 서버는 깨어나는 데 1분쯤 걸리므로 미리 깨운다.
            _retryButton.gameObject.SetActive(false);
            _serverText.text = "서버를 깨우고 있어요. 처음에는 1분쯤 걸릴 수 있어요.";
            bool isAwake = await FarmSession.Instance.WakeServerAsync(destroyCancellationToken);
            _serverText.text = isAwake ? "서버와 연결됐어요." : "서버에 연결하지 못했어요.";
            _retryButton.gameObject.SetActive(!isAwake);
        }

        private async UniTaskVoid SubmitAsync()
        {
            // 처리하는 동안 다시 누르면 무시한다.
            if (_isBusy)
            {
                return;
            }

            // 바로 알 수 있는 실수는 서버에 보내지 않고 알려 준다.
            string email = _emailInput.text.Trim();
            string password = _passwordInput.text;
            if (!_startFarm.CanExecute(email, password, _confirmInput.text, _isNewAccount, out string message))
            {
                ShowMessage(message, true);
                AudioManager.Instance.Play(SoundId.Error);
                return;
            }

            // 진행률을 보여 주며 로그인과 불러오기를 이어서 한다.
            SetBusy(true);
            ShowMessage("농장으로 가는 중이에요.", false);
            Result<bool> result = await _startFarm.ExecuteAsync(email, password, _isNewAccount, _progressGauge.Show, destroyCancellationToken);
            if (!result.IsSuccess)
            {
                SetBusy(false);
                ShowMessage(result.Message, true);
                AudioManager.Instance.Play(SoundId.Error);
                return;
            }

            // 이메일만 기억하고 농장으로 간다.
            PlayerPrefs.SetString(LastEmailKey, email);
            PlayerPrefs.Save();
            await _fader.FadeOutAsync();
            SceneManager.LoadScene(SceneNames.Farm);
        }

        private void SetBusy(bool isBusy)
        {
            // 처리하는 동안 입력을 막고 진행 막대를 보인다.
            _isBusy = isBusy;
            _submitButton.interactable = !isBusy;
            _modeButton.interactable = !isBusy;
            _emailInput.interactable = !isBusy;
            _passwordInput.interactable = !isBusy;
            _confirmInput.interactable = !isBusy;
            _progress.SetActive(isBusy);
        }

        private void ShowMessage(string message, bool isError)
        {
            // 실패는 붉은 글자로 알린다.
            _messageText.text = message;
            _messageText.color = isError ? _errorColor : _infoColor;
        }
    }
}
