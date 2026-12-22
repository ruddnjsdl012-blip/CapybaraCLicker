using System;

namespace CitrusFarm.Domain
{
    // 서버에서 받은 기획 값이 말이 되는지 확인하는 검사 모음.
    public static class Guard
    {
        public static string NotEmpty(string value, string name)
        {
            // 비어 있는 글자는 쓸 수 없다.
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException($"{name}이(가) 비어 있습니다.", name);
            }

            return value;
        }

        public static double Positive(double value, string name)
        {
            // 0보다 큰 유한한 수여야 한다.
            if (double.IsNaN(value) || double.IsInfinity(value) || value <= 0)
            {
                throw new ArgumentOutOfRangeException(name, value, $"{name}은(는) 0보다 큰 유한한 수여야 합니다.");
            }

            return value;
        }

        public static double NotNegative(double value, string name)
        {
            // 0 이상의 유한한 수여야 한다.
            if (double.IsNaN(value) || double.IsInfinity(value) || value < 0)
            {
                throw new ArgumentOutOfRangeException(name, value, $"{name}은(는) 0 이상의 유한한 수여야 합니다.");
            }

            return value;
        }

        public static int NotNegative(int value, string name)
        {
            // 0 이상이어야 한다.
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(name, value, $"{name}은(는) 0 이상이어야 합니다.");
            }

            return value;
        }
    }
}
