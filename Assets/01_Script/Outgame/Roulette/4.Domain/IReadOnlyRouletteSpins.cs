using System;

// 화면과 저장소에서 룰렛 횟수 기록을 읽는 약속.
public interface IReadOnlyRouletteSpins
{
    int UsedCount { get; }
    DateTime? LastSpinDate { get; }

    int GetRemaining(DateTime today);
    RouletteStatus GetStatus(DateTime today);
}
