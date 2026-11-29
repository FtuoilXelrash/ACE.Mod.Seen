namespace Seen;

public class Mod : IHarmonyMod
{
    private const string HarmonyId = "Seen";

    private readonly Harmony harmony = new(HarmonyId);

    private static string settingsPath = "";

    public static Settings Settings { get; private set; } = new();

    public void Initialize()
    {
        settingsPath = Path.Combine(this.GetFolder(), Settings.FileName);
        Settings = new Settings();

        if (File.Exists(settingsPath))
        {
            if (!TryReload(out var error))
                ModManager.Log($"Error loading Seen settings, using defaults: {error}", ModManager.LogLevel.Error);
        }
        else if (!TrySave(out var error))
            ModManager.Log($"Error saving Seen settings: {error}", ModManager.LogLevel.Error);

        harmony.PatchAll(typeof(Mod).Assembly);

        ModManager.Log("Seen started.");
    }

    public void Dispose()
    {
        harmony.UnpatchAll(HarmonyId);
        SeenCommand.Reset();

        ModManager.Log("Seen stopped.");
    }

    public static bool TryReload(out string error)
    {
        try
        {
            Settings = Settings.Load(settingsPath);
            error = "";
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    public static bool TrySave(out string error)
    {
        try
        {
            Settings.Save(settingsPath);
            error = "";
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    public static void Reply(Session? session, string message)
    {
        if (session?.Player != null)
            session.Player.SendMessage(message);
        else
            Console.WriteLine(message);
    }
}
