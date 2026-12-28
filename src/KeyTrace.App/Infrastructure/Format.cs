using System.Globalization;

namespace KeyTrace.App.Infrastructure;

/// <summary>统一的数字/时长格式化。</summary>
public static class Format
{
    private static readonly CultureInfo EnglishCulture = CultureInfo.GetCultureInfo("en-US");

    public static string Number(long value) => value.ToString("N0", CultureInfo.CurrentCulture);

    public static string Number(int value) => value.ToString("N0", CultureInfo.CurrentCulture);

    public static string Number(double value) => value.ToString("N0", CultureInfo.CurrentCulture);

    /// <summary>紧凑数字：中文用万/亿，英文用 k/M/B，用于坐标轴与卡片。</summary>
    public static string Compact(double value)
    {
        var absolute = Math.Abs(value);
        if (Loc.IsEnglish)
        {
            return absolute switch
            {
                >= 1_000_000_000 => (value / 1_000_000_000).ToString("0.#", CultureInfo.CurrentCulture) + "B",
                >= 1_000_000 => (value / 1_000_000).ToString("0.#", CultureInfo.CurrentCulture) + "M",
                >= 1_000 => (value / 1_000).ToString("0.#", CultureInfo.CurrentCulture) + "k",
                _ => value.ToString("0.#", CultureInfo.CurrentCulture),
            };
        }

        return absolute switch
        {
            >= 100_000_000 => (value / 100_000_000).ToString("0.#", CultureInfo.CurrentCulture) + "亿",
            >= 10_000 => (value / 10_000).ToString("0.#", CultureInfo.CurrentCulture) + "万",
            >= 1_000 => (value / 1_000).ToString("0.#", CultureInfo.CurrentCulture) + "k",
            _ => value.ToString("0.#", CultureInfo.CurrentCulture),
        };
    }

    /// <summary>米 → 米/公里，保留一位小数。</summary>
    public static string Distance(double meters)
    {
        if (double.IsNaN(meters) || meters < 0)
        {
            return "0 m";
        }

        if (meters >= 100_000)
        {
            return (meters / 1000.0).ToString("N0", CultureInfo.CurrentCulture) + " km";
        }

        if (meters >= 1000)
        {
            return (meters / 1000.0).ToString("0.0", CultureInfo.CurrentCulture) + " km";
        }

        return meters.ToString("0.#", CultureInfo.CurrentCulture) + " m";
    }

    /// <summary>分钟 → 中文 "3 小时 12 分" / 英文 "3h 12m"。</summary>
    public static string Duration(int minutes)
    {
        if (Loc.IsEnglish)
        {
            if (minutes <= 0)
            {
                return "0m";
            }

            var enHours = minutes / 60;
            var enRest = minutes % 60;
            if (enHours <= 0)
            {
                return enRest + "m";
            }

            return enRest == 0 ? $"{enHours}h" : $"{enHours}h {enRest}m";
        }

        if (minutes <= 0)
        {
            return "0 分";
        }

        var hours = minutes / 60;
        var rest = minutes % 60;

        if (hours <= 0)
        {
            return rest + " 分";
        }

        return rest == 0 ? $"{hours} 小时" : $"{hours} 小时 {rest} 分";
    }

    public static string Percent(double value)
    {
        var sign = value > 0 ? "+" : string.Empty;
        return sign + value.ToString("0.#", CultureInfo.CurrentCulture) + "%";
    }

    public static string Hour(int hour) => $"{hour:00}:00";

    public static string Weekday(DateOnly date) => date.DayOfWeek switch
    {
        DayOfWeek.Monday => Loc.Pick("周一", "Mon"),
        DayOfWeek.Tuesday => Loc.Pick("周二", "Tue"),
        DayOfWeek.Wednesday => Loc.Pick("周三", "Wed"),
        DayOfWeek.Thursday => Loc.Pick("周四", "Thu"),
        DayOfWeek.Friday => Loc.Pick("周五", "Fri"),
        DayOfWeek.Saturday => Loc.Pick("周六", "Sat"),
        _ => Loc.Pick("周日", "Sun"),
    };

    /// <summary>坐标轴用短星期：中文 "一" / 英文 "Mon"。</summary>
    public static string WeekdayShort(DateOnly date) => date.DayOfWeek switch
    {
        DayOfWeek.Monday => Loc.Pick("一", "Mon"),
        DayOfWeek.Tuesday => Loc.Pick("二", "Tue"),
        DayOfWeek.Wednesday => Loc.Pick("三", "Wed"),
        DayOfWeek.Thursday => Loc.Pick("四", "Thu"),
        DayOfWeek.Friday => Loc.Pick("五", "Fri"),
        DayOfWeek.Saturday => Loc.Pick("六", "Sat"),
        _ => Loc.Pick("日", "Sun"),
    };

    public static string ShortDate(DateOnly date) => Loc.IsEnglish
        ? date.ToString("MMM d", EnglishCulture)
        : $"{date.Month}/{date.Day}";

    public static string ChineseDate(DateOnly date) => Loc.IsEnglish
        ? date.ToString("MMMM d, yyyy", EnglishCulture)
        : $"{date.Year} 年 {date.Month} 月 {date.Day} 日";

    public static string MonthName(DateOnly date) => Loc.IsEnglish
        ? date.ToString("MMMM", EnglishCulture)
        : $"{date.Month} 月";

    public static string MonthDay(DateOnly date) => Loc.IsEnglish
        ? date.ToString("MMMM d", EnglishCulture)
        : $"{date.Month} 月 {date.Day} 日";

    public static string Days(int days) => Loc.IsEnglish
        ? $"{days} {(days == 1 ? "day" : "days")}"
        : $"{days} 天";
}
