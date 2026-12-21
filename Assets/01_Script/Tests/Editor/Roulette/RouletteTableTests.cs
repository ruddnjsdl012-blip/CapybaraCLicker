using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

// 룰렛 칸 값과 룰렛 표의 6칸 보정, 데이터 오류 경고를 확인한다.
public class RouletteTableTests
{
    private const string TableAssetPath = "Assets/07_Data/RouletteTable.asset";

    // 기본 6개 항목과 벌칙 6개 항목의 수량과 가중치다. 종류는 모두 젬이다.
    private static readonly double[] DefaultAmounts = { 1, 2, 3, 5, 10, 30 };
    private static readonly double[] DefaultWeights = { 35, 25, 20, 12, 6, 2 };
    private static readonly double[] PenaltyAmounts = { 0, -5, 0, -1, -10, -30 };

    // 수량 1~8, 가중치 모두 10인 8개 항목이다.
    private static readonly double[] EightAmounts = { 1, 2, 3, 4, 5, 6, 7, 8 };
    private static readonly double[] EightWeights = { 10, 10, 10, 10, 10, 10, 10, 10 };

    // 수량 1·2·3·5, 가중치 35·25·20·12인 4개 항목이다.
    private static readonly double[] FourAmounts = { 1, 2, 3, 5 };
    private static readonly double[] FourWeights = { 35, 25, 20, 12 };

    private RouletteTableSO _table;

    [TearDown]
    public void TearDown()
    {
        // 테스트가 만든 임시 표만 지운다.
        if (_table != null)
        {
            UnityEngine.Object.DestroyImmediate(_table);
            _table = null;
        }
    }

    [Test]
    public void 젬_수량_음수_5_가중치_12로_만들면_Type_젬_Amount_음수_5_Weight_12_IsEmpty_false로_값을_고치지_않고_담는다()
    {
        // 실행: 젬, 수량 -5, 가중치 12로 칸을 만든다.
        RouletteSlot slot = new RouletteSlot(CurrencyType.Gem, -5, 12);

        // 확인: 값을 고치지 않고 담고 빈 칸이 아니다.
        Assert.That(slot.Type, Is.EqualTo(CurrencyType.Gem));
        Assert.That(slot.Amount, Is.EqualTo(-5));
        Assert.That(slot.Weight, Is.EqualTo(12));
        Assert.That(slot.IsEmpty, Is.False);
    }

    [Test]
    public void 기본_6개_항목이면_6칸의_수량_가중치가_차례로_1_35_2_25_3_20_5_12_10_6_30_2다()
    {
        // 준비: 기본 6개 항목으로 임시 표를 만든다.
        _table = CreateTable(DefaultAmounts, DefaultWeights);

        // 실행: 6칸을 읽는다.
        IReadOnlyList<RouletteSlot> slots = _table.GetSlots();

        // 확인: 6칸의 수량과 가중치가 항목 순서 그대로다.
        Assert.That(slots.Count, Is.EqualTo(6));
        for (int i = 0; i < slots.Count; i++)
        {
            Assert.That(slots[i].Amount, Is.EqualTo(DefaultAmounts[i]));
            Assert.That(slots[i].Weight, Is.EqualTo(DefaultWeights[i]));
        }
    }

    [Test]
    public void 기본_6개_항목이면_6칸_모두_IsEmpty가_false다()
    {
        // 준비: 기본 6개 항목으로 임시 표를 만든다.
        _table = CreateTable(DefaultAmounts, DefaultWeights);

        // 실행: 6칸을 읽는다.
        IReadOnlyList<RouletteSlot> slots = _table.GetSlots();

        // 확인: 6칸 모두 빈 칸이 아니다.
        Assert.That(slots.Count, Is.EqualTo(6));
        foreach (RouletteSlot slot in slots)
        {
            Assert.That(slot.IsEmpty, Is.False);
        }
    }

