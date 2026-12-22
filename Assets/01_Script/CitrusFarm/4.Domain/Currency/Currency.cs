using System;

namespace CitrusFarm.Domain
{
    // 재화의 종류와 금액을 한 값으로 묶은, 만든 뒤에는 바뀌지 않는 값 객체.
    public readonly struct Currency : IEquatable<Currency>
    {
        public CurrencyType Type { get; }

        public double Amount { get; }

        public Currency(CurrencyType type, double amount)
        {
            // 음수, NaN, 무한대는 금액으로 쓸 수 없다.
            Type = type;
            Amount = Guard.NotNegative(amount, nameof(amount));
        }

        public static Currency Tangerines(double amount)
        {
            // 가장 자주 쓰는 귤을 짧게 만든다.
            return new Currency(CurrencyType.Tangerine, amount);
        }

        public static Currency Seeds(double amount)
        {
            // 황금 씨앗을 짧게 만든다.
            return new Currency(CurrencyType.GoldenSeed, amount);
        }

        public static Currency operator +(Currency left, Currency right)
        {
            // 같은 종류만 더하고, double의 끝을 넘으면 가장 큰 값에서 멈춘다.
            EnsureSameType(left, right);
            return new Currency(left.Type, Math.Min(double.MaxValue, left.Amount + right.Amount));
        }

        public static Currency operator -(Currency left, Currency right)
        {
            // 같은 종류만 빼고, 모자라면 0에서 멈춘다.
            EnsureSameType(left, right);
            return new Currency(left.Type, Math.Max(0, left.Amount - right.Amount));
        }

        public static bool operator >=(Currency left, Currency right)
        {
            // 같은 종류끼리 금액을 비교한다.
            EnsureSameType(left, right);
            return left.Amount >= right.Amount;
        }

        public static bool operator <=(Currency left, Currency right)
        {
            // 같은 종류끼리 금액을 비교한다.
            EnsureSameType(left, right);
            return left.Amount <= right.Amount;
        }

        public bool Equals(Currency other)
        {
            // 종류와 금액이 모두 같아야 같은 값이다.
            return Type == other.Type && Amount.Equals(other.Amount);
        }

        public override bool Equals(object obj)
        {
            // Currency일 때만 값으로 비교한다.
            return obj is Currency other && Equals(other);
        }

        public override int GetHashCode()
        {
            // 종류와 금액을 함께 섞는다.
            return HashCode.Combine(Type, Amount);
        }

        public override string ToString()
        {
            // 화면에 적는 큰 숫자 형식으로 바꾼다.
            return NumberFormatter.Format(Amount);
        }

        private static void EnsureSameType(Currency left, Currency right)
        {
            // 귤과 씨앗을 섞어 계산하는 실수를 바로 알린다.
            if (left.Type != right.Type)
            {
                throw new InvalidOperationException($"다른 종류의 재화끼리는 계산할 수 없습니다: {left.Type}, {right.Type}");
            }
        }
    }
}
