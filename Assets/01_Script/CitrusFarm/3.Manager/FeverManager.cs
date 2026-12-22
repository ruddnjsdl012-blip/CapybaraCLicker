using System;
using CitrusFarm.Domain;

namespace CitrusFarm
{
    // 대풍년과 신들린 손을 켜고 끄는 싱글톤. 시간은 ProductionManager가 흘려 보낸다.
    public class FeverManager : SingletonBehaviour<FeverManager>
    {
        private Fever _fever;

        // 피버가 켜지거나 끝난 뒤 부른다.
        public event Action OnChanged;

        public double ProductionMultiplier => _fever.ProductionMultiplier;

        public double ClickMultiplier => _fever.ClickMultiplier;

        protected override void OnAwake()
        {
            // 저장하지 않는 상태라 늘 꺼진 채 시작한다.
            _fever = new Fever(FarmSession.Instance.Specs.Balance);
        }

        public bool IsActive(FeverKind kind)
        {
            // 화면이 게이지를 보일지 정할 때 쓴다.
            return _fever.IsActive(kind);
        }

        public double GetRemaining(FeverKind kind)
        {
            // 남은 초를 돌려준다.
            return _fever.GetRemaining(kind);
        }

        public float GetRemainingRatio(FeverKind kind)
        {
            // 게이지를 채울 비율을 돌려준다.
            return (float)_fever.GetRemainingRatio(kind);
        }

        public void Activate(FeverKind kind)
        {
            // 연구로 늘어난 시간만큼 켠다.
            _fever.Activate(kind, ProductionManager.Instance.Rates.FeverDuration);
            OnChanged?.Invoke();
        }

        public void Tick(double seconds)
        {
            // 이번에 끝난 피버가 있으면 알린다.
            if (_fever.Tick(seconds))
            {
                OnChanged?.Invoke();
            }
        }
    }
}