    [Test]
    public void 실제_RouletteTable_에셋이면_6칸의_종류_수량_가중치가_차례로_젬_1_35_젬_2_25_젬_3_20_젬_5_12_젬_10_6_젬_30_2다()
    {
        // 준비: 프로젝트의 실제 룰렛 표 에셋을 읽는다.
        RouletteTableSO table = AssetDatabase.LoadAssetAtPath<RouletteTableSO>(TableAssetPath);
        Assert.That(table, Is.Not.Null, "에셋이 없습니다: " + TableAssetPath);

        // 실행: 6칸을 읽는다.
        IReadOnlyList<RouletteSlot> slots = table.GetSlots();

        // 확인: 6칸이 모두 젬이고 수량과 가중치가 기본 6개 항목과 같다.
        Assert.That(slots.Count, Is.EqualTo(6));
        for (int i = 0; i < slots.Count; i++)
        {
            Assert.That(slots[i].Type, Is.EqualTo(CurrencyType.Gem));
            Assert.That(slots[i].Amount, Is.EqualTo(DefaultAmounts[i]));
            Assert.That(slots[i].Weight, Is.EqualTo(DefaultWeights[i]));
        }
    }

    [Test]
    public void 실제_RouletteTable_에셋이면_경고를_남기지_않는다()
    {
        // 준비: 프로젝트의 실제 룰렛 표 에셋을 읽는다.
        RouletteTableSO table = AssetDatabase.LoadAssetAtPath<RouletteTableSO>(TableAssetPath);
        Assert.That(table, Is.Not.Null, "에셋이 없습니다: " + TableAssetPath);

        // 실행: 데이터 오류 경고를 남긴다.
        table.LogWarnings();

        // 확인: 아무 로그도 남지 않았다.
        LogAssert.NoUnexpectedReceived();
    }

    [Test]
    public void 수량이_1부터_8인_8개_항목이면_돌려준_칸의_수량이_차례로_1_2_3_4_5_6_6칸이다()
    {
        // 준비: 수량 1~8인 8개 항목으로 임시 표를 만든다.
        _table = CreateTable(EightAmounts, EightWeights);

        // 실행: 칸을 읽는다.
        IReadOnlyList<RouletteSlot> slots = _table.GetSlots();

        // 확인: 앞 6개만 같은 순서로 6칸에 담는다.
        Assert.That(slots.Count, Is.EqualTo(6));
        for (int i = 0; i < slots.Count; i++)
        {
            Assert.That(slots[i].Amount, Is.EqualTo(i + 1));
        }
    }

    [Test]
    public void 수량_1_2_3_5인_4개_항목이면_6칸의_IsEmpty가_차례로_false_false_false_false_true_true다()
    {
        // 준비: 수량 1·2·3·5인 4개 항목으로 임시 표를 만든다.
        _table = CreateTable(FourAmounts, FourWeights);

        // 실행: 칸을 읽는다.
        IReadOnlyList<RouletteSlot> slots = _table.GetSlots();

        // 확인: 6칸 가운데 뒤의 두 칸만 빈 칸이다.
        bool[] expected = { false, false, false, false, true, true };
        Assert.That(slots.Count, Is.EqualTo(6));
        for (int i = 0; i < slots.Count; i++)
        {
            Assert.That(slots[i].IsEmpty, Is.EqualTo(expected[i]));
        }
    }

    [Test]
    public void 수량_1_2_3_5인_4개_항목이면_0부터_3번_칸의_수량이_차례로_1_2_3_5다()
    {
        // 준비: 수량 1·2·3·5인 4개 항목으로 임시 표를 만든다.
        _table = CreateTable(FourAmounts, FourWeights);

        // 실행: 칸을 읽는다.
        IReadOnlyList<RouletteSlot> slots = _table.GetSlots();

        // 확인: 0~3번 칸에 항목의 수량이 같은 순서로 담긴다.
        for (int i = 0; i < FourAmounts.Length; i++)
        {
            Assert.That(slots[i].Amount, Is.EqualTo(FourAmounts[i]));
        }
    }

    [Test]
    public void 수량_1_2_3_5인_4개_항목이면_4_5번_빈_칸의_Weight는_0이다()
    {
        // 준비: 수량 1·2·3·5인 4개 항목으로 임시 표를 만든다.
        _table = CreateTable(FourAmounts, FourWeights);

        // 실행: 칸을 읽는다.
        IReadOnlyList<RouletteSlot> slots = _table.GetSlots();

        // 확인: 채운 4·5번 빈 칸의 가중치는 0이다.
        Assert.That(slots[4].Weight, Is.EqualTo(0));
        Assert.That(slots[5].Weight, Is.EqualTo(0));
    }

