using System;

namespace CitrusFarm.Domain
{
    // 환생하면 받을 황금 씨앗과, 씨앗이 생산을 늘리는 배수를 정하는 규칙.
    public class RebirthRule
    {
        private readonly FarmBalance _balance;

        public RebirthRule(FarmBalance balance)
        {
            // 씨앗 기준값을 읽을 밸런스를 기억한다.
            _balance = balance;
        }

        public int GetSeeds(double runEarned)
        {
            // 모은 귤의 제곱근만큼 준다. 두 배로 받으려면 네 배를 모아야 한다.
            return (int)Math.Min(int.MaxValue / 2, Math.Floor(Math.Sqrt(Math.Max(0, runEarned) / _balance.RebirthUnit)));
        }

        // 씨앗을 하나 더 받으려면 이번 농장에서 모두 얼마를 모아야 하는지.
        public double GetNextGoal(double runEarned)
        {
            // 다음 씨앗 수의 제곱에 기준값을 곱한다.
            double next = GetSeeds(runEarned) + 1;
            return next * next * _balance.RebirthUnit;
        }

        public double GetMultiplier(double seeds)
        {
            // 씨앗 하나마다 생산이 같은 비율로 는다.
            return 1 + seeds * _balance.SeedBonus;
        }
    }
}
