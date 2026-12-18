using System;
using System.Collections.Generic;

// 업그레이드 기획 값 한 줄. 필드 이름을 JSON 키와 같게 짓는다
[Serializable]
public class UpgradeSpecDTO : IUpgradeSpecData
{
    public string type;
    public string display_name;
    public string description_format;
    public string cost_currency_type;
    public double base_cost;
    public double cost_growth_rate;
    public double effect_per_level;
    public int max_level;

    // "ClickFlat" 같은 글자를 업그레이드 종류로 바꾼다. 모르는 이름이면 없는 종류(-1)를 돌려주고, Upgrade가 예외로 알린다
    public UpgradeType Type => type != null && Enum.IsDefined(typeof(UpgradeType), type)
        ? (UpgradeType)Enum.Parse(typeof(UpgradeType), type)
        : (UpgradeType)(-1);

    public string DisplayName => display_name;

    public string DescriptionFormat => description_format;

    // "Gold" 같은 글자를 재화 종류로 바꾼다. 모르는 이름이면 Count를 돌려주고, Upgrade가 예외로 알린다
    public CurrencyType CostCurrencyType => cost_currency_type != null && Enum.IsDefined(typeof(CurrencyType), cost_currency_type)
        ? (CurrencyType)Enum.Parse(typeof(CurrencyType), cost_currency_type)
        : CurrencyType.Count;

    public double BaseCost => base_cost;

    public double CostGrowthRate => cost_growth_rate;

    public double EffectPerLevel => effect_per_level;

    public int MaxLevel => max_level;
}

// 업그레이드 기획 값 테이블 전체. 서버가 specs라는 이름으로 보낸 목록이 담긴다
[Serializable]
public class UpgradeSpecTableDTO
{
    public List<UpgradeSpecDTO> specs;
}