    [Test]
    public void 항목이_없으면_6칸_모두_IsEmpty가_true다()
    {
        // 준비: 항목이 없는 임시 표를 만든다.
        _table = CreateTable(Array.Empty<double>(), Array.Empty<double>());

        // 실행: 칸을 읽는다.
        IReadOnlyList<RouletteSlot> slots = _table.GetSlots();

        // 확인: 6칸 모두 빈 칸이다.
        Assert.That(slots.Count, Is.EqualTo(6));
        foreach (RouletteSlot slot in slots)
        {
            Assert.That(slot.IsEmpty, Is.True);
        }
    }

    [Test]
    public void 벌칙_6개_항목이면_6칸의_수량이_차례로_0_음수_5_0_음수_1_음수_10_음수_30_그대로다()
    {
        // 준비: 벌칙 6개 항목으로 임시 표를 만든다.
        _table = CreateTable(PenaltyAmounts, DefaultWeights);

        // 실행: 6칸을 읽는다.
        IReadOnlyList<RouletteSlot> slots = _table.GetSlots();

        // 확인: 0과 음수 수량을 고치지 않는다.
        Assert.That(slots.Count, Is.EqualTo(6));
        for (int i = 0; i < slots.Count; i++)
        {
            Assert.That(slots[i].Amount, Is.EqualTo(PenaltyAmounts[i]));
        }
    }

    [Test]
    public void 벌칙_6개_항목이면_6칸_모두_IsEmpty가_false다()
    {
        // 준비: 벌칙 6개 항목으로 임시 표를 만든다.
        _table = CreateTable(PenaltyAmounts, DefaultWeights);

        // 실행: 6칸을 읽는다.
        IReadOnlyList<RouletteSlot> slots = _table.GetSlots();

        // 확인: 꽝·벌칙 칸은 빈 칸이 아니다.
        Assert.That(slots.Count, Is.EqualTo(6));
        foreach (RouletteSlot slot in slots)
        {
            Assert.That(slot.IsEmpty, Is.False);
        }
    }

    [Test]
    public void 벌칙_6개_항목이면_경고를_남기지_않는다()
    {
        // 준비: 벌칙 6개 항목으로 임시 표를 만든다.
        _table = CreateTable(PenaltyAmounts, DefaultWeights);

        // 실행: 데이터 오류 경고를 남긴다.
        _table.LogWarnings();

        // 확인: 수량 0과 음수는 오류가 아니라 아무 로그도 남지 않았다.
        LogAssert.NoUnexpectedReceived();
    }

    [Test]
    public void 기본_6개_항목에서_2번_칸_가중치만_음수_20으로_바꾸면_2번_칸의_Weight는_0이다()
    {
        // 준비: 기본 6개 항목에서 2번 칸 가중치만 -20으로 바꾼 임시 표를 만든다.
        double[] weights = (double[])DefaultWeights.Clone();
        weights[2] = -20;
        _table = CreateTable(DefaultAmounts, weights);

        // 실행: 6칸을 읽는다.
        IReadOnlyList<RouletteSlot> slots = _table.GetSlots();

        // 확인: 음수 가중치는 0으로 본다.
        Assert.That(slots[2].Weight, Is.EqualTo(0));
    }

    [Test]
    public void 수량_1부터_8_가중치_모두_10인_8개_항목이면_경고_룰렛_표의_항목이_8개라_앞의_6개만_씁니다_한_줄만_남긴다()
    {
        // 준비: 수량 1~8, 가중치 모두 10인 8개 항목으로 임시 표를 만들고 남길 경고를 기대한다.
        _table = CreateTable(EightAmounts, EightWeights);
        LogAssert.Expect(LogType.Warning, "룰렛 표의 항목이 8개라 앞의 6개만 씁니다.");

        // 실행: 데이터 오류 경고를 남긴다.
        _table.LogWarnings();

        // 확인: 기대한 경고 한 줄 말고는 로그가 없다.
        LogAssert.NoUnexpectedReceived();
    }

