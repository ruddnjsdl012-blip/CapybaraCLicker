using System;
using System.Collections.Generic;
using CitrusFarm.Domain;
using NUnit.Framework;

namespace CitrusFarm.Tests
{
    // 숫자 표기, 재화, 건물, 연구, 생산 계산을 확인하는 테스트.
    public class EconomyTests
    {
        [TestCase(0, "0")]
        [TestCase(7, "7")]
        [TestCase(1005, "1,005")]
        [TestCase(9999.9, "9,999")]
        [TestCase(10000, "1만")]
        [TestCase(12345, "1.23만")]
        [TestCase(10500, "1.05만")]
        [TestCase(125000, "12.5만")]
        [TestCase(12345678, "1,234만")]
        [TestCase(100000000, "1억")]
        [TestCase(3000000000, "30억")]
        [TestCase(1.5e12, "1.5조")]
        [TestCase(-5, "0")]
        [TestCase(double.NaN, "0")]
        public void Format_WritesKoreanUnits(double value, string expected)
        {
            Assert.That(NumberFormatter.Format(value), Is.EqualTo(expected));
        }

        [TestCase(0.5, "0.5")]
        [TestCase(12.34, "12.3")]
        [TestCase(3, "3")]
        [TestCase(123.4, "123")]
        public void Format_ShowsFractionOnlyForSmallRates(double value, string expected)
        {
            Assert.That(NumberFormatter.Format(value, true), Is.EqualTo(expected));
        }

        [Test]
        public void Format_HandlesLargestDouble()
        {
            Assert.That(NumberFormatter.Format(double.MaxValue), Is.EqualTo("9,999극"));
            Assert.That(NumberFormatter.Format(double.PositiveInfinity), Is.EqualTo("∞"));
        }

        [Test]
        public void Write_AppendsAfterStartAndReturnsEnd()
        {
            // 앞에 적어 둔 글자를 지우지 않고 뒤에 이어 적는다.
            char[] buffer = new char[NumberFormatter.BufferSize * 2];
            int middle = NumberFormatter.Write(12345, buffer);
            buffer[middle++] = '/';
            int end = NumberFormatter.Write(double.PositiveInfinity, buffer, start: middle);
            Assert.That(new string(buffer, 0, end), Is.EqualTo("1.23만/∞"));
        }

        [TestCase(0, "0초")]
        [TestCase(59, "59초")]
        [TestCase(120, "2분")]
        [TestCase(125, "2분 5초")]
        [TestCase(7260, "2시간 1분")]
        public void FormatTime_WritesTwoLargestUnits(double seconds, string expected)
        {
            Assert.That(TimeFormatter.Format(seconds), Is.EqualTo(expected));
        }

