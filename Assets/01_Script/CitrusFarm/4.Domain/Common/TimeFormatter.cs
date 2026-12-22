using System;

namespace CitrusFarm.Domain
{
    // 초를 「1시간 5분」처럼 읽기 쉬운 글자로 바꾸는 클래스.
    public static class TimeFormatter
    {
        public static string Format(double seconds)
        {
            // 음수는 0초로 보고 정수 초로 버린다.
            int total = (int)Math.Min(Math.Max(0, seconds), 360000000);
            int hours = total / 3600;
            int minutes = total / 60 % 60;

            // 가장 큰 두 단위까지만 적는다.
            if (hours > 0)
            {
                return minutes > 0 ? $"{hours}시간 {minutes}분" : $"{hours}시간";
            }

            if (minutes > 0)
            {
                return total % 60 > 0 ? $"{minutes}분 {total % 60}초" : $"{minutes}분";
            }

            return $"{total}초";
        }
    }
}
