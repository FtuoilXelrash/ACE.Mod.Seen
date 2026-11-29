using System.Collections.Concurrent;

namespace Seen;

public static class SeenCommand
{
    private static readonly ConcurrentDictionary<uint, double> NextUse = new();

    public static void Reset() => NextUse.Clear();

    [CommandHandler("seen", AccessLevel.Player, CommandHandlerFlag.None, -1, "Shows when a character was last seen", "<character name>")]
    public static void Handle(Session session, params string[] parameters)
    {
        var settings = Mod.Settings;

        if (!settings.Enabled)
        {
            Mod.Reply(session, "/seen is currently disabled.");
            return;
        }

        var name = string.Join(' ', parameters).Trim().Trim('"');

        if (name.Length == 0)
        {
            Mod.Reply(session, "Usage: /seen <character name>");
            return;
        }

        var requester = session?.Player;
        var bypass = session == null || session.AccessLevel >= settings.BypassAccessLevel;
        var now = Time.GetUnixTime();

        if (!bypass && IsCoolingDown(session!, now, settings.CooldownSeconds))
            return;

        var target = PlayerManager.FindByName(name, out var online);

        if (target == null || target.IsDeleted || target.IsPendingDeletion)
        {
            Mod.Reply(session, $"No character named {name} was found.");
            return;
        }

        var viewer = requester == null ? new Viewer(bypass, 0, 0, null, false) : Characters.AsViewer(requester, bypass);

        if (!Rules.Allowed(settings, viewer, Characters.AsSubject(target, now)))
        {
            Mod.Reply(session, $"You cannot check {target.Name}.");
            return;
        }

        Mod.Reply(session, online ? $"{target.Name} is online now." : Describe(target, now));
    }

    private static bool IsCoolingDown(Session session, double now, double cooldown)
    {
        var account = session.AccountId;

        if (NextUse.TryGetValue(account, out var next) && now < next)
        {
            Mod.Reply(session, $"You can use /seen again in {Math.Ceiling(next - now):0} seconds.");
            return true;
        }

        NextUse[account] = now + Math.Max(0, cooldown);
        return false;
    }

    private static string Describe(IPlayer target, double now)
    {
        var (when, recorded) = LastSeen.Resolve(
            target.GetProperty(PropertyFloat.LoginTimestamp),
            target.GetProperty(PropertyFloat.LogoffTimestamp),
            target.GetProperty(Characters.SeenTimestamp),
            now);

        if (when == null)
            return $"There is no record of when {target.Name} was last seen.";

        var ago = LastSeen.Describe(now - when.Value);

        return recorded
            ? $"{target.Name} was last seen {ago} ago."
            : $"{target.Name} was last seen about {ago} ago. The logout was not recorded.";
    }
}
