namespace CitrusFarm.Domain
{
    // 클릭, 누적 귤, 플레이 시간처럼 계속 세는 기록을 들고 있는 엔티티.
    public class FarmStatistics
    {
        public long Clicks { get; private set; }

        public double RunEarned { get; private set; }

        public double LifetimeEarned { get; private set; }

        public int YuzuCaught { get; private set; }

        public int RebirthCount { get; private set; }

        public int EndingCount { get; private set; }

        // 이번 농장을 시작한 뒤 게임을 켜 둔 시간(초).
        public double RunSeconds { get; private set; }

        // 가장 빨리 왕국을 세운 시간(초). 아직 없으면 0이다.
        public double BestRunSeconds { get; private set; }

        public FarmStatistics(FarmSave save)
        {
            // 저장 데이터의 기록으로 시작한다.
            Clicks = save.Clicks;
            RunEarned = save.RunEarned;
            LifetimeEarned = save.LifetimeEarned;
            YuzuCaught = save.YuzuCaught;
            RebirthCount = save.RebirthCount;
            EndingCount = save.EndingCount;
            RunSeconds = save.RunSeconds;
            BestRunSeconds = save.BestRunSeconds;
        }

        public void AddClick()
        {
            // 직접 딴 횟수를 센다.
            Clicks++;
        }

        public void AddEarned(double amount)
        {
            // 이번 농장과 전체 기록에 함께 더한다.
            RunEarned += amount;
            LifetimeEarned += amount;
        }

        public void AddYuzu()
        {
            // 잡은 황금 유자를 센다.
            YuzuCaught++;
        }

        public void AddTime(double seconds)
        {
            // 켜 둔 시간을 더한다.
            RunSeconds += seconds;
        }

        public void RecordEnding()
        {
            // 엔딩 횟수를 세고 가장 빠른 기록을 남긴다.
            EndingCount++;
            if (BestRunSeconds <= 0 || RunSeconds < BestRunSeconds)
            {
                BestRunSeconds = RunSeconds;
            }
        }

        public void RecordRebirth()
        {
            // 환생을 세고 이번 농장의 기록만 처음으로 돌린다.
            RebirthCount++;
            RunEarned = 0;
            RunSeconds = 0;
        }
    }
}
