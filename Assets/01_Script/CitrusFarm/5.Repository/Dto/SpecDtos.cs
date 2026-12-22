using System;
using System.Collections.Generic;
using System.Linq;
using CitrusFarm.Domain;

namespace CitrusFarm.Infrastructure
{
    // 건물 표의 한 행.
    public class BuildingDto
    {
        public string Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public double BaseCost { get; set; }

        public double CostGrowth { get; set; }

        public double BaseProduction { get; set; }

        public BuildingSpec ToDomain()
        {
            // 도메인이 값을 검사하며 기획 값 객체를 만든다.
            return new BuildingSpec(Id, Name, Description, BaseCost, CostGrowth, BaseProduction);
        }
    }

    // 연구 표의 한 행.
    public class ResearchDto
    {
        public string Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public string Kind { get; set; }

        public string TargetId { get; set; }

        public double Multiplier { get; set; }

        public double Cost { get; set; }

        public int RequiredCount { get; set; }

        public ResearchSpec ToDomain()
        {
            // 도메인이 값을 검사하며 기획 값 객체를 만든다.
            return new ResearchSpec(Id, Name, Description, KindParser.Parse<ResearchKind>(Kind), TargetId, Multiplier, Cost, RequiredCount);
        }
    }

    // 업적 표의 한 행.
    public class AchievementDto
    {
        public string Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public string Kind { get; set; }

        public string TargetId { get; set; }

        public double Goal { get; set; }

        public double Bonus { get; set; }

        public AchievementSpec ToDomain()
        {
            // 도메인이 값을 검사하며 기획 값 객체를 만든다.
            return new AchievementSpec(Id, Name, Description, KindParser.Parse<AchievementKind>(Kind), TargetId, Goal, Bonus);
        }
    }

    // 출석 보상표와 룰렛 표의 한 행.
    public class RewardDto
    {
        public string Kind { get; set; }

        public double Amount { get; set; }

        public string Label { get; set; }

        public DailyReward ToDomain()
        {
            // 도메인이 값을 검사하며 보상 객체를 만든다.
            return new DailyReward(KindParser.Parse<RewardKind>(Kind), Amount, Label);
        }
    }

    // 기획 값 요청의 답 전체.
    public class SpecsDto
    {
        public List<BuildingDto> Buildings { get; set; }

        public List<ResearchDto> Researches { get; set; }

        public List<AchievementDto> Achievements { get; set; }

        public List<RewardDto> AttendanceRewards { get; set; }

        public List<RewardDto> RouletteSlots { get; set; }

        public Dictionary<string, double> Balance { get; set; }

        public FarmSpecs ToDomain()
        {
            // 표마다 도메인 객체로 바꿔 한데 묶는다.
            return new FarmSpecs(
                Buildings.Select(row => row.ToDomain()).ToList(),
                Researches.Select(row => row.ToDomain()).ToList(),
                Achievements.Select(row => row.ToDomain()).ToList(),
                AttendanceRewards.Select(row => row.ToDomain()).ToList(),
                RouletteSlots.Select(row => row.ToDomain()).ToList(),
                new FarmBalance(Balance));
        }
    }

    // click_ratio 같은 서버의 글자를 ClickRatio 같은 열거형으로 바꾸는 클래스.
    public static class KindParser
    {
        public static T Parse<T>(string value)
            where T : struct, Enum
        {
            // 밑줄을 빼고 대소문자 구분 없이 찾는다. 숫자나 모르는 이름은 받지 않는다.
            string name = (value ?? string.Empty).Replace("_", string.Empty);
            if (Enum.TryParse(name, true, out T kind) && Enum.IsDefined(typeof(T), kind) && !char.IsDigit(name[0]))
            {
                return kind;
            }

            throw new ArgumentException($"알 수 없는 {typeof(T).Name} 값입니다: {value}", nameof(value));
        }
    }
}
