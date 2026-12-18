// 업그레이드 한 줄의 기획 값이 지키는 약속. SO의 기획 값(UpgradeSpec)과 서버의 DTO(UpgradeSpecDTO)가 함께 지킨다.
public interface IUpgradeSpecData
{
    UpgradeType Type { get; }

    string DisplayName { get; }

    // 효과 수치를 {0}에 넣어 쓰는 설명 형식.
    string DescriptionFormat { get; }

    CurrencyType CostCurrencyType { get; }

    double BaseCost { get; }

    double CostGrowthRate { get; }

    double EffectPerLevel { get; }

    int MaxLevel { get; }
}
