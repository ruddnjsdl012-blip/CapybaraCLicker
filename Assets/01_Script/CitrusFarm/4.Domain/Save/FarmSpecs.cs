using System;
using System.Collections.Generic;

namespace CitrusFarm.Domain
{
    // 서버에서 받은 모든 기획 값을 한데 묶은 객체.
    public class FarmSpecs
    {
        public IReadOnlyList<BuildingSpec> Buildings { get; }

        public IReadOnlyList<ResearchSpec> Researches { get; }

        public IReadOnlyList<AchievementSpec> Achievements { get; }

        public IReadOnlyList<DailyReward> AttendanceRewards { get; }

        public IReadOnlyList<DailyReward> RouletteRewards { get; }

        public FarmBalance Balance { get; }

        public FarmSpecs(
            IReadOnlyList<BuildingSpec> buildings,
            IReadOnlyList<ResearchSpec> researches,
            IReadOnlyList<AchievementSpec> achievements,
            IReadOnlyList<DailyReward> attendanceRewards,
            IReadOnlyList<DailyReward> rouletteRewards,
            FarmBalance balance)
        {
            // 하나라도 비어 있으면 게임을 시작할 수 없다.
            Buildings = NotEmpty(buildings, nameof(buildings));
            Researches = NotEmpty(researches, nameof(researches));
            Achievements = NotEmpty(achievements, nameof(achievements));
            AttendanceRewards = NotEmpty(attendanceRewards, nameof(attendanceRewards));
            RouletteRewards = NotEmpty(rouletteRewards, nameof(rouletteRewards));
            Balance = balance ?? throw new ArgumentNullException(nameof(balance));
        }

        private static IReadOnlyList<T> NotEmpty<T>(IReadOnlyList<T> list, string name)
        {
            // 서버의 표가 비어 있으면 어느 표인지 알려 준다.
            if (list == null || list.Count == 0)
            {
                throw new ArgumentException($"기획 값 {name}이(가) 비어 있습니다.", name);
            }

            return list;
        }
    }
}
