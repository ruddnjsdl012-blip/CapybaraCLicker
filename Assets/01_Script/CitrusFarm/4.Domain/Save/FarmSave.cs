using System.Collections.Generic;

namespace CitrusFarm.Domain
{
    // 서버에 저장하는 농장 진행 데이터. 새 농장은 모든 값이 기본값이다.
    public class FarmSave
    {
        public double Tangerines { get; set; }

        public double RunEarned { get; set; }

        public double LifetimeEarned { get; set; }

        public int Seeds { get; set; }

        public Dictionary<string, int> Buildings { get; set; } = new Dictionary<string, int>();

        public List<string> Researches { get; set; } = new List<string>();

        public List<string> Achievements { get; set; } = new List<string>();

        public Chapter Chapter { get; set; }

        public int ColdClicksLeft { get; set; }

        public bool ColdCleared { get; set; }

        public long Clicks { get; set; }

        public int YuzuCaught { get; set; }

        public int RebirthCount { get; set; }

        public int EndingCount { get; set; }

        public double RunSeconds { get; set; }

        public double BestRunSeconds { get; set; }
    }
}