        [Test]
        public void Currency_RejectsNegativeAndMixedTypes()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => Currency.Tangerines(-1));
            Assert.Throws<InvalidOperationException>(() => _ = Currency.Tangerines(1) + Currency.Seeds(1));
        }

        [Test]
        public void Currency_StopsAtLargestDouble()
        {
            Currency sum = Currency.Tangerines(double.MaxValue) + Currency.Tangerines(double.MaxValue);
            Assert.That(sum.Amount, Is.EqualTo(double.MaxValue));
        }

        [Test]
        public void Wallet_DoesNotSpendWhenShort()
        {
            var wallet = new Wallet();
            wallet.Add(Currency.Tangerines(10));

            Assert.That(wallet.TrySpend(Currency.Tangerines(11)), Is.False);
            Assert.That(wallet.Get(CurrencyType.Tangerine).Amount, Is.EqualTo(10));
            Assert.That(wallet.TrySpend(Currency.Tangerines(10)), Is.True);
            Assert.That(wallet.Get(CurrencyType.Tangerine).Amount, Is.EqualTo(0));
        }

        [Test]
        public void Building_CostGrowsWithCount()
        {
            Assert.That(TestSpecs.Duck(0).GetCost(1).Amount, Is.EqualTo(10).Within(1e-9));
            Assert.That(TestSpecs.Duck(3).GetCost(1).Amount, Is.EqualTo(80).Within(1e-9));
        }

        [Test]
        public void Building_CostOfManyEqualsSumOfEach()
        {
            // 10 + 20 + 40
            Assert.That(TestSpecs.Duck(0).GetCost(3).Amount, Is.EqualTo(70).Within(1e-9));
        }

        [TestCase(9, 0)]
        [TestCase(10, 1)]
        [TestCase(69, 2)]
        [TestCase(70, 3)]
        public void Building_FindsMaxAffordable(double balance, int expected)
        {
            Assert.That(TestSpecs.Duck().GetMaxAffordable(Currency.Tangerines(balance)), Is.EqualTo(expected));
        }

        [Test]
        public void Building_MaxAffordableIsNeverMoreThanBalance()
        {
            // 실제 증가율 1.15에서도 산 뒤 귤이 모자라지 않고, 하나 더 살 수도 없어야 한다.
            for (int count = 0; count < 200; count += 7)
            {
                var building = new Building(new BuildingSpec("tree", "나무", "", 100, 1.15, 3), count);
                Currency balance = Currency.Tangerines(building.GetCost(1).Amount * 37.5);
                int amount = building.GetMaxAffordable(balance);
                Assert.That(building.GetCost(amount).Amount, Is.LessThanOrEqualTo(balance.Amount));
                Assert.That(building.GetCost(amount + 1).Amount, Is.GreaterThan(balance.Amount));
            }
        }

        [Test]
        public void Building_HugeCountDoesNotOverflow()
        {
            Assert.That(TestSpecs.Duck(5000).GetCost(1).Amount, Is.EqualTo(double.MaxValue));
            Assert.That(TestSpecs.Duck(5000).GetMaxAffordable(Currency.Tangerines(1e300)), Is.EqualTo(0));
        }

        [Test]
        public void BuildingSpec_RejectsGrowthThatNeverRises()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new BuildingSpec("a", "a", "", 10, 1, 1));
        }

        [Test]
        public void Research_UnlocksAfterEnoughBuildings()
        {
            ResearchSpec spec = TestSpecs.Research("duck_1", ResearchKind.Building, 2, "duck", 5);
            var book = new ResearchBook(new[] { spec }, new string[0]);

            Assert.That(book.IsUnlocked(spec, 4), Is.False);
            Assert.That(book.IsUnlocked(spec, 5), Is.True);
            Assert.That(book.Complete(spec), Is.True);
            Assert.That(book.Complete(spec), Is.False);
            Assert.That(book.IsUnlocked(spec, 5), Is.False);
        }

        [Test]
        public void Research_IgnoresIdsRemovedFromSpecs()
        {
            var book = new ResearchBook(new[] { TestSpecs.Research("a", ResearchKind.All, 2) }, new[] { "a", "gone" });
            Assert.That(book.DoneIds, Is.EquivalentTo(new[] { "a" }));
        }

        [Test]
        public void Production_CombinesBuildingsResearchesAndBonus()
        {
            // 오리 10마리 × 1 × 2(건물) × 3(전체) × 1.5(보너스) = 90
            var specs = new List<ResearchSpec>
            {
                TestSpecs.Research("b", ResearchKind.Building, 2, "duck"),
                TestSpecs.Research("all", ResearchKind.All, 3),
                TestSpecs.Research("click", ResearchKind.Click, 4),
                TestSpecs.Research("ratio", ResearchKind.ClickRatio, 0.1),
            };
            var book = new ResearchBook(specs, new[] { "b", "all", "click", "ratio" });
            var bonus = new ProductionBonus(0.2, 1.25, 1);

            ProductionRates rates = new ProductionCalculator(TestSpecs.Balance()).Calculate(new[] { TestSpecs.Duck(10) }, book, bonus);

            Assert.That(rates.PerSecond, Is.EqualTo(90).Within(1e-9));
            Assert.That(rates.GetPerBuilding("duck"), Is.EqualTo(9).Within(1e-9));
            Assert.That(rates.PerClick, Is.EqualTo(4 + 9).Within(1e-9));
        }

        [Test]
        public void Balance_NamesMissingValue()
        {
            Dictionary<string, double> values = TestSpecs.BalanceValues();
            values.Remove("seed_bonus");
            Assert.That(() => new FarmBalance(values), Throws.ArgumentException.With.Message.Contains("seed_bonus"));
        }
    }
}
