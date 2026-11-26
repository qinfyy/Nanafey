using Ellen.Configuration;

namespace Ellen.Utility;

public static class Time
{
    public static TimeZoneInfo TimeZone => TimeZoneInfo.FindSystemTimeZoneById(Config.Server.TimeZone);
    public static DateTimeOffset Now => TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, TimeZone);
}
