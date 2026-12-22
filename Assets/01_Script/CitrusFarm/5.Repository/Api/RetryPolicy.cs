using System;
using System.Threading;
using CitrusFarm.Domain;
using Cysharp.Threading.Tasks;

namespace CitrusFarm.Infrastructure
{
    // 잠깐 끊긴 요청을 몇 번, 얼마 뒤에 다시 보낼지 정하는 규칙.
    public class RetryPolicy
    {
        private const double FirstDelaySeconds = 0.5;
        private const double JitterRatio = 0.3;

        private readonly IRandom _random;
        private readonly Func<TimeSpan, CancellationToken, UniTask> _delay;

        // 처음 보내는 것까지 더한 횟수.
        public int MaxAttempts { get; }

        public RetryPolicy(IRandom random, int maxAttempts = 3, Func<TimeSpan, CancellationToken, UniTask> delay = null)
        {
            // 기다리는 방법을 받지 않았으면 게임 시간과 관계없이 실제로 기다린다.
            _random = random;
            MaxAttempts = maxAttempts;
            _delay = delay ?? ((time, token) => UniTask.Delay(time, DelayType.UnscaledDeltaTime, cancellationToken: token));
        }

        public TimeSpan GetDelay(int failedAttempts)
        {
            // 실패할 때마다 두 배로 늘리고, 여러 게임이 한꺼번에 몰리지 않게 조금씩 어긋나게 한다.
            double seconds = FirstDelaySeconds * Math.Pow(2, failedAttempts - 1);
            return TimeSpan.FromSeconds(seconds * (1 + JitterRatio * _random.NextDouble()));
        }

        public UniTask WaitAsync(int failedAttempts, CancellationToken cancellationToken)
        {
            // 정한 시간만큼 기다린다.
            return _delay(GetDelay(failedAttempts), cancellationToken);
        }
    }
}
