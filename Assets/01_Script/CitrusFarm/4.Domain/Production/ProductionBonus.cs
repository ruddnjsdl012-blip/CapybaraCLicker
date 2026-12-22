namespace CitrusFarm.Domain
{
    // 건물과 연구 밖에서 오는 배수를 묶은 값 객체.
    public readonly struct ProductionBonus
    {
        // 업적으로 늘어난 비율. 0.05면 5%다.
        public double AchievementBonus { get; }

        // 황금 씨앗으로 늘어난 배수.
        public double SeedMultiplier { get; }

        // 한파를 이겨 낸 뒤의 배수.
        public double ColdRewardMultiplier { get; }

        public double Total => (1 + AchievementBonus) * SeedMultiplier * ColdRewardMultiplier;

        public ProductionBonus(double achievementBonus, double seedMultiplier, double coldRewardMultiplier)
        {
            // 받은 값을 그대로 담는다.
            AchievementBonus = achievementBonus;
            SeedMultiplier = seedMultiplier;
            ColdRewardMultiplier = coldRewardMultiplier;
        }
    }
}
