using System;
using System.Collections.Generic;

namespace CitrusFarm.Domain
{
    // 모든 연구와, 그중 무엇을 마쳤는지를 들고 있는 엔티티.
    public class ResearchBook
    {
        private readonly HashSet<string> _doneIds = new HashSet<string>();

        public IReadOnlyList<ResearchSpec> Specs { get; }

        public IReadOnlyCollection<string> DoneIds => _doneIds;

        public ResearchBook(IReadOnlyList<ResearchSpec> specs, IEnumerable<string> doneIds)
        {
            // 기획에서 사라진 연구는 저장 데이터에 있어도 무시한다.
            Specs = specs ?? throw new ArgumentNullException(nameof(specs));
            foreach (string id in doneIds)
            {
                if (Find(id) != null)
                {
                    _doneIds.Add(id);
                }
            }
        }

        public ResearchSpec Find(string id)
        {
            // 이름표가 같은 연구를 찾고 없으면 null을 돌려준다.
            foreach (ResearchSpec spec in Specs)
            {
                if (spec.Id == id)
                {
                    return spec;
                }
            }

            return null;
        }

        public bool IsDone(ResearchSpec spec)
        {
            // 이미 마친 연구인지 본다.
            return _doneIds.Contains(spec.Id);
        }

        public bool IsUnlocked(ResearchSpec spec, int targetBuildingCount)
        {
            // 아직 안 했고, 대상 건물을 필요한 만큼 지었을 때만 열린다.
            return !IsDone(spec) && targetBuildingCount >= spec.RequiredCount;
        }

        public bool Complete(ResearchSpec spec)
        {
            // 처음 마쳤을 때만 true를 돌려준다.
            return _doneIds.Add(spec.Id);
        }

        public void Reset()
        {
            // 환생하면 모든 연구를 다시 한다.
            _doneIds.Clear();
        }
    }
}
