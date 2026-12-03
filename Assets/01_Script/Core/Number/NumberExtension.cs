using System;
using System.Globalization;

// 큰 숫자를 1.50K, 2.30M처럼 단위를 붙여 줄여 적는 확장 메서드 모음.
public static class NumberExtension
{
    // 1,000배마다 붙이는 단위. 0번은 1,000 미만이라 단위가 없다.
    private static readonly string[] Units = { "", "K", "M", "B", "T", "Qa", "Qi", "Sx", "Sp", "Oc", "No", "Dc" };

    public static string ToFormattedString(this double value)
    {
        // 1,000 이상이면 1,000으로 나누며 단위를 한 칸씩 올린다.
        int unitIndex = 0;
        double scaled = value;
        while (scaled >= 1000 && unitIndex < Units.Length - 1)
        {
            scaled /= 1000;
            unitIndex++;
        }

        // 반올림해서 1000이 되는 값은 다음 단위로 올린다.
        if (Math.Round(scaled, MidpointRounding.AwayFromZero) >= 1000 && unitIndex < Units.Length - 1)
        {
            scaled /= 1000;
            unitIndex++;
        }

        // 단위가 없으면 소수 없이, 있으면 반올림한 크기에 맞춰 0~2자리로 정한다.
        int decimals = 0;
        if (unitIndex > 0 && Math.Round(scaled, 1, MidpointRounding.AwayFromZero) < 100)
        {
            decimals = Math.Round(scaled, 2, MidpointRounding.AwayFromZero) < 10 ? 2 : 1;
        }

        // 정한 자릿수로 반올림하고, 기기 언어와 관계없이 마침표 소수점으로 적는다.
        double rounded = Math.Round(scaled, decimals, MidpointRounding.AwayFromZero);
        return rounded.ToString("F" + decimals, CultureInfo.InvariantCulture) + Units[unitIndex];
    }
}
