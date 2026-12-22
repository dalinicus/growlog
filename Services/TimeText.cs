namespace grow_log.Services;

public static class TimeText
{
    public static string Ago(DateTimeOffset when)
    {
        var span = DateTimeOffset.UtcNow - when;
        return span.TotalMinutes switch
        {
            < 1 => "just now",
            < 60 => $"{(int)span.TotalMinutes} min ago",
            < 24 * 60 => $"{(int)span.TotalHours} h ago",
            < 48 * 60 => "yesterday",
            _ => $"{(int)span.TotalDays} days ago",
        };
    }
}
