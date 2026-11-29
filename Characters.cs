namespace Seen;

public static class Characters
{
    public const PropertyFloat SeenTimestamp = (PropertyFloat)9920;
    public const PropertyFloat PlayerKillerUntil = (PropertyFloat)9921;

    private const PlayerKillerStatus KillerStatuses = PlayerKillerStatus.PK | PlayerKillerStatus.PKLite | PlayerKillerStatus.Free;

    private static readonly PropertyBool[] StaffFlags =
    {
        PropertyBool.IsAdmin,
        PropertyBool.IsArch,
        PropertyBool.IsPsr,
        PropertyBool.IsSentinel,
        PropertyBool.IsAdvocate,
    };

    public static bool HasKillerStatus(IPlayer player)
    {
        var status = (PlayerKillerStatus)(player.GetProperty(PropertyInt.PlayerKillerStatus) ?? (int)PlayerKillerStatus.NPK);

        return (status & KillerStatuses) != 0;
    }

    public static bool IsPlayerKiller(IPlayer player, double now)
    {
        return PropertyManager.GetBool("pk_server").Item ||
               PropertyManager.GetBool("pkl_server").Item ||
               HasKillerStatus(player) ||
               player.GetProperty(PropertyFloat.MinimumTimeSincePk) != null ||
               player.GetProperty(PlayerKillerUntil) > now;
    }

    public static bool IsStaff(IPlayer player)
    {
        return (player.Account != null && player.Account.AccessLevel > (uint)AccessLevel.Player) ||
               StaffFlags.Any(flag => player.GetProperty(flag) == true);
    }

    public static Viewer AsViewer(Player player, bool bypass)
    {
        return new Viewer(bypass, player.Account.AccountId, player.Guid.Full, player.MonarchId, (player.AllegianceOfficerRank ?? 0) > 0);
    }

    public static Subject AsSubject(IPlayer player, double now)
    {
        return new Subject(IsStaff(player), player.Account?.AccountId ?? 0, player.Guid.Full, player.MonarchId, IsPlayerKiller(player, now));
    }
}
