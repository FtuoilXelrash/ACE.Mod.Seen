namespace Seen;

[HarmonyPatch]
public static class Repair
{
    [HarmonyPatch(typeof(PlayerManager), nameof(PlayerManager.Initialize))]
    [HarmonyPostfix]
    public static void PostInitialize()
    {
        if (!Mod.Settings.RepairStaleLogoffs)
            return;

        try
        {
            var now = Time.GetUnixTime();
            var fixedCount = 0;

            foreach (var player in PlayerManager.GetAllOffline())
            {
                var repaired = LastSeen.ResolveLogoff(
                    player.GetProperty(PropertyFloat.LoginTimestamp),
                    player.GetProperty(PropertyFloat.LogoffTimestamp),
                    player.GetProperty(Characters.SeenTimestamp),
                    now);

                if (repaired == null)
                    continue;

                player.SetProperty(PropertyFloat.LogoffTimestamp, repaired.Value);
                fixedCount++;
            }

            ModManager.Log(fixedCount == 0
                ? "Seen: no characters were left online by a crash."
                : $"Seen: set the logoff time of {fixedCount} character{(fixedCount == 1 ? "" : "s")} left online by a crash or hard stop.");
        }
        catch (Exception ex)
        {
            ModManager.Log($"Seen: could not repair stale logoff times: {ex.Message}", ModManager.LogLevel.Error);
        }
    }
}
