using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

// 서버의 DTO 목록으로 Upgrade를 만드는 규칙과, 서버로 옮긴 값이 SO의 기획 값과 같은지 확인한다.
public class UpgradeSpecDataTests
{
    // 서버의 GET /tables/upgrade_spec이 돌려주는 다섯 종류의 JSON이다.
    private const string ServerJson = "{\"specs\":["
        + "{\"type\":\"AllPercent\",\"display_name\":\"황금 카피바라\",\"description_format\":\"모든 데미지 {0}%\",\"cost_currency_type\":\"Gem\",\"base_cost\":10,\"cost_growth_rate\":1.5,\"effect_per_level\":10,\"max_level\":10},"
        + "{\"type\":\"AutoFlat\",\"display_name\":\"오리 친구\",\"description_format\":\"오리 친구 데미지 {0}\",\"cost_currency_type\":\"Gold\",\"base_cost\":50,\"cost_growth_rate\":1.18,\"effect_per_level\":1,\"max_level\":100},"
        + "{\"type\":\"AutoPercent\",\"display_name\":\"카피바라 모자\",\"description_format\":\"오리 친구 데미지 {0}%\",\"cost_currency_type\":\"Gold\",\"base_cost\":200,\"cost_growth_rate\":1.22,\"effect_per_level\":5,\"max_level\":50},"
        + "{\"type\":\"ClickFlat\",\"display_name\":\"귤 간식\",\"description_format\":\"클릭 데미지 {0}\",\"cost_currency_type\":\"Gold\",\"base_cost\":10,\"cost_growth_rate\":1.15,\"effect_per_level\":1,\"max_level\":100},"
        + "{\"type\":\"ClickPercent\",\"display_name\":\"온천 힐링\",\"description_format\":\"클릭 데미지 {0}%\",\"cost_currency_type\":\"Gold\",\"base_cost\":100,\"cost_growth_rate\":1.2,\"effect_per_level\":5,\"max_level\":50}"
        + "]}";

    [Test]
    public void 서버_JSON의_기획_값은_SO의_기획_값과_같다()
    {
        // 준비: 서버 JSON과 프로젝트의 실제 SO 에셋을 읽는다.
        List<UpgradeSpecDTO> specs = CreateSpecs();
        UpgradeSpecTableSO table = AssetDatabase.LoadAssetAtPath<UpgradeSpecTableSO>("Assets/07_Data/UpgradeSpecTable.asset");

        // 확인: 종류 수가 같고, 종류마다 모든 값이 같다.
        Assert.That(specs.Count, Is.EqualTo(table.Specs.Count));
        foreach (IUpgradeSpecData expected in table.Specs)
        {
            IUpgradeSpecData actual = specs.Single(spec => spec.Type == expected.Type);
            Assert.That(actual.DisplayName, Is.EqualTo(expected.DisplayName));
            Assert.That(actual.DescriptionFormat, Is.EqualTo(expected.DescriptionFormat));
            Assert.That(actual.CostCurrencyType, Is.EqualTo(expected.CostCurrencyType));
            Assert.That(actual.BaseCost, Is.EqualTo(expected.BaseCost));
            Assert.That(actual.CostGrowthRate, Is.EqualTo(expected.CostGrowthRate));
            Assert.That(actual.EffectPerLevel, Is.EqualTo(expected.EffectPerLevel));
            Assert.That(actual.MaxLevel, Is.EqualTo(expected.MaxLevel));
        }
    }

    [Test]
    public void 서버_DTO로_만든_업그레이드는_서버_값으로_비용과_효과를_계산한다()
    {
        // 준비: 황금 카피바라(젬 10, 증가율 1.5, 레벨당 10)를 고른다.
        UpgradeSpecDTO spec = CreateSpecs().Single(item => item.Type == UpgradeType.AllPercent);

        // 실행: 레벨 2의 업그레이드를 만든다.
        Upgrade upgrade = new Upgrade(spec, 2);

        // 확인: 비용은 젬 10 × 1.5², 효과는 10 × 2다.
        Assert.That(upgrade.Cost.Type, Is.EqualTo(CurrencyType.Gem));
        Assert.That(upgrade.Cost.Amount, Is.EqualTo(22.5).Within(0.0001));
        Assert.That(upgrade.Effect, Is.EqualTo(20));
    }

    [TestCase("Unknown")]
    [TestCase("clickflat")]
    [TestCase("0")]
    [TestCase(null)]
    public void 모르는_업그레이드_이름이면_Upgrade가_예외로_알린다(string type)
    {
        // 준비: 종류만 모르는 이름으로 바꾼다.
        UpgradeSpecDTO spec = CreateSpecs()[0];
        spec.type = type;

        // 실행과 확인: 종류가 틀렸다는 예외를 던진다.
        ArgumentOutOfRangeException error = Assert.Throws<ArgumentOutOfRangeException>(() => new Upgrade(spec));
        Assert.That(error.Message, Does.Contain("정의되지 않은 업그레이드 종류"));
    }

    [TestCase("Silver")]
    [TestCase("gold")]
    [TestCase("Count")]
    [TestCase(null)]
    public void 모르는_비용_재화_이름이면_Upgrade가_예외로_알린다(string currencyType)
    {
        // 준비: 비용 재화만 모르는 이름으로 바꾼다.
        UpgradeSpecDTO spec = CreateSpecs()[0];
        spec.cost_currency_type = currencyType;

        // 실행과 확인: 비용 재화가 틀렸다는 예외를 던진다.
        ArgumentOutOfRangeException error = Assert.Throws<ArgumentOutOfRangeException>(() => new Upgrade(spec));
        Assert.That(error.Message, Does.Contain("비용 재화 종류"));
    }

    private static List<UpgradeSpecDTO> CreateSpecs()
    {
        // 서버 JSON과 같은 다섯 종류의 DTO를 만든다.
        return JsonUtility.FromJson<UpgradeSpecTableDTO>(ServerJson).specs;
    }
}
