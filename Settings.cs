namespace Seen;

public class Settings
{
    public const string FileName = "Settings.json";

    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
        Converters = { new JsonStringEnumConverter() },
    };

    public bool Enabled { get; set; } = true;
    public double CooldownSeconds { get; set; } = 60;
    public AccessLevel BypassAccessLevel { get; set; } = AccessLevel.Admin;
    public bool CheckOwnCharacters { get; set; } = true;
    public bool MonarchCanCheckAllegiance { get; set; } = true;
    public bool OfficersCanCheckAllegiance { get; set; } = true;
    public bool AllegianceMembersCanCheckEachOther { get; set; } = true;
    public bool AllegianceMembersSeePlayerKillers { get; set; } = true;
    public bool PlayersCanCheckNonPlayerKillers { get; set; } = true;
    public double RecentPlayerKillerSeconds { get; set; } = 1800;
    public double StampSeconds { get; set; } = 60;
    public bool RepairStaleLogoffs { get; set; } = true;

    public static Settings Load(string path)
    {
        return JsonSerializer.Deserialize<Settings>(File.ReadAllText(path), Options)
            ?? throw new InvalidDataException($"{FileName} is empty.");
    }

    public void Save(string path)
    {
        File.WriteAllText(path, JsonSerializer.Serialize(this, Options));
    }
}
