using System;
using System.Collections.Generic;
using System.Globalization;
using NUnit.Framework;

// 서버가 보낸 출석 보상표 JSON을 읽고 검사하는 규칙을 확인한다.
public class AttendanceRewardListTests
{
    // 서버의 GET /tables/attendance_reward가 지금 돌려주는 7일치 JSON이다.
    private const string ServerJson = "[{\"day\":1,\"type\":\"Gold\",\"amount\":100},{\"day\":2,\"type\":\"Gold\",\"amount\":100},{\"day\":3,\"type\":\"Gem\",\"amount\":5},{\"day\":4,\"type\":\"Gold\",\"amount\":100},{\"day\":5,\"type\":\"Gold\",\"amount\":100},{\"day\":6,\"type\":\"Gem\",\"amount\":5},{\"day\":7,\"type\":\"Gem\",\"amount\":100}]";

    // 서버의 7일치 JSON과 같은 보상을 일차 순서(인덱스 = 일차 - 1)로 적는다.
    private static readonly string[] ServerTypes = { "Gold", "Gold", "Gem", "Gold", "Gold", "Gem", "Gem" };
    private static readonly double[] ServerAmounts = { 100, 100, 5, 100, 100, 5, 100 };

    [Test]
    public void 서버의_7일치_JSON을_읽으면_1부터_7일차가_각각_Gold_100_Gold_100_Gem_5_Gold_100_Gold_100_Gem_5_Gem_100이다()
    {
        // 준비: 일차별로 기대하는 보상을 적는다.
        Currency[] expected =
        {
            new Currency(CurrencyType.Gold, 100), new Currency(CurrencyType.Gold, 100), new Currency(CurrencyType.Gem, 5),
            new Currency(CurrencyType.Gold, 100), new Currency(CurrencyType.Gold, 100), new Currency(CurrencyType.Gem, 5),
            new Currency(CurrencyType.Gem, 100)
        };

        // 실행: 서버의 7일치 JSON을 읽는다.
        AttendanceRewardList list = AttendanceRewardList.FromJson(ServerJson);

        // 확인: 1~7일차의 보상이 서버의 값과 같다.
        for (int day = 1; day <= expected.Length; day++)
        {
            Assert.That(list.GetReward(day), Is.EqualTo(expected[day - 1]));
        }
    }

    [Test]
    public void 행을_일차_3_7_1_5_2_6_4_순서로_섞고_수량을_일차_곱하기_10으로_다르게_한_7일치_JSON을_읽으면_1부터_7일차가_각각_Gold_10_20_30_40_50_60_70이다()
    {
        // 준비: 행을 일차 3·7·1·5·2·6·4 순서로 섞고 수량을 일차×10으로 정한다.
        int[] order = { 3, 7, 1, 5, 2, 6, 4 };
        var rows = new List<string>();
        foreach (int day in order)
        {
            rows.Add(Row(day, "Gold", day * 10));
        }

        // 실행: 섞인 JSON을 읽는다.
        AttendanceRewardList list = AttendanceRewardList.FromJson(ToJson(rows));

        // 확인: 행의 순서가 아니라 일차로 보상을 찾는다.
        for (int day = 1; day <= order.Length; day++)
        {
            Assert.That(list.GetReward(day), Is.EqualTo(new Currency(CurrencyType.Gold, day * 10)));
        }
    }

    [Test]
    public void 서버의_7일치_JSON에서_1일차_수량만_0점5로_바꾸면_예외_없이_읽고_1일차는_Gold_0점5다()
    {
        // 준비: 1일차 수량만 0.5로 바꾼다.
        List<string> rows = CreateServerRows();
        rows[0] = Row(1, "Gold", 0.5);

        // 실행: 예외 없이 읽는다.
        AttendanceRewardList list = null;
        Assert.DoesNotThrow(() => list = AttendanceRewardList.FromJson(ToJson(rows)));

        // 확인: 1보다 작은 양수도 반올림하지 않고 쓴다.
        Assert.That(list.GetReward(1), Is.EqualTo(new Currency(CurrencyType.Gold, 0.5)));
    }

    [Test]
    public void 서버의_7일치_JSON에_1일차_행을_하나_더한_8행이면_메시지에_항목_수가_담긴_FormatException을_던진다()
    {
        // 준비: 1일차 행을 하나 더해 8행으로 만든다.
        List<string> rows = CreateServerRows();
        rows.Add(Row(1, "Gold", 100));

        // 실행과 확인: 항목 수가 틀렸다는 FormatException을 던진다.
        FormatException error = Assert.Throws<FormatException>(() => AttendanceRewardList.FromJson(ToJson(rows)));
        Assert.That(error.Message, Does.Contain("항목 수"));
    }

