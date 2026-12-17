using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

// 서버의 DTO 목록과 SO의 기획 값으로 Attendance의 보상을 만드는 규칙을 확인한다.
public class AttendanceRewardDataTests
{
    // 서버의 GET /tables/attendance_reward가 돌려주는 7일치 JSON이다.
    private const string ServerJson = "{\"rewards\":[{\"day\":1,\"type\":\"Gold\",\"amount\":100},{\"day\":2,\"type\":\"Gold\",\"amount\":100},{\"day\":3,\"type\":\"Gem\",\"amount\":5},{\"day\":4,\"type\":\"Gold\",\"amount\":100},{\"day\":5,\"type\":\"Gold\",\"amount\":100},{\"day\":6,\"type\":\"Gem\",\"amount\":5},{\"day\":7,\"type\":\"Gem\",\"amount\":100}]}";

    [Test]
    public void 서버_JSON을_DTO로_읽어_Attendance를_만들면_일차별_보상이_서버_값과_같다()
    {
        // 준비: 서버 JSON을 DTO로 읽는다.
        AttendanceRewardTableDTO table = JsonUtility.FromJson<AttendanceRewardTableDTO>(ServerJson);
        Attendance attendance = new Attendance();

        // 실행: DTO 목록으로 보상을 넣는다.
        attendance.SetRewards(table.rewards);

        // 확인: 1~7일차의 보상이 서버의 값과 같다.
        Currency[] expected =
        {
            new Currency(CurrencyType.Gold, 100), new Currency(CurrencyType.Gold, 100), new Currency(CurrencyType.Gem, 5),
            new Currency(CurrencyType.Gold, 100), new Currency(CurrencyType.Gold, 100), new Currency(CurrencyType.Gem, 5),
            new Currency(CurrencyType.Gem, 100)
        };
        for (int day = 1; day <= expected.Length; day++)
        {
            Assert.That(attendance.GetReward(day), Is.EqualTo(expected[day - 1]));
        }
    }

    [Test]
    public void DTO의_재화_이름_글자를_재화_종류로_바꾼다()
    {
        // 확인: Gold와 Gem은 같은 이름의 재화 종류가 된다.
        Assert.That(Dto("Gold", 1).Type, Is.EqualTo(CurrencyType.Gold));
        Assert.That(Dto("Gem", 1).Type, Is.EqualTo(CurrencyType.Gem));
    }

    [TestCase("Silver")]
    [TestCase("gold")]
    [TestCase("Count")]
    [TestCase("0")]
    [TestCase(null)]
    public void 모르는_재화_이름이_있으면_Attendance가_예외로_알린다(string type)
    {
        // 준비: 3일차만 모르는 이름으로 바꾼다.
        List<AttendanceRewardDTO> rewards = CreateRewards();
        rewards[2] = Dto(type, 5);

        // 실행과 확인: 보상 종류가 틀렸다는 ArgumentException을 던진다.
        ArgumentException error = Assert.Throws<ArgumentException>(() => new Attendance().SetRewards(rewards));
        Assert.That(error.Message, Does.Contain("3일차: 모르는 보상 종류"));
    }

    [TestCase(6)]
    [TestCase(8)]
    public void 보상이_7개가_아니면_예외로_알린다(int count)
    {
        // 준비: 보상 수를 7개가 아니게 만든다.
        List<AttendanceRewardDTO> rewards = CreateRewards();
        while (rewards.Count > count)
        {
            rewards.RemoveAt(rewards.Count - 1);
        }

        while (rewards.Count < count)
        {
            rewards.Add(Dto("Gold", 100));
        }

        // 실행과 확인: 항목 수가 틀렸다는 ArgumentException을 던진다.
        ArgumentException error = Assert.Throws<ArgumentException>(() => new Attendance().SetRewards(rewards));
        Assert.That(error.Message, Does.Contain("7개여야"));
    }

    [TestCase(0)]
    [TestCase(-100)]
    public void 수량이_양수가_아니면_예외로_알린다(int amount)
    {
        // 준비: 2일차 수량만 양수가 아니게 바꾼다.
        List<AttendanceRewardDTO> rewards = CreateRewards();
        rewards[1] = Dto("Gold", amount);

        // 실행과 확인: 수량이 틀렸다는 ArgumentException을 던진다.
        ArgumentException error = Assert.Throws<ArgumentException>(() => new Attendance().SetRewards(rewards));
        Assert.That(error.Message, Does.Contain("2일차: 수량"));
    }

    [Test]
    public void 잘못된_목록을_넣으면_이전_보상을_그대로_둔다()
    {
        // 준비: 올바른 서버 보상을 먼저 넣는다.
        Attendance attendance = new Attendance();
        attendance.SetRewards(CreateRewards());
        List<AttendanceRewardDTO> wrong = CreateRewards();
        wrong[6] = Dto("Silver", 1);

        // 실행: 잘못된 목록을 넣는다.
        Assert.Throws<ArgumentException>(() => attendance.SetRewards(wrong));

        // 확인: 7일차 보상은 이전 값이다.
        Assert.That(attendance.GetReward(7), Is.EqualTo(new Currency(CurrencyType.Gem, 100)));
    }

    [Test]
    public void 보상을_받기_전에_읽으면_예외로_알린다()
    {
        // 실행과 확인: 보상 없이 읽으면 InvalidOperationException을 던진다.
        Assert.Throws<InvalidOperationException>(() => new Attendance().GetReward(1));
    }

    [TestCase(0)]
    [TestCase(8)]
    public void 범위_밖의_일차를_물으면_ParamName이_day인_예외를_던진다(int day)
    {
        // 준비: 서버 보상을 넣는다.
        Attendance attendance = new Attendance();
        attendance.SetRewards(CreateRewards());

        // 실행과 확인: 범위 밖 일차는 ArgumentOutOfRangeException을 던진다.
        ArgumentOutOfRangeException error = Assert.Throws<ArgumentOutOfRangeException>(() => attendance.GetReward(day));
        Assert.That(error.ParamName, Is.EqualTo("day"));
    }

    [Test]
    public void SO의_기획_값으로도_같은_약속으로_Attendance를_만든다()
    {
        // 준비: 프로젝트의 실제 SO 에셋을 읽는다.
        AttendanceRewardTableSO table = AssetDatabase.LoadAssetAtPath<AttendanceRewardTableSO>("Assets/07_Data/AttendanceRewardTable.asset");
        Attendance attendance = new Attendance();

        // 실행: SO의 보상 목록을 넣는다.
        attendance.SetRewards(table.Rewards);

        // 확인: 일차마다 SO가 돌려주는 보상과 같다.
        for (int day = 1; day <= Attendance.CycleLength; day++)
        {
            Assert.That(attendance.GetReward(day), Is.EqualTo(table.GetReward(day)));
        }
    }

    private static List<AttendanceRewardDTO> CreateRewards()
    {
        // 서버 JSON과 같은 7일치 DTO를 일차 순서로 만든다.
        return JsonUtility.FromJson<AttendanceRewardTableDTO>(ServerJson).rewards;
    }

    private static AttendanceRewardDTO Dto(string type, int amount)
    {
        // 재화 이름과 수량만 정한 DTO 하나를 만든다.
        return new AttendanceRewardDTO { type = type, amount = amount };
    }
}
