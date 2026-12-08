using System;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

// 실제 보상 데이터와 잘못된 보상 표의 거부를 확인한다.
public class AttendanceRewardTableTests
{
    [TestCase(0)]
    [TestCase(Attendance.CycleLength + 1)]
    public void 보상_일차는_허용_범위를_벗어나면_인자_예외를_던진다(int day)
    {
        // 실제 표에서 범위 밖 일차를 찾으면 이름과 허용 범위를 알린다.
        AttendanceRewardTableSO table = AssetDatabase.LoadAssetAtPath<AttendanceRewardTableSO>("Assets/07_Data/AttendanceRewardTable.asset");
        ArgumentOutOfRangeException error = Assert.Throws<ArgumentOutOfRangeException>(() => table.GetReward(day));
        Assert.That(error.ParamName, Is.EqualTo("day"));
        Assert.That(error.ActualValue, Is.EqualTo(day));
        Assert.That(error.Message, Does.Contain("일차는 1~7이어야 합니다."));
    }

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

    [TestCase(6, CurrencyType.Gold, 100, "항목 수는 7개")]
    [TestCase(8, CurrencyType.Gold, 100, "항목 수는 7개")]
    [TestCase(7, CurrencyType.Gold, 0, "1일차: 수량")]
    [TestCase(7, CurrencyType.Gem, -1, "1일차: 수량")]
    [TestCase(7, CurrencyType.Gold, double.NaN, "1일차: 수량")]
    [TestCase(7, CurrencyType.Gold, double.PositiveInfinity, "1일차: 수량")]
    [TestCase(7, CurrencyType.Count, 100, "1일차: 보상 종류")]
    public void 잘못된_개수_종류_수량을_이유와_함께_거부한다(int count, CurrencyType type, double amount, string reason)
    {
        // 편집기 파일을 바꾸지 않고 임시 보상 표에 설정값을 넣는다.
        AttendanceRewardTableSO table = CreateTable(count, type, amount);
        try
        {
            InvalidOperationException error = Assert.Throws<InvalidOperationException>(table.Validate);
            Assert.That(error.Message, Does.Contain(reason));
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(table);
        }
    }

    [Test]
    public void 보상_표가_연결되지_않으면_그_이유를_알린다()
    {
        // 매니저에서 연결을 빠뜨렸을 때 보이는 검사를 호출한다.
        Assert.That(AttendanceRewardTableSO.Validate(null), Is.EqualTo(new[] { "AttendanceRewardTableSO가 연결되지 않았습니다." }));
    }

    [Test]
    public void 표의_개수와_보상_값이_틀리면_두_문제를_함께_알린다()
    {
        // 항목 수에 오류가 있어도 어느 칸을 고칠지 함께 알려 준다.
        AttendanceRewardTableSO table = CreateTable(6, CurrencyType.Gold, 0);
        try
        {
            Assert.That(AttendanceRewardTableSO.Validate(table), Has.Some.Contains("항목 수는 7개"));
            Assert.That(AttendanceRewardTableSO.Validate(table), Has.Some.Contains("1일차: 수량"));
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(table);
        }
    }

    [Test]
    public void 양수인_소수_보상은_반올림하지_않고_읽는다()
    {
        // 금액이 0보다 작거나 같은 경우와 양수 소수를 구별한다.
        AttendanceRewardTableSO table = CreateTable(Attendance.CycleLength, CurrencyType.Gem, 0.5);
        try
        {
            Assert.That(AttendanceRewardTableSO.Validate(table), Is.Empty);
            Assert.That(table.GetReward(1), Is.EqualTo(new Currency(CurrencyType.Gem, 0.5)));
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(table);
        }
    }

    [Test]
    public void 세_칸을_받은_상태에서는_다섯째가_아닌_넷째_보상을_읽는다()
    {
        // 실제 표의 4·5일차 금액이 같으므로 어느 칸을 읽었는지 구분되는 표를 준비한다.
        AttendanceRewardTableSO table = CreateTable(Attendance.CycleLength, CurrencyType.Gold, 100);
        try
        {
            var serialized = new SerializedObject(table);
            serialized.FindProperty("_rewards").GetArrayElementAtIndex(3).FindPropertyRelative("_amount").doubleValue = 40;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            DateTime today = new DateTime(2026, 3, 5);
            Attendance attendance = new Attendance(3, today.AddDays(-1));
            Assert.That(table.GetReward(attendance.GetClaimDay(today).Value), Is.EqualTo(new Currency(CurrencyType.Gold, 40)));
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(table);
        }
    }

    [Test]
    public void 사흘째_젬을_받으면_같은_날은_막히고_다음_날에는_골드를_읽는다()
    {
        // 받은 칸 수에서 실제로 읽는 보상 일차까지 확인한다.
        AttendanceRewardTableSO table = AssetDatabase.LoadAssetAtPath<AttendanceRewardTableSO>("Assets/07_Data/AttendanceRewardTable.asset");
        DateTime today = new DateTime(2026, 3, 5);
        Attendance attendance = new Attendance(2, today.AddDays(-3));
        Assert.That(table.GetReward(attendance.GetClaimDay(today).Value), Is.EqualTo(new Currency(CurrencyType.Gem, 5)));
        Assert.That(attendance.TryClaim(today), Is.True);
        Assert.That(attendance.GetClaimDay(today), Is.Null);
        Assert.That(table.GetReward(attendance.GetClaimDay(today.AddDays(1)).Value), Is.EqualTo(new Currency(CurrencyType.Gold, 100)));
    }

    private static AttendanceRewardTableSO CreateTable(int count, CurrencyType type, double amount)
    {
        // 프로젝트의 ScriptableObject에 손대지 않고 직렬화 필드만 채운다.
        AttendanceRewardTableSO table = ScriptableObject.CreateInstance<AttendanceRewardTableSO>();
        var serialized = new SerializedObject(table);
        SerializedProperty rewards = serialized.FindProperty("_rewards");
        rewards.arraySize = count;
        for (int i = 0; i < count; i++)
        {
            SerializedProperty reward = rewards.GetArrayElementAtIndex(i);
            reward.FindPropertyRelative("_type").enumValueIndex = (int)type;
            reward.FindPropertyRelative("_amount").doubleValue = amount;
        }

        serialized.ApplyModifiedPropertiesWithoutUndo();
        return table;
    }
}