    [Test]
    public void 빈_배열이면_메시지에_항목_수가_담긴_FormatException을_던진다()
    {
        // 실행과 확인: 행이 없는 배열은 항목 수가 틀렸다는 FormatException을 던진다.
        FormatException error = Assert.Throws<FormatException>(() => AttendanceRewardList.FromJson("[]"));
        Assert.That(error.Message, Does.Contain("항목 수"));
    }

    [Test]
    public void 서버의_7일치_JSON에서_7일차_행을_뺀_6일치면_메시지에_항목_수가_담긴_FormatException을_던진다()
    {
        // 준비: 7일차 행을 빼 6일치로 만든다.
        List<string> rows = CreateServerRows();
        rows.RemoveAt(6);

        // 실행과 확인: 항목 수가 틀렸다는 FormatException을 던진다.
        FormatException error = Assert.Throws<FormatException>(() => AttendanceRewardList.FromJson(ToJson(rows)));
        Assert.That(error.Message, Does.Contain("항목 수"));
    }

    [Test]
    public void FromJson_4일차_행의_day를_3으로_바꿔_3일차가_두_번_있는_7행_JSON이면_메시지에_같은_일차가_담긴_FormatException을_던진다()
    {
        // 준비: 4일차 행의 day를 3으로 바꿔 3일차가 두 번 있게 한다.
        List<string> rows = CreateServerRows();
        rows[3] = Row(3, ServerTypes[3], ServerAmounts[3]);

        // 실행과 확인: 같은 일차가 두 번 있다는 FormatException을 던진다.
        FormatException error = Assert.Throws<FormatException>(() => AttendanceRewardList.FromJson(ToJson(rows)));
        Assert.That(error.Message, Does.Contain("같은 일차"));
    }

    [TestCase(1, 0)]
    [TestCase(7, 8)]
    public void FromJson_1일차_행의_day를_0으로_또는_7일차_행의_day를_8로_바꾼_7행_JSON이면_메시지에_일차는_1부터_7이_담긴_FormatException을_던진다(int day, int changedDay)
    {
        // 준비: 한 행의 day만 1~7 밖의 값으로 바꾼다.
        List<string> rows = CreateServerRows();
        rows[day - 1] = Row(changedDay, ServerTypes[day - 1], ServerAmounts[day - 1]);

        // 실행과 확인: 일차 범위가 틀렸다는 FormatException을 던진다.
        FormatException error = Assert.Throws<FormatException>(() => AttendanceRewardList.FromJson(ToJson(rows)));
        Assert.That(error.Message, Does.Contain("일차는 1~7"));
    }

    [TestCase("Count")]
    [TestCase("Silver")]
    [TestCase("gold")]
    [TestCase("0")]
    public void FromJson_3일차_행의_type을_Count_Silver_gold_0_가운데_하나로_바꾼_7행_JSON이면_메시지에_보상_종류가_담긴_FormatException을_던진다(string type)
    {
        // 준비: 3일차 행의 type만 Gold·Gem이 아닌 값으로 바꾼다.
        List<string> rows = CreateServerRows();
        rows[2] = Row(3, type, ServerAmounts[2]);

        // 실행과 확인: 보상 종류가 틀렸다는 FormatException을 던진다.
        FormatException error = Assert.Throws<FormatException>(() => AttendanceRewardList.FromJson(ToJson(rows)));
        Assert.That(error.Message, Does.Contain("보상 종류"));
    }

    [TestCase(0d)]
    [TestCase(-100d)]
    public void FromJson_2일차_행의_amount를_0_또는_음수_100으로_바꾼_7행_JSON이면_메시지에_수량이_담긴_FormatException을_던진다(double amount)
    {
        // 준비: 2일차 행의 amount만 양수가 아닌 값으로 바꾼다.
        List<string> rows = CreateServerRows();
        rows[1] = Row(2, ServerTypes[1], amount);

        // 실행과 확인: 수량이 틀렸다는 FormatException을 던진다.
        FormatException error = Assert.Throws<FormatException>(() => AttendanceRewardList.FromJson(ToJson(rows)));
        Assert.That(error.Message, Does.Contain("수량"));
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("   ")]
    [TestCase("not json")]
    public void 입력이_null_빈_글자_공백_JSON이_아닌_글자_가운데_하나면_FormatException을_던진다(string json)
    {
        // 실행과 확인: 비었거나 JSON으로 읽을 수 없는 글자는 FormatException을 던진다.
        Assert.Throws<FormatException>(() => AttendanceRewardList.FromJson(json));
    }

