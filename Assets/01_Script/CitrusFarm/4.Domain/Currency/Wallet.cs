using System.Collections.Generic;

namespace CitrusFarm.Domain
{
    // 재화마다 잔액을 들고 있는 지갑 엔티티.
    public class Wallet
    {
        private readonly Dictionary<CurrencyType, Currency> _balances = new Dictionary<CurrencyType, Currency>();

        public Currency Get(CurrencyType type)
        {
            // 넣은 적이 없는 재화는 0이다.
            return _balances.TryGetValue(type, out Currency balance) ? balance : new Currency(type, 0);
        }

        public void Set(Currency balance)
        {
            // 불러온 값이나 환생 뒤의 값으로 바꾼다.
            _balances[balance.Type] = balance;
        }

        public void Add(Currency amount)
        {
            // 지금 잔액에 더한다.
            _balances[amount.Type] = Get(amount.Type) + amount;
        }

        public bool CanAfford(Currency cost)
        {
            // 잔액이 비용 이상인지 본다.
            return Get(cost.Type) >= cost;
        }

        public bool TrySpend(Currency cost)
        {
            // 모자라면 아무것도 바꾸지 않는다.
            if (!CanAfford(cost))
            {
                return false;
            }

            _balances[cost.Type] = Get(cost.Type) - cost;
            return true;
        }
    }
}
