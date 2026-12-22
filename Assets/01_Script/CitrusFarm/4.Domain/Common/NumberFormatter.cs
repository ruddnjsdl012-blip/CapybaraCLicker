using System;

namespace CitrusFarm.Domain
{
    // 큰 숫자를 1.23만, 45.6억처럼 한국식 단위로 줄여 적는 클래스.
    public static class NumberFormatter
    {
        // 글자를 담는 배열이 이 길이면 어떤 값이든 들어간다.
        public const int BufferSize = 32;

        // 1만 배마다 붙이는 단위. 0번은 1만 미만이라 단위가 없다.
        private static readonly string[] Units = { "", "만", "억", "조", "경", "해", "자", "양", "구", "간", "정", "재", "극" };

        public static string Format(double value, bool showFraction = false)
        {
            // 배열에 적은 뒤 문자열로 바꾼다. 매 프레임 바뀌는 화면은 Write를 바로 쓴다.
            char[] buffer = new char[BufferSize];
            int length = Write(value, buffer, showFraction);
            return new string(buffer, 0, length);
        }

        // 배열의 start 자리부터 바로 적고 끝 자리를 돌려준다. 문자열을 새로 만들지 않아 가비지가 생기지 않는다.
        public static int Write(double value, char[] buffer, bool showFraction = false, int start = 0)
        {
            // 음수와 NaN은 0으로 적고, 무한대는 기호로 적는다.
            if (double.IsNaN(value) || value < 0)
            {
                value = 0;
            }

            if (double.IsInfinity(value))
            {
                buffer[start] = '∞';
                return start + 1;
            }

            // 1만 이상이면 1만으로 나누며 단위를 한 칸씩 올린다.
            int unitIndex = 0;
            while (value >= 10000 && unitIndex < Units.Length - 1)
            {
                value /= 10000;
                unitIndex++;
            }

            // 가장 큰 단위로도 다 적지 못하면 9999로 막는다.
            value = Math.Min(value, 9999);

            // 단위가 없으면 필요할 때만 소수 한 자리를, 있으면 세 자리가 되도록 소수를 정한다.
            int decimals = unitIndex > 0 ? GetDecimals(value) : showFraction && value < 100 ? 1 : 0;

            // 가진 것보다 많아 보이지 않게 버림한다. 0.1 단위 오차는 아주 작은 값을 더해 막는다.
            int scale = decimals == 2 ? 100 : decimals == 1 ? 10 : 1;
            int scaled = (int)Math.Floor(value * scale + 1e-6);
            int length = WriteInteger(scaled / scale, buffer, start);

            // 소수가 남아 있을 때만 점과 숫자를 적는다.
            int fraction = scaled % scale;
            if (fraction > 0)
            {
                buffer[length++] = '.';
                if (decimals == 2)
                {
                    buffer[length++] = (char)('0' + fraction / 10);
                }

                if (decimals == 1 || fraction % 10 > 0)
                {
                    buffer[length++] = (char)('0' + fraction % 10);
                }
            }

            // 끝에 단위를 붙인다.
            foreach (char letter in Units[unitIndex])
            {
                buffer[length++] = letter;
            }

            return length;
        }

        private static int GetDecimals(double value)
        {
            // 1.23만, 12.3만, 123만처럼 숫자를 세 자리 안팎으로 맞춘다.
            if (value < 10)
            {
                return 2;
            }

            return value < 100 ? 1 : 0;
        }

        private static int WriteInteger(int value, char[] buffer, int start)
        {
            // 천 자리가 있으면 쉼표를 넣는다.
            int length = start;
            if (value >= 1000)
            {
                buffer[length++] = (char)('0' + value / 1000);
                buffer[length++] = ',';
            }

            if (value >= 100)
            {
                buffer[length++] = (char)('0' + value / 100 % 10);
            }

            if (value >= 10)
            {
                buffer[length++] = (char)('0' + value / 10 % 10);
            }

            buffer[length++] = (char)('0' + value % 10);
            return length;
        }
    }
}
