using System;

namespace CitrusFarm.Domain
{
    // 대풍년과 신들린 손의 남은 시간을 들고 배수를 알려 주는 엔티티.
    public class Fever
    {
        private readonly FarmBalance _balance;
        private readonly double[] _remaining = new double[2];
        private readonly double[] _durations = new double[2];

        public double ProductionMultiplier => IsActive(FeverKind.Harvest) ? _balance.HarvestMultiplier : 1;

        public double ClickMultiplier => IsActive(FeverKind.Hand) ? _balance.HandMultiplier : 1;

        public Fever(FarmBalance balance)
        {
            // 배수와 기본 시간을 읽을 밸런스를 기억한다.
            _balance = balance ?? throw new ArgumentNullException(nameof(balance));
        }

        public bool IsActive(FeverKind kind)
        {
            // 바로 끝나는 유자 벼락은 켜져 있을 수 없다.
            return kind != FeverKind.Windfall && _remaining[(int)kind] > 0;
        }

        public double GetRemaining(FeverKind kind)
        {
            // 남은 시간을 초로 돌려준다.
            return kind == FeverKind.Windfall ? 0 : _remaining[(int)kind];
        }

        // 남은 시간의 비율. 게이지를 채우는 데 쓴다.
        public double GetRemainingRatio(FeverKind kind)
        {
            // 켜져 있지 않으면 0이다.
            return IsActive(kind) ? _remaining[(int)kind] / _durations[(int)kind] : 0;
        }

        public void Activate(FeverKind kind, double durationMultiplier)
        {
            // 유자 벼락은 시간이 없으므로 켜지 않는다.
            if (kind == FeverKind.Windfall)
            {
                return;
            }

            // 이미 켜져 있으면 시간을 더하지 않고 더 긴 쪽으로 다시 채운다.
            double baseDuration = kind == FeverKind.Harvest ? _balance.HarvestDuration : _balance.HandDuration;
            double duration = baseDuration * durationMultiplier;
            _remaining[(int)kind] = Math.Max(_remaining[(int)kind], duration);
            _durations[(int)kind] = _remaining[(int)kind];
        }

        // 시간을 흘려 보내고, 이번에 끝난 피버가 있으면 true를 돌려준다.
        public bool Tick(double deltaSeconds)
        {
            // 두 피버의 시간을 각각 줄인다.
            bool ended = false;
            for (int i = 0; i < _remaining.Length; i++)
            {
                if (_remaining[i] <= 0)
                {
                    continue;
                }

                _remaining[i] = Math.Max(0, _remaining[i] - deltaSeconds);
                ended |= _remaining[i] <= 0;
            }

            return ended;
        }
    }
}
