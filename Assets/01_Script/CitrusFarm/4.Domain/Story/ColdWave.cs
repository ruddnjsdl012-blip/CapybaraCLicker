using System;

namespace CitrusFarm.Domain
{
    // 한파. 생산을 절반으로 떨어뜨리고, 카피바라를 여러 번 눌러 마을을 데우면 끝난다.
    public class ColdWave
    {
        private readonly FarmBalance _balance;

        public int ClicksLeft { get; private set; }

        // 이번 농장에서 한파를 이겨 냈는지.
        public bool IsCleared { get; private set; }

        public bool IsActive => ClicksLeft > 0;

        // 한파 동안 생산에 곱하는 값.
        public double ProductionMultiplier => IsActive ? _balance.ColdProductionRatio : 1;

        // 이겨 낸 뒤 계속 곱하는 값.
        public double RewardMultiplier => IsCleared ? _balance.ColdRewardMultiplier : 1;

        // 마을이 데워진 정도. 0에서 1까지 오른다.
        public double WarmthRatio => 1 - (double)ClicksLeft / _balance.ColdRequiredClicks;

        public ColdWave(FarmBalance balance, int clicksLeft, bool isCleared)
        {
            // 기획 값이 줄었을 수 있으므로 필요한 횟수를 넘지 않게 맞춘다.
            _balance = balance ?? throw new ArgumentNullException(nameof(balance));
            ClicksLeft = Math.Min(Math.Max(0, clicksLeft), balance.ColdRequiredClicks);
            IsCleared = isCleared;
        }

        public void Start()
        {
            // 이미 이겨 냈으면 다시 오지 않는다.
            if (!IsCleared)
            {
                ClicksLeft = _balance.ColdRequiredClicks;
            }
        }

        // 한 번 데우고, 이번에 한파가 끝났으면 true를 돌려준다.
        public bool Warm()
        {
            // 한파가 아니면 아무 일도 없다.
            if (!IsActive)
            {
                return false;
            }

            ClicksLeft--;
            IsCleared = ClicksLeft == 0;
            return IsCleared;
        }

        public void Reset()
        {
            // 환생하면 새 농장에 다시 한파가 온다.
            ClicksLeft = 0;
            IsCleared = false;
        }
    }
}
