using System;
using System.Collections.Generic;
using CitrusFarm.Domain;

namespace CitrusFarm
{
    // 건물 여덟 종류의 상태를 들고, 지으면 알리는 싱글톤.
    public class BuildingManager : SingletonBehaviour<BuildingManager>, ISaveSection
    {
        private readonly List<Building> _buildings = new List<Building>();

        // 건물 수가 바뀐 뒤 부른다.
        public event Action<IReadOnlyBuilding> OnChanged;

        public IReadOnlyList<IReadOnlyBuilding> Buildings => _buildings;

        public int TotalCount { get; private set; }

        protected override void OnAwake()
        {
            // 서버의 기획 값과 저장된 수로 건물을 만든다.
            FarmSession session = FarmSession.Instance;
            foreach (BuildingSpec spec in session.Specs.Buildings)
            {
                session.Player.Save.Buildings.TryGetValue(spec.Id, out int count);
                _buildings.Add(new Building(spec, count));
                TotalCount += count;
            }
        }

        public IReadOnlyBuilding Get(string id)
        {
            // 이름표로 찾고 없으면 null을 돌려준다.
            return Find(id);
        }

        public int GetCount(string id)
        {
            // 없는 건물은 0채로 본다.
            return Find(id)?.Count ?? 0;
        }

        public void Build(string id, int amount)
        {
            // 비용은 유스케이스가 먼저 낸다.
            Building building = Find(id);
            building.Build(amount);
            TotalCount += amount;
            OnChanged?.Invoke(building);
        }

        public void ResetAll()
        {
            // 환생하면 모든 건물을 처음으로 돌린다.
            TotalCount = 0;
            foreach (Building building in _buildings)
            {
                building.Reset();
                OnChanged?.Invoke(building);
            }
        }

        public void WriteTo(FarmSave save)
        {
            // 한 채라도 지은 건물만 적는다.
            foreach (Building building in _buildings)
            {
                if (building.Count > 0)
                {
                    save.Buildings[building.Spec.Id] = building.Count;
                }
            }
        }

        private Building Find(string id)
        {
            // 여덟 개뿐이라 차례로 찾는다.
            foreach (Building building in _buildings)
            {
                if (building.Spec.Id == id)
                {
                    return building;
                }
            }

            return null;
        }
    }
}
