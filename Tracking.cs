namespace Seen;

[HarmonyPatch]
public static class Tracking
{
    private const double RefreshMarginSeconds = 30;

    [HarmonyPatch(typeof(Player), nameof(Player.PlayerEnterWorld))]
    [HarmonyPrefix]
    public static void PreEnterWorld(Player __instance) => Stamp(__instance);

    [HarmonyPatch(typeof(Player), "FinalizeLogout")]
    [HarmonyPrefix]
    public static void PreFinalizeLogout(Player __instance) => Stamp(__instance);

    [HarmonyPatch(typeof(Player), "Die")]
    [HarmonyPrefix]
    public static void PreDie(Player __instance) => MarkPlayerKiller(__instance, Time.GetUnixTime());

    [HarmonyPatch(typeof(Player), nameof(Player.Heartbeat))]
    [HarmonyPostfix]
    public static void PostHeartbeat(Player __instance)
    {
        var now = Time.GetUnixTime();

        MarkPlayerKiller(__instance, now);

        if (now - (__instance.GetProperty(Characters.SeenTimestamp) ?? 0) >= Math.Max(0, Mod.Settings.StampSeconds))
            __instance.SetProperty(Characters.SeenTimestamp, now);
    }

    private static void Stamp(Player player)
    {
        var now = Time.GetUnixTime();

        MarkPlayerKiller(player, now);
        player.SetProperty(Characters.SeenTimestamp, now);
    }

    private static void MarkPlayerKiller(Player player, double now)
    {
        if (Mod.Settings.RecentPlayerKillerSeconds <= 0 || !Characters.HasKillerStatus(player))
            return;

        var until = now + Mod.Settings.RecentPlayerKillerSeconds;

        if (Math.Abs(until - (player.GetProperty(Characters.PlayerKillerUntil) ?? 0)) > RefreshMarginSeconds)
            player.SetProperty(Characters.PlayerKillerUntil, until);
    }
}
