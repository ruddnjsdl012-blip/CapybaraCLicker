using System.Collections.Generic;
using CitrusFarm.Domain;
using NUnit.Framework;

namespace CitrusFarm.Tests
{
    // 피버, 업적, 이야기, 한파, 환생, 오프라인, 출석 규칙을 확인하는 테스트.
    public class ProgressTests
    {
        [Test]
        public void Fever_MultipliesOnlyWhileActive()
        {
            var fever = new Fever(TestSpecs.Balance());
            fever.Activate(FeverKind.Harvest, 1);

            Assert.That(fever.ProductionMultiplier, Is.EqualTo(7));
            Assert.That(fever.ClickMultiplier, Is.EqualTo(1));
            Assert.That(fever.Tick(24.9), Is.False);
            Assert.That(fever.Tick(0.2), Is.True);
            Assert.That(fever.ProductionMultiplier, Is.EqualTo(1));
        }

        [Test]
        public void Fever_RefillsInsteadOfStacking()
        {
            var fever = new Fever(TestSpecs.Balance());
            fever.Activate(FeverKind.Hand, 1);
            fever.Tick(5);
            fever.Activate(FeverKind.Hand, 1);

            Assert.That(fever.GetRemaining(FeverKind.Hand), Is.EqualTo(12));
            Assert.That(fever.GetRemainingRatio(FeverKind.Hand), Is.EqualTo(1));
        }

        [Test]
        public void Fever_WindfallNeverStaysActive()
        {
            var fever = new Fever(TestSpecs.Balance());
            fever.Activate(FeverKind.Windfall, 1);
            Assert.That(fever.IsActive(FeverKind.Windfall), Is.False);
        }

        [Test]
        public void Yuzu_IntervalStaysInRangeAndShrinksWithRate()
        {
            Assert.That(new YuzuRule(TestSpecs.Balance(), new FixedRandom(0)).GetNextInterval(1), Is.EqualTo(50));
            Assert.That(new YuzuRule(TestSpecs.Balance(), new FixedRandom(0.5)).GetNextInterval(1), Is.EqualTo(70));
            Assert.That(new YuzuRule(TestSpecs.Balance(), new FixedRandom(0.5)).GetNextInterval(2), Is.EqualTo(35));
        }

        [TestCase(0, FeverKind.Harvest)]
        [TestCase(0.4, FeverKind.Hand)]
        [TestCase(0.999, FeverKind.Windfall)]
        public void Yuzu_PicksKindByRandom(double value, FeverKind expected)
        {
            Assert.That(new YuzuRule(TestSpecs.Balance(), new FixedRandom(value)).PickKind(), Is.EqualTo(expected));
        }

        [TestCase(1000, 100, 163)]
        [TestCase(1000000, 10, 2413)]
        [TestCase(0, 0, 13)]
        public void Yuzu_WindfallIsLimitedByProduction(double balance, double perSecond, double expected)
        {
            var rule = new YuzuRule(TestSpecs.Balance(), new FixedRandom(0));
            Assert.That(rule.GetWindfall(Currency.Tangerines(balance), perSecond).Amount, Is.EqualTo(expected));
        }

        [Test]
        public void Achievement_IsEarnedOnceAndAddsBonus()
        {
            var spec = new AchievementSpec("click", "클릭", "", AchievementKind.Clicks, "", 100, 0.02);
            var book = new AchievementBook(new[] { spec }, new string[0]);
            var progress = new FakeProgress { Clicks = 99 };
            var results = new List<AchievementSpec>();

            book.Evaluate(progress, results);
            Assert.That(results, Is.Empty);

            progress.Clicks = 100;
            book.Evaluate(progress, results);
            Assert.That(results, Has.Count.EqualTo(1));
            Assert.That(book.TotalBonus, Is.EqualTo(0.02));

            book.Evaluate(progress, results);
            Assert.That(results, Is.Empty);
        }

        [Test]
        public void Story_GoesThroughChaptersOneByOne()
        {
            var story = new StoryProgress(Chapter.None);
            var progress = new FakeProgress();

            Assert.That(story.TryAdvance(progress), Is.True);
            Assert.That(story.Current, Is.EqualTo(Chapter.WitheredTree));
            Assert.That(story.TryAdvance(progress), Is.False);

            // 건물을 한꺼번에 지어도 장은 차례로 넘어간다.
            progress.Counts["juicer"] = 1;
            progress.Counts["airship"] = 1;
            Assert.That(story.TryAdvance(progress), Is.True);
            Assert.That(story.Current, Is.EqualTo(Chapter.GreenAgain));
            Assert.That(story.TryAdvance(progress), Is.True);
            Assert.That(story.Current, Is.EqualTo(Chapter.ColdWave));
            Assert.That(story.TryAdvance(progress), Is.False);
            Assert.That(story.GetNextBuildingId(), Is.EqualTo("worldtree"));
        }

