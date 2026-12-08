using System;

// 화면과 저장소에서 출석 진행을 읽는 약속.
public interface IReadOnlyAttendance
{
    int ClaimedCount { get; }
    DateTime? LastClaimDate { get; }

    bool CanClaim(DateTime today);
    int? GetClaimDay(DateTime today);
    int GetCheckedCount(DateTime today);
}
