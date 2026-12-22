namespace CitrusFarm.Domain
{
    // 출석과 룰렛 보상의 종류.
    public enum RewardKind
    {
        // 정해진 분만큼의 생산량을 귤로 준다.
        Minutes,

        // 황금 씨앗을 준다.
        Seed,

        // 대풍년을 바로 연다.
        Fever,
    }
}