        [Test]
        public void Story_RestartSkipsPrologue()
        {
            var story = new StoryProgress(Chapter.Kingdom);
            Assert.That(story.TryAdvance(new FakeProgress()), Is.False);
            story.Restart();
            Assert.That(story.Current, Is.EqualTo(Chapter.WitheredTree));
        }

        [Test]
        public void ColdWave_HalvesProductionUntilWarm()
        {
            var cold = new ColdWave(TestSpecs.Balance(), 0, false);
            Assert.That(cold.Warm(), Is.False);

            cold.Start();
            Assert.That(cold.ProductionMultiplier, Is.EqualTo(0.5));
            Assert.That(cold.Warm(), Is.False);
            Assert.That(cold.Warm(), Is.False);
            Assert.That(cold.Warm(), Is.True);
            Assert.That(cold.IsActive, Is.False);
            Assert.That(cold.ProductionMultiplier, Is.EqualTo(1));
            Assert.That(cold.RewardMultiplier, Is.EqualTo(1.25));

            // 같은 농장에는 다시 오지 않는다.
            cold.Start();
            Assert.That(cold.IsActive, Is.False);
        }

        [TestCase(99, 0)]
        [TestCase(100, 1)]
        [TestCase(399, 1)]
        [TestCase(400, 2)]
        public void Rebirth_SeedsFollowSquareRoot(double earned, int expected)
        {
            Assert.That(new RebirthRule(TestSpecs.Balance()).GetSeeds(earned), Is.EqualTo(expected));
        }

        [Test]
        public void Rebirth_NextGoalGivesOneMoreSeed()
        {
            var rule = new RebirthRule(TestSpecs.Balance());
            Assert.That(rule.GetNextGoal(150), Is.EqualTo(400));
            Assert.That(rule.GetMultiplier(4), Is.EqualTo(1.2).Within(1e-9));
        }

        [TestCase(59, 0)]
        [TestCase(60, 300)]
        [TestCase(100000, 144000)]
        public void Offline_CountsOnlyWithinLimits(double seconds, double expected)
        {
            Assert.That(new OfflineRule(TestSpecs.Balance()).GetReward(seconds, 10).Amount, Is.EqualTo(expected));
        }

        [Test]
        public void Reward_MinutesUseProductionWithMinimum()
        {
            var reward = new DailyReward(RewardKind.Minutes, 3, "귤 3분치");
            Assert.That(reward.ToCurrency(0).Amount, Is.EqualTo(300));
            Assert.That(reward.ToCurrency(10).Amount, Is.EqualTo(1800));
        }

        [Test]
        public void Reward_SeedGivesSeeds()
        {
            Currency currency = new DailyReward(RewardKind.Seed, 3, "씨앗").ToCurrency(10);
            Assert.That(currency.Type, Is.EqualTo(CurrencyType.GoldenSeed));
            Assert.That(currency.Amount, Is.EqualTo(3));
        }

        [TestCase(0, true, 0)]
        [TestCase(3, true, 3)]
        [TestCase(7, false, 7)]
        [TestCase(7, true, 0)]
        [TestCase(8, false, 1)]
        public void Daily_StampedCountKeepsFullWeekUntilTomorrow(int count, bool canClaim, int expected)
        {
            Assert.That(new DailyStatus("", count, canClaim, 0, 0).GetStampedCount(7), Is.EqualTo(expected));
        }

        [Test]
        public void Statistics_RebirthResetsOnlyThisRun()
        {
            var statistics = new FarmStatistics(new FarmSave());
            statistics.AddEarned(100);
            statistics.AddTime(50);
            statistics.RecordEnding();
            statistics.RecordRebirth();

            Assert.That(statistics.RunEarned, Is.EqualTo(0));
            Assert.That(statistics.LifetimeEarned, Is.EqualTo(100));
            Assert.That(statistics.BestRunSeconds, Is.EqualTo(50));

            // 더 느린 기록은 최고 기록을 바꾸지 않는다.
            statistics.AddTime(80);
            statistics.RecordEnding();
            Assert.That(statistics.BestRunSeconds, Is.EqualTo(50));
        }

        [TestCase("farmer@example.com", true)]
        [TestCase("farmer@example", false)]
        [TestCase("farmer example@a.com", false)]
        [TestCase("", false)]
        public void Email_MustLookLikeEmail(string value, bool expected)
        {
            Assert.That(new EmailSpecification().IsSatisfiedBy(value), Is.EqualTo(expected));
        }

        [TestCase("12345", false)]
        [TestCase("123456", true)]
        [TestCase(null, false)]
        public void Password_MustBeLongEnough(string value, bool expected)
        {
            Assert.That(new PasswordSpecification().IsSatisfiedBy(value), Is.EqualTo(expected));
        }
    }
}
