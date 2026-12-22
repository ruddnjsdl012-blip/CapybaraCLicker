namespace CitrusFarm.Domain
{
    // 한 번만 살 수 있는 연구 하나의 기획 값.
    public class ResearchSpec
    {
        public string Id { get; }

        public string Name { get; }

        public string Description { get; }

        public ResearchKind Kind { get; }

        // 대상 건물. 건물과 관계없는 연구는 비어 있다.
        public string TargetId { get; }

        public double Multiplier { get; }

        public Currency Cost { get; }

        // 대상 건물을 이만큼 지어야 연구가 나타난다.
        public int RequiredCount { get; }

        public ResearchSpec(string id, string name, string description, ResearchKind kind, string targetId, double multiplier, double cost, int requiredCount)
        {
            // 값이 말이 되는지 확인하며 담는다.
            Id = Guard.NotEmpty(id, nameof(id));
            Name = Guard.NotEmpty(name, nameof(name));
            Description = description ?? string.Empty;
            Kind = kind;
            TargetId = targetId ?? string.Empty;
            Multiplier = Guard.Positive(multiplier, nameof(multiplier));
            Cost = Currency.Tangerines(Guard.Positive(cost, nameof(cost)));
            RequiredCount = Guard.NotNegative(requiredCount, nameof(requiredCount));
        }
    }
}
