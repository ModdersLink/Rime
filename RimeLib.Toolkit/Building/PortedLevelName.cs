using System.Text.RegularExpressions;

namespace RimeLib.Toolkit.Building;

/// <summary>
/// The name of a level that is made from one of another game. A map list takes any level that has the given text somewhere in its
/// name, so no name may be a part of another one or of one of the game's own levels, nor have one of those in it. All are
/// GAME_LEVEL_MODE, where the level has no '_' and every mode has two letters, e.g. BC2_005_CQ for mp_005 with ConquestSmall0.
/// </summary>
public static partial class PortedLevelName
{
    /// <summary>The modes by their names without the 0 that most of them end with.</summary>
    private static readonly Dictionary<string, string> s_Modes = new(StringComparer.OrdinalIgnoreCase)
    {
        ["ConquestLarge"] = "CL", ["ConquestSmall"] = "CQ", ["ConquestAssaultLarge"] = "AL", ["ConquestAssaultSmall"] = "AC", ["ConquestAssaultSmall1"] = "AN",
        ["RushLarge"] = "RU", ["SquadRush"] = "SR", ["SquadDeathMatch"] = "SD", ["TeamDeathMatch"] = "TD", ["TeamDeathMatchC"] = "TC", ["Domination"] = "DM",
        ["GunMaster"] = "GM", ["TankSuperiority"] = "TS", ["Scavenger"] = "SV", ["AirSuperiority"] = "AS", ["CaptureTheFlag"] = "CF",
    };

    /// <summary>What the levels of Bad Company 2 for one mode end with, by the mode.</summary>
    private static readonly Dictionary<string, string[]> s_Variants = new() { ["CQ"] = ["CQ"], ["RU"] = ["GR", "R"], ["SR"] = ["SR"], ["SD"] = ["SDM"] };

    public static IEnumerable<string> Modes => s_Modes.Keys;

    [GeneratedRegex("^[A-Za-z0-9]+$")]
    private static partial Regex Plain { get; }

    /// <param name="p_Game">The short name of the game that the level is from, e.g. BC2.</param>
    /// <param name="p_Level">The level there, e.g. levels/mp_005 or MP_Prison.</param>
    /// <param name="p_Mode">The mode it is made for, as the map list names it.</param>
    /// <param name="p_Own">The mode of the level itself, for a game that has a level for each. The level made for another one has both in its name.</param>
    /// <exception cref="BuildException">The mode or the level cannot be in a name.</exception>
    public static string For(string p_Game, string p_Level, string p_Mode, string? p_Own = null)
    {
        var s_Parts = p_Level[(p_Level.LastIndexOf('/') + 1)..].Split('_').Where(p_P => !p_P.Equals("MP", StringComparison.OrdinalIgnoreCase)).ToList();
        var s_Mode = Tag(p_Mode);
        var s_Own = p_Own == null ? s_Mode : Tag(p_Own);
        if (p_Own != null && s_Parts.Count > 0)
        {
            var s_Last = s_Parts[^1];
            // The end is that of the mode when it is all there is of a part, or comes after a number: MP_005GR, but not a level called Harbor.
            foreach (var s_End in s_Variants.GetValueOrDefault(s_Own, []).Where(p_E => s_Last.EndsWith(p_E, StringComparison.OrdinalIgnoreCase)))
            {
                var s_Rest = s_Last[..^s_End.Length];
                if (s_Rest.Length > 0 && !char.IsDigit(s_Rest[^1]))
                    continue;
                s_Parts[^1] = s_Rest;
                break;
            }
        }

        var s_Level = string.Concat(s_Parts) + (s_Own == s_Mode ? "" : s_Own);
        if (!Plain.IsMatch(p_Game) || !Plain.IsMatch(s_Level))
            throw new BuildException(BuildError.InvalidInput, $"There is no name for the level '{p_Level}' of {p_Game}: it can only have letters, digits and '_'.");
        return $"{p_Game}_{s_Level}_{s_Mode}";
    }

    private static string Tag(string p_Mode) =>
        s_Modes.TryGetValue(p_Mode.EndsWith('0') ? p_Mode[..^1] : p_Mode, out var s_Tag) ? s_Tag : throw new BuildException(BuildError.InvalidInput, $"'{p_Mode}' is no game mode of a ported level.");
}
