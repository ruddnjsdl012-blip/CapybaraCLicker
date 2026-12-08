using System;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

// 실제 보상 데이터와 잘못된 보상 표의 거부를 확인한다.
public class AttendanceRewardTableTests
{
    [Test]
    public void 교안의_일차별_보상을_읽는다()
    {
        // 프로젝트에 연결할 실제 에셋을 읽는다.
        AttendanceRewardTableSO table = AssetDatabase.LoadAssetAtPath<AttendanceRewardTableSO>("Assets/07_Data/AttendanceRewardTable.asset");
        Assert.That(table, Is.Not.Null);
        Assert.DoesNotThrow(table.Validate);
        Currency[] expected = {
            new Currency(CurrencyType.Gold, 100), new Currency(CurrencyType.Gold, 100), new Currency(CurrencyType.Gem, 5),
            new Currency(CurrencyType.Gold, 100), new Currency(CurrencyType.Gold, 100), new Currency(CurrencyType.Gem, 5),
            new Currency(CurrencyType.Gem, 100)
        };

        // 일차 번호에 맞는 재화와 수량을 비교한다.
        for (int day = 1; day <= expected.Length; day++)
        {
            Assert.That(table.GetReward(day), Is.EqualTo(expected[day - 1]));
        }
    }

    [TestCase(6, 0, 100)]
    [TestCase(8, 0, 100)]
    [TestCase(7, 0, 0)]
    [TestCase(7, 1, -1)]
    [TestCase(7, (int)CurrencyType.Count, 100)]
    public void 잘못된_개수_종류_수량을_거부한다(int count, int type, int amount)
    {
        // 편집기 파일을 바꾸지 않고 임시 보상 표에 설정값을 넣는다.
        AttendanceRewardTableSO table = ScriptableObject.CreateInstance<AttendanceRewardTableSO>();
        try
        {
            string entry = $"{{\"_type\":{type},\"_amount\":{amount}}}";
            string json = "{\"_rewards\":[" + string.Join(",", Enumerable.Repeat(entry, count)) + "]}";
            JsonUtility.FromJsonOverwrite(json, table);
            Assert.Throws<InvalidOperationException>(table.Validate);
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(table);
        }
    }
}
