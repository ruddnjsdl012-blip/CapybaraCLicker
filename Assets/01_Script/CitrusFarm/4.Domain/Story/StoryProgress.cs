using System;

namespace CitrusFarm.Domain
{
    // 지금 몇 번째 장인지 들고, 조건을 채우면 다음 장으로 넘기는 엔티티.
    public class StoryProgress
    {
        // 다음 장을 여는 건물. 순서가 Chapter의 GreenAgain, ColdWave, WorldTree와 같다.
        private static readonly string[] TriggerBuildingIds = { "juicer", "airship", "worldtree" };

        public Chapter Current { get; private set; }

        public StoryProgress(Chapter current)
        {
            // 저장 데이터가 모르는 장을 담고 있으면 마지막 장으로 본다.
            Current = (Chapter)Math.Min(Math.Max(0, (int)current), (int)Chapter.Kingdom);
        }

        // 다음 장을 열려면 지어야 하는 건물. 없으면 빈 글자를 돌려준다.
        public string GetNextBuildingId()
        {
            // 시작 전과 세계수 뒤에는 건물로 열리는 장이 없다.
            int index = (int)Current - (int)Chapter.WitheredTree;
            return index >= 0 && index < TriggerBuildingIds.Length ? TriggerBuildingIds[index] : string.Empty;
        }

        // 조건을 채웠으면 한 장 넘기고 true를 돌려준다. 한 번에 한 장씩만 넘긴다.
        public bool TryAdvance(IFarmProgress progress)
        {
            // 처음에는 조건 없이 첫 장을 연다.
            if (Current == Chapter.None)
            {
                Current = Chapter.WitheredTree;
                return true;
            }

            // 필요한 건물을 하나라도 지었으면 넘긴다.
            string buildingId = GetNextBuildingId();
            if (buildingId.Length == 0 || progress.GetBuildingCount(buildingId) == 0)
            {
                return false;
            }

            Current++;
            return true;
        }

        public void DeclareKingdom()
        {
            // 엔딩은 건물이 아니라 마지막 연구로 열린다.
            Current = Chapter.Kingdom;
        }

        public void Restart()
        {
            // 환생하면 첫 이야기는 건너뛰고 첫 장부터 다시 간다.
            Current = Chapter.WitheredTree;
        }
    }
}
