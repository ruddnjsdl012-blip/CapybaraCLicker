namespace CitrusFarm.Domain
{
    // 이야기의 장. 기, 승, 전, 결, 엔딩 순서로 넘어간다.
    public enum Chapter
    {
        // 아직 첫 이야기를 보지 않았다.
        None,

        // 기: 시든 귤나무 한 그루.
        WitheredTree,

        // 승: 돌아온 초록.
        GreenAgain,

        // 전: 귤 농장에 닥친 한파.
        ColdWave,

        // 결: 하늘에 닿는 세계수.
        WorldTree,

        // 엔딩: 귤 왕국 선포.
        Kingdom,
    }
}
