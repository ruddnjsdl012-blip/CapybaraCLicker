using System;
using CitrusFarm.Domain;
using UnityEngine;

namespace CitrusFarm
{
    // 생산량을 계산해 두고, 시간이 흐른 만큼 귤을 더하는 싱글톤.
    public class ProductionManager : SingletonBehaviour<ProductionManager>
    {
        // 귤을 더하는 간격. 매 프레임 더하면 화면 갱신이 불필요하게 잦아진다.
        private const double TickSeconds = 0.1;

        // 이보다 오래 멈췄으면 브라우저 탭을 숨겼다가 돌아온 것으로 본다.
        private const double HiddenSeconds = 1;

        private ProductionCalculator _calculator;
        private RebirthRule _rebirthRule;
        private double _lastTime;

        // 생산량을 다시 계산한 뒤 부른다.
        public event Action OnRatesChanged;

        // 피버와 한파를 곱하기 전의 생산량.
        public ProductionRates Rates { get; private set; }

        public double CurrentPerSecond => Rates.PerSecond * FeverManager.Instance.ProductionMultiplier * StoryManager.Instance.ColdWave.ProductionMultiplier;

        public double CurrentPerClick => Rates.PerClick * FeverManager.Instance.ClickMultiplier;

        protected override void OnAwake()
        {
            // 계산에 쓸 규칙을 만든다.
            FarmBalance balance = FarmSession.Instance.Specs.Balance;
            _calculator = new ProductionCalculator(balance);
            _rebirthRule = new RebirthRule(balance);
            _lastTime = Time.realtimeSinceStartupAsDouble;
        }

        private void Start()
        {
            // 생산량을 바꾸는 일이 생기면 다시 계산한다.
            BuildingManager.Instance.OnChanged += HandleBuildingChanged;
            ResearchManager.Instance.OnChanged += Refresh;
            AchievementManager.Instance.OnAchieved += HandleAchieved;
            CurrencyManager.Instance.OnChanged += HandleCurrencyChanged;
            StoryManager.Instance.OnColdChanged += Refresh;
            Refresh();
        }

        private void Update()
        {
            // 탭을 숨기면 프레임 시간이 잘리므로 실제로 흐른 시간을 쓴다.
            double now = Time.realtimeSinceStartupAsDouble;
            double elapsed = (now - _lastTime) * Time.timeScale;
            if (elapsed < TickSeconds)
            {
                return;
            }

            // 탭을 숨긴 동안에는 피버 없이 기본 생산만 준다.
            _lastTime = now;
            bool wasHidden = elapsed > HiddenSeconds * Math.Max(1, Time.timeScale);
            double perSecond = wasHidden ? Rates.PerSecond * StoryManager.Instance.ColdWave.ProductionMultiplier : CurrentPerSecond;
            CurrencyManager.Instance.Add(Currency.Tangerines(perSecond * elapsed));

            // 피버와 플레이 시간도 같은 시간만큼 흘려 보낸다.
            FeverManager.Instance.Tick(elapsed);
            StatisticsManager.Instance.AddTime(elapsed);
        }

        public void Refresh()
        {
            // 건물, 연구, 보너스를 모아 한 번에 계산한다.
            var bonus = new ProductionBonus(
                AchievementManager.Instance.Book.TotalBonus,
                _rebirthRule.GetMultiplier(CurrencyManager.Instance.Get(CurrencyType.GoldenSeed).Amount),
                StoryManager.Instance.ColdWave.RewardMultiplier);
            Rates = _calculator.Calculate(BuildingManager.Instance.Buildings, ResearchManager.Instance.Book, bonus);
            OnRatesChanged?.Invoke();
        }

        private void HandleBuildingChanged(IReadOnlyBuilding building)
        {
            // 어떤 건물이든 전체를 다시 계산한다.
            Refresh();
        }

        private void HandleAchieved(AchievementSpec spec)
        {
            // 업적 보너스가 늘었으니 다시 계산한다.
            Refresh();
        }

        private void HandleCurrencyChanged(CurrencyType type)
        {
            // 씨앗이 바뀌었을 때만 생산량이 달라진다.
            if (type == CurrencyType.GoldenSeed)
            {
                Refresh();
            }
        }
    }
}
