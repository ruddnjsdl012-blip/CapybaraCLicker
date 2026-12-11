using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

// 입력한 두 수와 누른 버튼의 연산을 서버에 보내고, 계산 결과를 화면에 보여 주는 계산기
public class UI_Calculate : MonoBehaviour
{
    // 버튼마다 다른 연산을 부르기 위한 종류
    public enum OperationType
    {
        Add,
        Sub,
        Mul,
        Div
    }

    [SerializeField] private string _url = "http://127.0.0.1:8000";

    [SerializeField] private TMP_InputField _number1Input;
    [SerializeField] private TMP_InputField _number2Input;
    [SerializeField] private Button _addButton;
    [SerializeField] private Button _subButton;
    [SerializeField] private Button _mulButton;
    [SerializeField] private Button _divButton;
    [SerializeField] private TextMeshProUGUI _resultText;

    private void Start()
    {
        // 버튼마다 연산 종류를 넘겨 같은 메서드를 부른다
        _addButton.onClick.AddListener(() => OnOperationButtonClick(OperationType.Add));
        _subButton.onClick.AddListener(() => OnOperationButtonClick(OperationType.Sub));
        _mulButton.onClick.AddListener(() => OnOperationButtonClick(OperationType.Mul));
        _divButton.onClick.AddListener(() => OnOperationButtonClick(OperationType.Div));
    }

    private void OnOperationButtonClick(OperationType type)
    {
        // 입력칸의 글자를 정수로 바꾼다
        int number1 = int.Parse(_number1Input.text);
        int number2 = int.Parse(_number2Input.text);

        StartCoroutine(GetCalculate(number1, number2, type));
    }

    private IEnumerator GetCalculate(int number1, int number2, OperationType type)
    {
        // Add → add처럼 연산 이름을 경로로, 두 수를 쿼리 매개변수로 붙인다
        string url = $"{_url}/{type.ToString().ToLower()}?number1={number1}&number2={number2}";

        // 주소로 GET 요청을 만들고, 응답이 올 때까지 기다린다
        using UnityWebRequest request = UnityWebRequest.Get(url);
        yield return request.SendWebRequest();

        // 실패했으면 상태 코드와 서버가 보낸 본문을 남기고 끝낸다
        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"계산하지 못했습니다: {request.responseCode}, {request.downloadHandler.text}");
            yield break;
        }

        // 받은 계산 결과를 화면의 글자에 넣는다
        _resultText.text = request.downloadHandler.text;
    }
}
