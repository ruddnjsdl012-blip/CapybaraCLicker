namespace CitrusFarm.Domain
{
    // 업적 하나의 기획 값.
    public class AchievementSpec
    {
        public string Id { get; }

        public string Name { get; }

        public string Description { get; }

        public AchievementKind Kind { get; }

        public string TargetId { get; }

        public double Goal { get; }

        // 이루면 모든 생산이 늘어나는 비율. 0.01이면 1%다.
        public double Bonus { get; }

        public AchievementSpec(string id, string name, string description, AchievementKind kind, string targetId, double goal, double bonus)
        {
            // 값이 말이 되는지 확인하며 담는다.
            Id = Guard.NotEmpty(id, nameof(id));
            Name = Guard.NotEmpty(name, nameof(name));
            Description = description ?? string.Empty;
            Kind = kind;
            TargetId = targetId ?? string.Empty;
            Goal = Guard.Positive(goal, nameof(goal));
            Bonus = Guard.NotNegative(bonus, nameof(bonus));
        }
    }
}
