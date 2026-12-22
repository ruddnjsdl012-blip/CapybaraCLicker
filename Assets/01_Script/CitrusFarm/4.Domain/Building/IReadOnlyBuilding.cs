namespace CitrusFarm.Domain
{
    // 화면이 읽기만 하도록 건물의 값만 보여 주는 인터페이스.
    public interface IReadOnlyBuilding
    {
        BuildingSpec Spec { get; }

        int Count { get; }

        Currency GetCost(int amount);

        int GetMaxAffordable(Currency balance);
    }
}
