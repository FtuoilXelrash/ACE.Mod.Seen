# ACE.Mod.Seen

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4)
![Version](https://img.shields.io/badge/version-1.0.1-2E7D32)
![License](https://img.shields.io/badge/license-GPL--3.0-blue)

/seen mod for [ACEmulator (ACE)](https://github.com/ACEmulator/ACE) servers.

Adds `/seen <character name>`, which shows when a character was last seen, with rules on who may check whom. Only the player who types it sees the command and the reply.

Licensed under the GNU GPL v3. See [LICENSE](LICENSE).

## Building

You need the .NET 10 SDK and a .NET 10 build of the ACE server.

Set your own paths in a file named `Seen.csproj.user`, next to `Seen.csproj`. `.gitignore` lists `*.user`, so it is never published.

```xml
<Project>
    <PropertyGroup>
        <ACEPath>C:\YOUR\PATH\TO\ACE\DLL\FOLDER</ACEPath>
        <OutputPath>C:\YOUR\MOD\OUTPUT\PATH\$(AssemblyName)</OutputPath>
    </PropertyGroup>
</Project>
```

| Path | Meaning | Default without the file |
|---|---|---|
| `ACEPath` | Folder holding the ACE server DLL files | `C:\ACE\Server` |
| `OutputPath` | Where the compiled mod is written | `bin\Seen\` in the project folder |

```bash
dotnet build Seen.sln -c Release
```

A release build also creates `Seen.zip` beside the output folder.

## Installation

Copy `Seen.dll` and `Meta.json` into a folder named `Seen` inside your server's mods directory (`ModsDirectory` in `Config.js`). In game, `/mod list` shows whether it is active.

## Replies

| Situation | Reply |
|---|---|
| Online | `Bob is online now.` |
| Offline | `Bob was last seen 2 days, 4 hours ago.` |
| The server stopped before the logout was saved | `Bob was last seen about 2 days, 4 hours ago. The logout was not recorded.` |
| Not permitted | `You cannot check Bob.` |
| Unknown name | `No character named Bob was found.` |

## Who Can Check Whom

The first rule that applies decides:

| Order | Rule | Setting |
|---|---|---|
| 1 | Admins can check anyone, including staff, with no cooldown | `BypassAccessLevel` |
| 2 | Staff characters cannot be checked by anyone else | Always |
| 3 | Players can check characters on their own account | `CheckOwnCharacters` |
| 4 | A monarch can check anyone in the allegiance | `MonarchCanCheckAllegiance` |
| 5 | An allegiance officer can check anyone in the allegiance | `OfficersCanCheckAllegiance` |
| 6 | Allegiance members can check each other | `AllegianceMembersCanCheckEachOther` |
| 7 | Anyone can check a character that is not a player killer | `PlayersCanCheckNonPlayerKillers` |
| 8 | Everything else is refused | |

`AllegianceMembersSeePlayerKillers` decides whether rule 6 includes player killers.

A staff character is any character on an account above player access, or one flagged as staff.

## Player Killers

A character counts as a player killer, online or offline, when any of these is true:

- The server property `pk_server` or `pkl_server` is on. Every character then counts
- The character is PK, PKLite or PK free
- The character is under ACE's temporary non-PK period after a PK death
- The character was PK or PKLite within `RecentPlayerKillerSeconds`

The last rule keeps recently killed characters hidden, including PKLite characters, whom ACE makes non-PK right after death.

## Settings

`Settings.json` is created in the mod folder on first start.

| Setting | Default | Meaning |
|---|---|---|
| `Enabled` | true | Turns `/seen` on or off |
| `CooldownSeconds` | 60 | Wait between uses, per account. Refused and unknown names count |
| `BypassAccessLevel` | Admin | Lowest access level that skips the rules and cooldown |
| `CheckOwnCharacters` | true | Own account characters can be checked |
| `MonarchCanCheckAllegiance` | true | Monarch rule |
| `OfficersCanCheckAllegiance` | true | Officer rule |
| `AllegianceMembersCanCheckEachOther` | true | Member rule |
| `AllegianceMembersSeePlayerKillers` | true | The member rule includes player killers |
| `PlayersCanCheckNonPlayerKillers` | true | Anyone can check non player killers |
| `RecentPlayerKillerSeconds` | 1800 | How long a former player killer stays hidden. 0 turns this off |
| `StampSeconds` | 60 | How often an online character's last seen time is updated |
| `RepairStaleLogoffs` | true | At server start, set the logout time of characters left online by a crash or hard stop |

## Commands

| Command | Access | Action |
|---|---|---|
| `/seen <character name>` | Player | Show when a character was last seen |
| `/seenconfig list` | Admin | Show the settings |
| `/seenconfig set <name> <value>` | Admin | Change and save a setting |
| `/seenconfig reload` | Admin | Reload `Settings.json` |

## How Last Seen Works

ACE records when each character logs in and out. A game client that crashes is logged out by the server, so its time is recorded.

If the server itself stops without logging players out, no logout is recorded. The mod saves a time on each online character, which ACE stores with its regular character save, about every 5 minutes. After a server crash the reply is therefore approximate.

When the server starts, the mod finds every character whose login is newer than its logout. Nobody can be online at that point, so these were left online by a crash or hard stop. The mod sets their logout time to the newer of the login and the last saved time, and the log shows how many were fixed. This also corrects other tools that treat a login newer than the logout as online. Until the next start, a character that was online when the server stopped still looks online to those tools.

No extra database is needed. The mod stores two numbers on each character: `PropertyFloat` 9920 (last seen) and 9921 (player killer protection).

## Live Test

| # | Test | Expected |
|---|---|---|
| 1 | `/seen` an online non-PK character | Online |
| 2 | Log it off, then check again | Time since logout |
| 3 | Check a PK from an unrelated character | Refused |
| 4 | Kill that PK, check within its protection time | Refused |
| 5 | Check from its monarch, an officer and a member | Allowed |
| 6 | Check a staff character as a player, then as an admin | Refused for the player, allowed for the admin |
| 7 | Use `/seen` twice quickly | Cooldown message |
| 8 | Set `pk_server` true and check a non-PK stranger | Refused |
| 9 | Close a game client without logging out | Time is recorded |
| 10 | Stop the server process with a character online, restart and check | Approximate time |
| 11 | After test 10, look at the start log | The log says one character was fixed, and tools that read login and logout no longer show it online |
