namespace CitrusFarm.Domain
{
    // 황금 유자를 잡으면 일어나는 일의 종류.
    public enum FeverKind
    {
        // 대풍년: 모든 생산이 크게 는다.
        Harvest,

        // 신들린 손: 직접 따는 귤이 크게 는다.
        Hand,

        // 유자 벼락: 귤을 바로 받는다.
        Windfall,
    }
}
