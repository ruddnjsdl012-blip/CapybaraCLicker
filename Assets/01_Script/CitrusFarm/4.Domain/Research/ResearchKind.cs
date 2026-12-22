namespace CitrusFarm.Domain
{
    // 연구가 바꾸는 것의 종류.
    public enum ResearchKind
    {
        // 직접 따는 귤을 곱한다.
        Click,

        // 직접 딸 때 초당 생산의 일부를 더한다.
        ClickRatio,

        // 건물 하나의 생산을 곱한다.
        Building,

        // 모든 생산을 곱한다.
        All,

        // 황금 유자가 더 자주 나타난다.
        YuzuRate,

        // 피버가 더 오래간다.
        YuzuDuration,

        // 귤 왕국을 선포해 엔딩을 연다.
        Kingdom,
    }
}