    [Test]
    public void 수량_1_2_3_5_가중치_35_25_20_12인_4개_항목이면_경고_룰렛_표의_항목이_4개라_2칸을_빈_칸으로_둡니다_한_줄만_남긴다()
    {
        // 준비: 수량 1·2·3·5, 가중치 35·25·20·12인 4개 항목으로 임시 표를 만들고 남길 경고를 기대한다.
        _table = CreateTable(FourAmounts, FourWeights);
        LogAssert.Expect(LogType.Warning, "룰렛 표의 항목이 4개라 2칸을 빈 칸으로 둡니다.");

        // 실행: 데이터 오류 경고를 남긴다.
        _table.LogWarnings();

        // 확인: 기대한 경고 한 줄 말고는 로그가 없다.
        LogAssert.NoUnexpectedReceived();
    }

    [Test]
    public void 항목이_없으면_경고_룰렛_표에_항목이_없어_돌려도_아무_일도_일어나지_않습니다_한_줄만_남긴다()
    {
        // 준비: 항목이 없는 임시 표를 만들고 남길 경고를 기대한다.
        _table = CreateTable(Array.Empty<double>(), Array.Empty<double>());
        LogAssert.Expect(LogType.Warning, "룰렛 표에 항목이 없어 돌려도 아무 일도 일어나지 않습니다.");

        // 실행: 데이터 오류 경고를 남긴다.
        _table.LogWarnings();

        // 확인: 기대한 경고 한 줄 말고는 로그가 없다(가중치 합 경고도 없다).
        LogAssert.NoUnexpectedReceived();
    }

    [Test]
    public void 기본_6개_항목에서_2번_칸_가중치만_음수_20으로_바꾸면_경고_룰렛_2번_칸_가중치가_음수라_0으로_봅니다_한_줄만_남긴다()
    {
        // 준비: 기본 6개 항목에서 2번 칸 가중치만 -20으로 바꾼 임시 표를 만들고 남길 경고를 기대한다.
        double[] weights = (double[])DefaultWeights.Clone();
        weights[2] = -20;
        _table = CreateTable(DefaultAmounts, weights);
        LogAssert.Expect(LogType.Warning, "룰렛 2번 칸: 가중치가 음수라 0으로 봅니다.");

        // 실행: 데이터 오류 경고를 남긴다.
        _table.LogWarnings();

        // 확인: 기대한 경고 한 줄 말고는 로그가 없다.
        LogAssert.NoUnexpectedReceived();
    }

    [Test]
    public void 수량은_기본_6개_항목과_같고_가중치가_모두_0이면_경고_룰렛_표의_가중치_합이_0이라_빈_칸이_아닌_칸끼리_같은_확률로_뽑습니다_한_줄만_남긴다()
    {
        // 준비: 수량은 기본 6개 항목과 같고 가중치가 모두 0인 임시 표를 만들고 남길 경고를 기대한다.
        _table = CreateTable(DefaultAmounts, new double[] { 0, 0, 0, 0, 0, 0 });
        LogAssert.Expect(LogType.Warning, "룰렛 표의 가중치 합이 0이라 빈 칸이 아닌 칸끼리 같은 확률로 뽑습니다.");

        // 실행: 데이터 오류 경고를 남긴다.
        _table.LogWarnings();

        // 확인: 기대한 경고 한 줄 말고는 로그가 없다.
        LogAssert.NoUnexpectedReceived();
    }

    private static RouletteTableSO CreateTable(double[] amounts, double[] weights)
    {
        // 프로젝트의 에셋에 손대지 않고 임시 표의 _slots만 채운다. 종류는 모두 젬이다.
        RouletteTableSO table = ScriptableObject.CreateInstance<RouletteTableSO>();
        var serialized = new SerializedObject(table);
        SerializedProperty slots = serialized.FindProperty("_slots");
        slots.arraySize = amounts.Length;
        for (int i = 0; i < amounts.Length; i++)
        {
            SerializedProperty slot = slots.GetArrayElementAtIndex(i);
            slot.FindPropertyRelative("_type").enumValueIndex = (int)CurrencyType.Gem;
            slot.FindPropertyRelative("_amount").doubleValue = amounts[i];
            slot.FindPropertyRelative("_weight").doubleValue = weights[i];
        }

        serialized.ApplyModifiedPropertiesWithoutUndo();
        return table;
    }
}
