using System;

namespace CitrusFarm.Domain
{
    // System.Random으로 난수를 뽑는 실제 구현.
    public class SystemRandom : IRandom
    {
        private readonly Random _random = new Random();

        public double NextDouble()
        {
            // 0 이상 1 미만의 값을 그대로 돌려준다.
            return _random.NextDouble();
        }
    }
}
