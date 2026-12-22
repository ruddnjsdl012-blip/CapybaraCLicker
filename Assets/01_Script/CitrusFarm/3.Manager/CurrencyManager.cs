using System;
using CitrusFarm.Domain;

namespace CitrusFarm
{
    // 귤과 황금 씨앗을 들고, 바뀌면 알리는 싱글톤.
    public class CurrencyManager : SingletonBehaviour<CurrencyManager>, ISaveSection
    {
        private readonly Wallet _wallet = new Wallet();

        // 재화가 바뀐 뒤 부른다.
        public event Action<CurrencyType> OnChanged;

        // 귤을 새로 벌었을 때 번 양을 알린다.
        public event Action<double> OnEarned;

        protected override void OnAwake()
        {
            // 저장된 잔액으로 시작한다.
            FarmSave save = FarmSession.Instance.Player.Save;
            _wallet.Set(Currency.Tangerines(save.Tangerines));
            _wallet.Set(Currency.Seeds(save.Seeds));
        }

        public Currency Get(CurrencyType type)
        {
            // 지금 잔액을 돌려준다.
            return _wallet.Get(type);
        }

        public bool CanAfford(Currency cost)
        {
            // 살 수 있는지만 확인한다.
            return _wallet.CanAfford(cost);
        }

        public void Add(Currency amount)
        {
            // 더할 것이 없으면 알리지 않는다.
            if (amount.Amount <= 0)
            {
                return;
            }

            // 잔액에 더하고, 귤이면 누적 기록에도 알린다.
            _wallet.Add(amount);
            if (amount.Type == CurrencyType.Tangerine)
            {
                OnEarned?.Invoke(amount.Amount);
            }

            OnChanged?.Invoke(amount.Type);
        }

        public bool TrySpend(Currency cost)
        {
            // 모자라면 아무것도 바꾸지 않는다.
            if (!_wallet.TrySpend(cost))
            {
                return false;
            }

            OnChanged?.Invoke(cost.Type);
            return true;
        }

        public void ResetTangerines()
        {
            // 환생하면 귤만 비우고 씨앗은 남긴다.
            _wallet.Set(Currency.Tangerines(0));
            OnChanged?.Invoke(CurrencyType.Tangerine);
        }

        public void WriteTo(FarmSave save)
        {
            // 잔액을 저장 데이터에 적는다.
            save.Tangerines = Get(CurrencyType.Tangerine).Amount;
            save.Seeds = (int)Get(CurrencyType.GoldenSeed).Amount;
        }
    }
}
