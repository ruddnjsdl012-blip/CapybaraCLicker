namespace CitrusFarm.Domain
{
    // 업적과 이야기가 조건을 확인할 때 읽는 지금까지의 진행 상황.
    public interface IFarmProgress
    {
        double Clicks { get; }

        double LifetimeEarned { get; }

        int YuzuCaught { get; }

        int EndingCount { get; }

        int RebirthCount { get; }

        int TotalBuildingCount { get; }

        int DoneResearchCount { get; }

        int GetBuildingCount(string buildingId);
    }
}
