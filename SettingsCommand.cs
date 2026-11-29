using System.Globalization;
using System.Reflection;

namespace Seen;

public static class SettingsCommand
{
    [CommandHandler("seenconfig", AccessLevel.Admin, CommandHandlerFlag.None, -1, "Manage Seen settings", "list|set <name> <value>|reload")]
    public static void Handle(Session session, params string[] parameters)
    {
        var action = parameters.Length > 0 ? parameters[0].ToLowerInvariant() : "list";

        switch (action)
        {
            case "list":
                foreach (var property in Properties())
                    Mod.Reply(session, $"{property.Name} = {Format(property.GetValue(Mod.Settings))}");
                break;

            case "set" when parameters.Length == 3:
                Set(session, parameters[1], parameters[2]);
                break;

            case "reload":
                Mod.Reply(session, Mod.TryReload(out var error) ? "Settings reloaded." : $"Reload failed: {error}");
                break;

            default:
                Mod.Reply(session, "Usage: /seenconfig list | set <name> <value> | reload");
                break;
        }
    }

    private static void Set(Session session, string name, string text)
    {
        var property = Properties().FirstOrDefault(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

        if (property == null)
        {
            Mod.Reply(session, $"Unknown setting: {name}");
            return;
        }

        if (!TryParse(property.PropertyType, text, out var value))
        {
            Mod.Reply(session, $"'{text}' is not a valid value for {property.Name}.");
            return;
        }

        var previous = property.GetValue(Mod.Settings);
        property.SetValue(Mod.Settings, value);

        if (!Mod.TrySave(out var error))
        {
            property.SetValue(Mod.Settings, previous);
            Mod.Reply(session, $"Could not save settings: {error}");
            return;
        }

        Mod.Reply(session, $"{property.Name} = {Format(value)}");
        ModManager.Log($"{session?.Player?.Name ?? "Console"} set Seen {property.Name} to {Format(value)}");
    }

    private static bool TryParse(Type type, string text, out object? value)
    {
        if (type.IsEnum)
            return Enum.TryParse(type, text, true, out value) && Enum.IsDefined(type, value!);

        try
        {
            value = Convert.ChangeType(text, type, CultureInfo.InvariantCulture);
            return value is not double number || (double.IsFinite(number) && number >= 0);
        }
        catch (Exception)
        {
            value = null;
            return false;
        }
    }

    private static IEnumerable<PropertyInfo> Properties() => typeof(Settings).GetProperties(BindingFlags.Public | BindingFlags.Instance);

    private static string Format(object? value) => Convert.ToString(value, CultureInfo.InvariantCulture) ?? "";
}
