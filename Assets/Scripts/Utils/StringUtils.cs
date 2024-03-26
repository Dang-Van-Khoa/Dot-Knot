public class StringUtils
{
    public static string FormatTimeLeftWithDay(long second)
    {
        var d = second / 86400;
        var h = (second - d * 86400) / 3600;
        var m = (second - d * 86400 - h * 3600) / 60;
        var s = second - d * 86400 - h * 3600 - m * 60;
        return d == 0 ? $"{h:D2}:{m:D2}:{s:D2}" : $"{d} ngày {h:D2}:{m:D2}:{s:D2}";
    }

    public static string FormatTimeLeft(long second)
    {
        var h = second / 3600;
        var m = (second - h * 3600) / 60;
        var s = second - h * 3600 - m * 60;
        return h == 0 ?  $"{m:D2}:{s:D2}" : $"{h:D2}:{m:D2}:{s:D2}";
    }
}