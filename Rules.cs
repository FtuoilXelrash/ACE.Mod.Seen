namespace Seen;

public sealed record Viewer(bool Bypass, uint AccountId, uint Id, uint? MonarchId, bool Officer);

public sealed record Subject(bool Staff, uint AccountId, uint Id, uint? MonarchId, bool PlayerKiller);

public static class Rules
{
    public static bool Allowed(Settings settings, Viewer viewer, Subject subject)
    {
        if (viewer.Bypass)
            return true;

        if (subject.Staff)
            return false;

        if (settings.CheckOwnCharacters && viewer.AccountId == subject.AccountId)
            return true;

        if (SameAllegiance(viewer, subject))
        {
            var monarch = (viewer.MonarchId ?? viewer.Id) == viewer.Id;

            if (monarch && settings.MonarchCanCheckAllegiance)
                return true;

            if (viewer.Officer && settings.OfficersCanCheckAllegiance)
                return true;

            if (settings.AllegianceMembersCanCheckEachOther && (!subject.PlayerKiller || settings.AllegianceMembersSeePlayerKillers))
                return true;
        }

        return settings.PlayersCanCheckNonPlayerKillers && !subject.PlayerKiller;
    }

    private static bool SameAllegiance(Viewer viewer, Subject subject)
    {
        if (viewer.MonarchId == null && subject.MonarchId == null)
            return false;

        return (viewer.MonarchId ?? viewer.Id) == (subject.MonarchId ?? subject.Id);
    }
}
