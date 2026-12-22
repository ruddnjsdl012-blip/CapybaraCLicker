using System.Collections.Generic;

namespace CitrusFarm.Domain
{
    // 건물, 연구, 보너스로 계산한 생산량. 피버와 한파는 여기에 곱해서 쓴다.
    public class ProductionRates
    {
        private readonly Dictionary<string, double> _perBuilding;

        public double PerSecond { get; }

        public double PerClick { get; }

        public double YuzuRate { get; }

        public double FeverDuration { get; }

        public ProductionRates(Dictionary<string, double> perBuilding, double perSecond, double perClick, double yuzuRate, double feverDuration)
        {
            // 계산기가 만든 값을 그대로 담는다.
            _perBuilding = perBuilding;
            PerSecond = perSecond;
            PerClick = perClick;
            YuzuRate = yuzuRate;
            FeverDuration = feverDuration;
        }

        // 건물 한 채가 1초에 만드는 귤.
        public double GetPerBuilding(string buildingId)
        {
            // 모르는 건물은 만들지 못한다.
            return _perBuilding.TryGetValue(buildingId, out double value) ? value : 0;
        }
    }
}
