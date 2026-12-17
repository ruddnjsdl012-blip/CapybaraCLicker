using System.Collections.Generic;

// 서버와 한 번에 주고받는 진행 데이터. 필드 이름을 JSON 키와 같게 짓는다
public class PlayerData
{
    // 재화 종류를 키로 잔액을 담는다
    public Dictionary<CurrencyType, double> currencies = new Dictionary<CurrencyType, double>();

    // 업그레이드 종류를 키로 레벨을 담는다
    public Dictionary<UpgradeType, int> upgrades = new Dictionary<UpgradeType, int>();
}
