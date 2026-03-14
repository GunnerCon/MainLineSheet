using System;

public static class TimeHelper
{
    public static DateTime NowVietnam()
    {
        return TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow,
            TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time"));
    }
}
