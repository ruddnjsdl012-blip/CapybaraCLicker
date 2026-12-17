using UnityEngine;
using UnityEngine.Networking;

// 서버에서 출석 보상 테이블을 JSON으로 받아 C# 객체로 읽는 연습 스크립트
public class RewardRequestTest : MonoBehaviour
{
    [SerializeField] private string _url = "http://127.0.0.1:8000/tables/attendance_reward";

    private async void Start()
    {
        // 주소로 GET 요청을 보내고 응답이 올 때까지 기다린다
        using UnityWebRequest request = UnityWebRequest.Get(_url);

        await request.SendWebRequest();

        // 실패했으면 이유를 남기고 끝낸다
        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"출석 보상 테이블을 받지 못했습니다: {request.result}, {request.error}");
            return;
        }

        // 요청에 성공하면 응답 본문을 출석 보상 테이블로 바꾼다
        string json = request.downloadHandler.text;
        AttendanceRewardTableDTO table = JsonUtility.FromJson<AttendanceRewardTableDTO>(json);

        // 칸의 순서가 아니라 이름으로 값을 꺼낸다
        foreach (AttendanceRewardDTO reward in table.rewards)
        {
            Debug.Log($"{reward.day}일차 보상: {reward.type} {reward.amount}");
        }
    }
}
