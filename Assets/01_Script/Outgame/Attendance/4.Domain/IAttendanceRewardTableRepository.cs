using Cysharp.Threading.Tasks;

// 출석 보상표를 바깥(게임 서버)에서 받아 오는 저장소의 약속.
public interface IAttendanceRewardTableRepository
{
    // 검사를 통과한 보상표를 돌려준다. 받지 못했거나 형식이 틀리면 null이다.
    UniTask<AttendanceRewardList> LoadAsync();
}
