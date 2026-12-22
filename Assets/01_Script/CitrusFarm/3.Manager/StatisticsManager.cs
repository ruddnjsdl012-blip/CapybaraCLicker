using System;
using CitrusFarm.Domain;

namespace CitrusFarm
{
    // 클릭, 누적 귤, 플레이 시간을 세고, 업적과 이야기가 읽을 진행 상황을 알려 주는 싱글톤.
    public class StatisticsManager : SingletonBehaviour<StatisticsManager>, ISaveSection, IFarmProgress
    {
        private FarmStatistics _statistics;

        public double Clicks => _statistics.Clicks;

        public double RunEarned => _statistics.RunEarned;

        public double LifetimeEarned => _statistics.LifetimeEarned;

        public double RunSeconds => _statistics.RunSeconds;

        public double BestRunSeconds => _statistics.BestRunSeconds;

        // 이번에 왕국을 선포한 순간까지 걸린 시간. 엔딩 화면이 읽는다.
        public double EndingSeconds { get; private set; }

        public int YuzuCaught => _statistics.YuzuCaught;

        public int EndingCount => _statistics.EndingCount;

        public int RebirthCount => _statistics.RebirthCount;

        public int TotalBuildingCount => BuildingManager.Instance.TotalCount;

        public int DoneResearchCount => ResearchManager.Instance.Book.DoneIds.Count;

        protected override void OnAwake()
        {
            // 저장된 기록으로 시작한다.
            _statistics = new FarmStatistics(FarmSession.Instance.Player.Save);
        }

        private void Start()
        {
            // 귤을 벌 때마다 누적 기록에 더한다.
            CurrencyManager.Instance.OnEarned += _statistics.AddEarned;
        }

        public int GetBuildingCount(string buildingId)
        {
            // 건물 매니저의 수를 그대로 알려 준다.
            return BuildingManager.Instance.GetCount(buildingId);
        }

        public void AddClick()
        {
            // 직접 딴 횟수를 센다.
            _statistics.AddClick();
        }

        public void AddYuzu()
        {
            // 잡은 황금 유자를 센다.
            _statistics.AddYuzu();
        }

        public void AddTime(double seconds)
        {
            // 켜 둔 시간을 더한다.
            _statistics.AddTime(seconds);
        }

        public void RecordEnding()
        {
            // 엔딩 기록을 남기고, 이야기를 읽는 동안 늘어나지 않게 걸린 시간을 따로 둔다.
            _statistics.RecordEnding();
            EndingSeconds = RunSeconds;
        }

        public void RecordRebirth()
        {
            // 환생 기록을 남기고 이번 농장의 기록을 비운다.
            _statistics.RecordRebirth();
        }

        public void WriteTo(FarmSave save)
        {
            // 모든 기록을 적는다.
            save.Clicks = _statistics.Clicks;
            save.RunEarned = RunEarned;
            save.LifetimeEarned = LifetimeEarned;
            save.YuzuCaught = YuzuCaught;
            save.RebirthCount = RebirthCount;
            save.EndingCount = EndingCount;
            save.RunSeconds = Math.Round(RunSeconds, 1);
            save.BestRunSeconds = Math.Round(BestRunSeconds, 1);
        }
    }
}
