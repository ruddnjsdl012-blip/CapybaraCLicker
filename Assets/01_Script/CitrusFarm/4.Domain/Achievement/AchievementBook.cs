using System;
using System.Collections.Generic;

namespace CitrusFarm.Domain
{
    // 모든 업적과, 그중 무엇을 이뤘는지를 들고 있는 엔티티. 환생해도 사라지지 않는다.
    public class AchievementBook
    {
        private readonly HashSet<string> _doneIds;

        public IReadOnlyList<AchievementSpec> Specs { get; }

        public IReadOnlyCollection<string> DoneIds => _doneIds;

        // 이룬 업적의 보너스를 모두 더한 값.
        public double TotalBonus { get; private set; }

        public AchievementBook(IReadOnlyList<AchievementSpec> specs, IEnumerable<string> doneIds)
        {
            // 불러온 업적을 담고 보너스를 한 번 계산한다.
            Specs = specs ?? throw new ArgumentNullException(nameof(specs));
            _doneIds = new HashSet<string>(doneIds);
            foreach (AchievementSpec spec in specs)
            {
                TotalBonus += IsDone(spec) ? spec.Bonus : 0;
            }
        }

        public bool IsDone(AchievementSpec spec)
        {
            // 이미 이룬 업적인지 본다.
            return _doneIds.Contains(spec.Id);
        }

        // 이번에 새로 이룬 업적을 results에 담는다. 목록을 다시 써서 가비지를 만들지 않는다.
        public void Evaluate(IFarmProgress progress, List<AchievementSpec> results)
        {
            // 아직 못 이룬 업적만 목표에 닿았는지 확인한다.
            results.Clear();
            for (int i = 0; i < Specs.Count; i++)
            {
                AchievementSpec spec = Specs[i];
                if (IsDone(spec) || GetValue(spec, progress) < spec.Goal)
                {
                    continue;
                }

                _doneIds.Add(spec.Id);
                TotalBonus += spec.Bonus;
                results.Add(spec);
            }
        }

        public static double GetValue(AchievementSpec spec, IFarmProgress progress)
        {
            // 업적이 세는 것에 맞는 값을 고른다.
            switch (spec.Kind)
            {
                case AchievementKind.Clicks:
                    return progress.Clicks;
                case AchievementKind.Earned:
                    return progress.LifetimeEarned;
                case AchievementKind.Building:
                    return progress.GetBuildingCount(spec.TargetId);
                case AchievementKind.Buildings:
                    return progress.TotalBuildingCount;
                case AchievementKind.Researches:
                    return progress.DoneResearchCount;
                case AchievementKind.Yuzu:
                    return progress.YuzuCaught;
                case AchievementKind.Endings:
                    return progress.EndingCount;
                case AchievementKind.Rebirths:
                    return progress.RebirthCount;
                default:
                    return 0;
            }
        }
    }
}
