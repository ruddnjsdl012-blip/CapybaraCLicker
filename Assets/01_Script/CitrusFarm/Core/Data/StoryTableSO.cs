using CitrusFarm.Domain;
using UnityEngine;

namespace CitrusFarm
{
    // 장마다 보여 줄 이야기를 담는 에셋.
    [CreateAssetMenu(fileName = "StoryTable", menuName = "CitrusFarm/Story Table")]
    public class StoryTableSO : ScriptableObject
    {
        [SerializeField] private StoryPage[] _pages;

        public StoryPage Find(Chapter chapter)
        {
            // 장에 맞는 이야기를 찾고 없으면 null을 돌려준다.
            foreach (StoryPage page in _pages)
            {
                if (page.Chapter == chapter)
                {
                    return page;
                }
            }

            return null;
        }
    }
}
