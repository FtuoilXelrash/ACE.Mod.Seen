namespace Seen;

public static class LastSeen
{
    public static (double? When, bool Recorded) Resolve(double? login, double? logoff, double? stamp, double now)
    {
        if (logoff > now)
            logoff = null;

        var newest = Latest(login, stamp);

        if (logoff != null && (newest == null || logoff >= newest))
            return (logoff, true);

        return (Latest(newest, logoff), false);
    }

    public static double? ResolveLogoff(double? login, double? logoff, double? stamp, double now)
    {
        if (login == null || login <= 0)
            return null;

        if (logoff != null && logoff >= login)
            return null;

        var repaired = Math.Max(login.Value, stamp ?? 0);

        return Math.Min(repaired, now);
    }

    public static string Describe(double seconds)
    {
        var time = TimeSpan.FromSeconds(Math.Max(0, seconds));

        if (time.TotalMinutes < 1)
            return "less than a minute";

        if (time.TotalHours < 1)
            return Count(time.Minutes, "minute");

        if (time.TotalDays < 1)
            return Join(Count(time.Hours, "hour"), time.Minutes, "minute");

        return Join(Count((int)time.TotalDays, "day"), time.Hours, "hour");
    }

    private static double? Latest(double? first, double? second)
    {
        if (first == null)
            return second;

        if (second == null)
            return first;

        return Math.Max(first.Value, second.Value);
    }

    private static string Join(string first, int amount, string unit) => amount == 0 ? first : $"{first}, {Count(amount, unit)}";

    private static string Count(int amount, string unit) => $"{amount} {unit}{(amount == 1 ? "" : "s")}";
}
