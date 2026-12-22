using System;
using CitrusFarm.Domain;

namespace CitrusFarm
{
    // 이야기의 장과 한파를 진행시키는 싱글톤.
    public class StoryManager : SingletonBehaviour<StoryManager>, ISaveSection
    {
        private StoryProgress _progress;

        // 새 장이 시작된 뒤 부른다.
        public event Action<Chapter> OnChapterStarted;

        // 한파가 시작되거나, 데워지거나, 끝난 뒤 부른다.
        public event Action OnColdChanged;

        // 한파를 이겨 냈을 때 부른다.
        public event Action OnColdCleared;

        public Chapter Current => _progress.Current;

        public ColdWave ColdWave { get; private set; }

        protected override void OnAwake()
        {
            // 저장된 장과 한파의 상태로 시작한다.
            FarmSave save = FarmSession.Instance.Player.Save;
            _progress = new StoryProgress(save.Chapter);
            ColdWave = new ColdWave(FarmSession.Instance.Specs.Balance, save.ColdClicksLeft, save.ColdCleared);
        }

        private void Start()
        {
            // 건물을 지을 때마다 다음 장으로 넘어가는지 본다.
            BuildingManager.Instance.OnChanged += HandleBuildingChanged;
        }

        // 다음 장을 여는 건물의 이름표. 없으면 빈 글자다.
        public string GetNextBuildingId()
        {
            // 목표 안내 화면이 읽는다.
            return _progress.GetNextBuildingId();
        }

        public void TryAdvance()
        {
            // 한꺼번에 여러 장의 조건을 채웠어도 차례로 모두 알린다.
            while (_progress.TryAdvance(StatisticsManager.Instance))
            {
                // 한파의 장이면 이야기와 함께 한파를 시작한다.
                if (Current == Chapter.ColdWave)
                {
                    ColdWave.Start();
                    OnColdChanged?.Invoke();
                }

                OnChapterStarted?.Invoke(Current);
            }
        }

        public void Warm()
        {
            // 한파가 아니면 할 일이 없다.
            if (!ColdWave.IsActive)
            {
                return;
            }

            // 한 번 데우고, 이번에 끝났으면 따로 알린다.
            bool isCleared = ColdWave.Warm();
            OnColdChanged?.Invoke();
            if (isCleared)
            {
                OnColdCleared?.Invoke();
            }
        }

        public void DeclareKingdom()
        {
            // 마지막 장으로 넘기고 알린다.
            _progress.DeclareKingdom();
            OnChapterStarted?.Invoke(Current);
        }

        public void Restart()
        {
            // 환생하면 첫 장과 한파를 처음으로 돌린다.
            _progress.Restart();
            ColdWave.Reset();
            OnColdChanged?.Invoke();
            OnChapterStarted?.Invoke(Current);
        }

        public void WriteTo(FarmSave save)
        {
            // 지금 장과 한파의 상태를 적는다.
            save.Chapter = Current;
            save.ColdClicksLeft = ColdWave.ClicksLeft;
            save.ColdCleared = ColdWave.IsCleared;
        }

        private void HandleBuildingChanged(IReadOnlyBuilding building)
        {
            // 건물이 조건이므로 지을 때만 확인하면 된다.
            TryAdvance();
        }
    }
}
