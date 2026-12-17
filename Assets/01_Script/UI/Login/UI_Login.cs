using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 로그인 화면에서 이메일·비밀번호 입력과 로그인 버튼을 받고, 성공하면 로딩 화면을 보이며 GameScene을 여는 UI 클래스.
public class UI_Login : MonoBehaviour
{
    private const string GameSceneName = "GameScene";

    // Unity는 장면 불러오기를 0.9까지 진행한 뒤 활성화하므로 이 값으로 나눠 0~1로 맞춘다.
    private const float LoadProgressMax = 0.9f;

    [SerializeField] private TMP_InputField _emailInputField;
    [SerializeField] private TMP_InputField _passwordInputField;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Button _loginButton;

    [SerializeField] private GameObject _loginPanel;
    [SerializeField] private GameObject _loadingPanel;
    [SerializeField] private Slider _progressSlider;
    [SerializeField] private TextMeshProUGUI _progressText;

    private readonly ISpecification<string> _emailSpecification = new EmailSpecification();
    private readonly ISpecification<string> _passwordSpecification = new PasswordSpecification();
    private readonly LogInOrRegisterUseCase _logInOrRegisterUseCase = new LogInOrRegisterUseCase();

    private bool _isLoading;

    private void Start()
    {
        // 처음에는 안내 글을 비워 둔다.
        _messageText.text = string.Empty;

        // 로그인 화면을 보이고 로딩 화면은 숨긴다.
        _loginPanel.SetActive(true);
        _loadingPanel.SetActive(false);

        // 로그인 버튼 클릭을 받을 함수를 연결한다.
        _loginButton.onClick.AddListener(OnLoginButtonClicked);

        // 두 칸에 글자를 칠 때마다 검사하도록 연결한다.
        _emailInputField.onValueChanged.AddListener(OnInputChanged);
        _passwordInputField.onValueChanged.AddListener(OnInputChanged);

        // 시작할 때 지금 글자로 안내 글과 버튼을 한 번 맞춘다.
        RefreshValidation();
    }

    private void OnDestroy()
    {
        // 로그인 버튼이 남아 있으면 클릭 연결을 끊는다.
        if (_loginButton != null)
        {
            _loginButton.onClick.RemoveListener(OnLoginButtonClicked);
        }

        // 이메일 칸이 남아 있으면 글자 변경 연결을 끊는다.
        if (_emailInputField != null)
        {
            _emailInputField.onValueChanged.RemoveListener(OnInputChanged);
        }

        // 비밀번호 칸이 남아 있으면 글자 변경 연결을 끊는다.
        if (_passwordInputField != null)
        {
            _passwordInputField.onValueChanged.RemoveListener(OnInputChanged);
        }
    }

    private void OnInputChanged(string value)
    {
        // 어느 칸이 바뀌든 두 칸을 다시 검사한다.
        RefreshValidation();
    }

    private void RefreshValidation()
    {
        // 두 칸의 지금 글자를 읽는다.
        string email = _emailInputField.text;
        string password = _passwordInputField.text;

        // 글자를 친 칸만 명세에 물어 틀린 곳의 안내문을 고른다(이메일을 먼저 본다).
        if (!string.IsNullOrEmpty(email) && !_emailSpecification.IsSatisfiedBy(email))
        {
            _messageText.text = _emailSpecification.ErrorMessage;
        }
        else if (!string.IsNullOrEmpty(password) && !_passwordSpecification.IsSatisfiedBy(password))
        {
            _messageText.text = _passwordSpecification.ErrorMessage;
        }
        else
        {
            _messageText.text = string.Empty;
        }

        // 불러오는 중이 아니고 유스케이스가 할 수 있다고 할 때만 버튼을 누를 수 있게 한다.
        _loginButton.interactable = !_isLoading && _logInOrRegisterUseCase.CanExecute(email, password);
    }

    private async void OnLoginButtonClicked()
    {
        // 이미 게임 씬을 불러오는 중이면 아무것도 하지 않는다.
        if (_isLoading)
        {
            return;
        }

        // 답을 기다리는 동안 버튼을 다시 누르거나 입력 칸이 버튼을 다시 켜지 않게 한다.
        _isLoading = true;
        _loginButton.interactable = false;

        // 과제 · 입력 차단: 데이터 로드가 끝날 때까지 입력 칸도 막는다.
        _emailInputField.interactable = false;
        _passwordInputField.interactable = false;

        // 두 칸의 글자를 유스케이스에 넘겨 가입 또는 로그인을 하고, 답을 기다린다.
        AuthResult result = await _logInOrRegisterUseCase.Execute(_emailInputField.text, _passwordInputField.text);

        // 기다리는 사이 Play를 멈추거나 씬이 바뀌어 화면이 사라졌으면 더 하지 않는다.
        if (this == null)
        {
            return;
        }

        // 실패하면 안내 글을 보여 주고 로그인 버튼을 다시 켠다.
        if (!result.IsSuccess)
        {
            _isLoading = false;
            _loginButton.interactable = true;
            _emailInputField.interactable = true;
            _passwordInputField.interactable = true;
            _messageText.text = "로그인에 실패했습니다.";
            return;
        }

        // 성공하면 안내 글과 Console에 로그인한 이메일을 남긴다.
        string message = $"로그인 성공! {AccountManager.Instance.Email}";
        _messageText.text = message;
        Debug.Log(message);

        try
        {
            await PlayerDataManager.Instance.LoadAsync();
        }
        catch (InvalidOperationException exception)
        {
            // 과제 · 실패 처리: 재시도까지 실패하면 게임을 다시 시작하라고 안내한다.
            Debug.LogWarning(exception.Message);
            _isLoading = false;
            _loginButton.interactable = true;
            _emailInputField.interactable = true;
            _passwordInputField.interactable = true;
            _messageText.text = "진행 데이터를 불러오지 못했습니다.\n게임을 다시 시작해 주세요.";
            return;
        }

        // 로딩 화면을 보이며 게임 씬을 불러온다.
        StartCoroutine(LoadGameSceneRoutine());
    }

    private IEnumerator LoadGameSceneRoutine()
    {
        // 불러오는 중임을 표시하고 버튼을 막아 두 번 불러오지 않게 한다.
        _isLoading = true;
        _loginButton.interactable = false;

        // 로그인 화면을 끄고 로딩 화면을 켠다.
        _loginPanel.SetActive(false);
        _loadingPanel.SetActive(true);

        // 진행률을 0으로 맞춘다.
        SetProgress(0f);

        // GameScene을 비동기로 불러오기 시작한다.
        AsyncOperation operation = SceneManager.LoadSceneAsync(GameSceneName);

        // 다 불러올 때까지 매 프레임 진행률을 그린다.
        while (!operation.isDone)
        {
            SetProgress(Mathf.Clamp01(operation.progress / LoadProgressMax));
            yield return null;
        }
    }

    private void SetProgress(float progress)
    {
        // 슬라이더와 「72%」 같은 글자에 진행률을 그린다.
        _progressSlider.value = progress;
        _progressText.text = $"{Mathf.RoundToInt(progress * 100f)}%";
    }
}