    [Test]
    public void 서버의_7일치_JSON에서_7일차_행을_빼고_2일차_수량을_0으로_바꾼_6행이면_던진_FormatException_하나의_메시지에_항목_수와_수량이_함께_담긴다()
    {
        // 준비: 7일차 행을 빼고 2일차 수량을 0으로 바꾼다.
        List<string> rows = CreateServerRows();
        rows.RemoveAt(6);
        rows[1] = Row(2, ServerTypes[1], 0);

        // 실행: 두 이유가 함께 있는 JSON을 읽는다.
        FormatException error = Assert.Throws<FormatException>(() => AttendanceRewardList.FromJson(ToJson(rows)));

        // 확인: 예외 하나의 메시지에 두 이유가 함께 담긴다.
        Assert.That(error.Message, Does.Contain("항목 수"));
        Assert.That(error.Message, Does.Contain("수량"));
    }

    [TestCase(0)]
    [TestCase(8)]
    public void 서버의_7일치_JSON으로_읽은_보상표에_0일차나_8일차를_물으면_ParamName이_day인_ArgumentOutOfRangeException을_던진다(int day)
    {
        // 준비: 서버의 7일치 JSON으로 보상표를 읽는다.
        AttendanceRewardList list = AttendanceRewardList.FromJson(ServerJson);

        // 실행과 확인: 범위 밖 일차는 ParamName이 day인 ArgumentOutOfRangeException을 던진다.
        ArgumentOutOfRangeException error = Assert.Throws<ArgumentOutOfRangeException>(() => list.GetReward(day));
        Assert.That(error.ParamName, Is.EqualTo("day"));
    }

    [TestCase("null")]
    [TestCase("{}")]
    [TestCase("{\"day\":1}")]
    [TestCase("5")]
    public void 입력이_배열이_아닌_JSON_값_null_빈_객체_day만_있는_객체_숫자_5_가운데_하나면_NullReferenceException이_아니라_FormatException을_던진다(string json)
    {
        // 실행과 확인: 읽을 수 있지만 배열이 아닌 JSON 값은 다른 예외가 아니라 FormatException을 던진다.
        Assert.Throws<FormatException>(() => AttendanceRewardList.FromJson(json));
    }

    [Test]
    public void 서버의_7일치_JSON에서_3일차_행의_type_키를_뺀_7행이면_메시지에_보상_종류가_담긴_FormatException을_던진다()
    {
        // 준비: 3일차 행에서 type 키만 뺀다.
        List<string> rows = CreateServerRows();
        rows[2] = "{\"day\":3,\"amount\":5}";

        // 실행과 확인: 보상 종류가 틀렸다는 FormatException을 던진다.
        FormatException error = Assert.Throws<FormatException>(() => AttendanceRewardList.FromJson(ToJson(rows)));
        Assert.That(error.Message, Does.Contain("보상 종류"));
    }

    [Test]
    public void 서버의_7일치_JSON에서_3일차_행의_amount_키를_뺀_7행이면_메시지에_수량이_담긴_FormatException을_던진다()
    {
        // 준비: 3일차 행에서 amount 키만 뺀다.
        List<string> rows = CreateServerRows();
        rows[2] = "{\"day\":3,\"type\":\"Gem\"}";

        // 실행과 확인: 수량이 틀렸다는 FormatException을 던진다.
        FormatException error = Assert.Throws<FormatException>(() => AttendanceRewardList.FromJson(ToJson(rows)));
        Assert.That(error.Message, Does.Contain("수량"));
    }

    private static List<string> CreateServerRows()
    {
        // 서버의 7일치 JSON과 같은 행을 일차 순서로 만든다.
        var rows = new List<string>();
        for (int day = 1; day <= ServerTypes.Length; day++)
        {
            rows.Add(Row(day, ServerTypes[day - 1], ServerAmounts[day - 1]));
        }

        return rows;
    }

    private static string Row(int day, string type, double amount)
    {
        // 서버 JSON과 같은 키로 한 행을 적는다. 수량은 문화권과 관계없이 점으로 적는다.
        return $"{{\"day\":{day},\"type\":\"{type}\",\"amount\":{amount.ToString(CultureInfo.InvariantCulture)}}}";
    }

    private static string ToJson(IEnumerable<string> rows)
    {
        // 행을 쉼표로 이어 JSON 배열로 감싼다.
        return "[" + string.Join(",", rows) + "]";
    }
}
