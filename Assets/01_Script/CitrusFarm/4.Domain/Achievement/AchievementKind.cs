namespace CitrusFarm.Domain
{
    // 업적이 세는 것의 종류.
    public enum AchievementKind
    {
        // 직접 딴 횟수.
        Clicks,

        // 모두 모은 귤.
        Earned,

        // 건물 하나의 수.
        Building,

        // 모든 건물의 수.
        Buildings,

        // 마친 연구의 수.
        Researches,

        // 잡은 황금 유자의 수.
        Yuzu,

        // 왕국을 선포한 횟수.
        Endings,

        // 환생한 횟수.
        Rebirths,
    }
}
