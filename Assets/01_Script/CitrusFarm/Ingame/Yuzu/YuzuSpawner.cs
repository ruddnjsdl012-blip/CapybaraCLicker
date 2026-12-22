using System;
using CitrusFarm.Domain;
using UnityEngine;
using Random = UnityEngine.Random;

namespace CitrusFarm
{
    // 황금 유자를 알맞은 때에 나타나게 하고, 잡으면 보상을 주는 클래스.
    public class YuzuSpawner : MonoBehaviour
    {
        [SerializeField] private GoldenYuzu _yuzu;
        [SerializeField] private ParticleSystem _catchParticle;

        [Header("나타나는 범위 (상점 화면에 가리지 않는 곳)")]
        [SerializeField] private Vector2 _min = new Vector2(-8.4f, -2.8f);
        [SerializeField] private Vector2 _max = new Vector2(2.4f, 2.6f);

        private readonly CatchYuzuUseCase _catchYuzu = new CatchYuzuUseCase();
        private YuzuRule _rule;
        private float _secondsToAppear;
        private bool _isWaiting;

        // 잡았을 때 무엇이 나왔는지 알린다.
        public event Action<FeverKind, Currency> OnCaught;

        private void Start()
        {
            // 규칙을 만들고 첫 유자를 기다린다.
            _rule = new YuzuRule(FarmSession.Instance.Specs.Balance, new SystemRandom());
            _yuzu.OnCaught += HandleCaught;
            _yuzu.OnMissed += WaitNext;
            WaitNext();
        }

        private void Update()
        {
            // 첫 이야기를 보는 동안과 이미 나와 있을 때는 시간을 세지 않는다.
            if (!_isWaiting || StoryManager.Instance.Current == Chapter.None)
            {
                return;
            }

            _secondsToAppear -= Time.deltaTime;
            if (_secondsToAppear > 0f)
            {
                return;
            }

            // 정한 범위 안의 아무 곳에나 나타나게 한다.
            _isWaiting = false;
            var position = new Vector2(Random.Range(_min.x, _max.x), Random.Range(_min.y, _max.y));
            _yuzu.Appear(position, (float)FarmSession.Instance.Specs.Balance.YuzuLifetime);
            AudioManager.Instance.Play(SoundId.YuzuAppear, 0f, 0.6f);
        }

        private void HandleCaught(Vector2 position)
        {
            // 보상을 주고 연출을 재생한 뒤 다음 유자를 기다린다.
            (FeverKind kind, Currency windfall) = _catchYuzu.Execute(_rule);
            _catchParticle.transform.position = position;
            _catchParticle.Emit(30);
            AudioManager.Instance.Play(SoundId.YuzuCatch);
            OnCaught?.Invoke(kind, windfall);
            WaitNext();
        }

        private void WaitNext()
        {
            // 연구로 빨라진 만큼 짧게 기다린다.
            _secondsToAppear = (float)_rule.GetNextInterval(ProductionManager.Instance.Rates.YuzuRate);
            _isWaiting = true;
        }
    }
}
