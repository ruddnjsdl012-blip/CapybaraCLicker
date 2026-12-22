using CitrusFarm.Domain;

namespace CitrusFarm
{
    // 황금 유자를 잡아 피버나 귤을 받는 일을 맡는 유스케이스.
    public class CatchYuzuUseCase
    {
        // 무엇이 나왔는지와, 유자 벼락이면 받은 귤을 돌려준다.
        public (FeverKind Kind, Currency Windfall) Execute(YuzuRule rule)
        {
            // 잡은 수를 세고 종류를 뽑는다.
            StatisticsManager.Instance.AddYuzu();
            FeverKind kind = rule.PickKind();
            if (kind != FeverKind.Windfall)
            {
                FeverManager.Instance.Activate(kind);
                return (kind, Currency.Tangerines(0));
            }

            // 유자 벼락은 귤을 바로 준다.
            Currency windfall = rule.GetWindfall(CurrencyManager.Instance.Get(CurrencyType.Tangerine), ProductionManager.Instance.Rates.PerSecond);
            CurrencyManager.Instance.Add(windfall);
            return (kind, windfall);
        }
    }
}
