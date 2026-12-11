using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

// 게임 서버의 GET /tables/attendance_reward로 출석 보상표를 받아 온다.
public sealed class ServerAttendanceRewardTableRepository : IAttendanceRewardTableRepository
{
    private const string RewardTablePath = "/tables/attendance_reward";

    // ServerApi.GetAsync로 받아 AttendanceRewardList.FromJson으로 바꾼다. 실패하면 경고 한 줄을 남기고 null을 돌려준다.
    public async UniTask<AttendanceRewardList> LoadAsync()
    {
        // 서버에 보상표를 요청하고 답을 기다린다.
        ServerResponse response = await ServerApi.GetAsync(RewardTablePath);

        // 200번대가 아니면 경고 한 줄을 남기고 에셋 보상을 쓰게 한다.
        if (!response.IsSuccess)
        {
            Debug.LogWarning($"출석 보상표를 서버에서 받지 못해 에셋 보상을 씁니다(상태 {response.StatusCode}).");
            return null;
        }

        // 본문을 보상표로 읽고, 형식이 틀리면 경고 한 줄을 남기고 에셋 보상을 쓰게 한다.
        try
        {
            return AttendanceRewardList.FromJson(response.Body);
        }
        catch (FormatException exception)
        {
            Debug.LogWarning($"출석 보상표 형식이 올바르지 않아 에셋 보상을 씁니다: {exception.Message}");
            return null;
        }
    }
}
