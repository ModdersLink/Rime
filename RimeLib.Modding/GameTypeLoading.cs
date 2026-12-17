using RimeLib.Frostbite;
using RimeLib.Serialization;
using RimeLib.Serialization.Types;

namespace RimeLib.Modding;

/// <summary>The EBX types a game is read with (PLAN_MULTIGAME.md, phase 5).</summary>
public static class GameTypeLoading
{
    /// <summary>
    /// The game's generated types, RimeLib.Serialization.&lt;<paramref name="p_GameName"/>&gt;. The engines have no
    /// types of their own, so a game is always read with its own.
    /// </summary>
    /// <exception cref="NotSupportedException">No game is named, or its types are missing or for another engine.</exception>
    public static GameTypes For(EngineType p_Engine, string? p_GameName)
    {
        if (string.IsNullOrWhiteSpace(p_GameName))
            throw new NotSupportedException($"Name the game's internal name (Venice, Warsaw, Havana): a {p_Engine} game is read with its own types.");
        if (!GameTypes.TryLoad(p_GameName.Trim(), out var s_Game))
            throw new NotSupportedException($"There are no types for {p_GameName}: {GameTypes.AssemblyName(p_GameName.Trim())} is missing. generate_types makes it.");
        if (s_Game.Engine != p_Engine)
            throw new NotSupportedException($"{p_GameName}'s types are for {s_Game.Engine}, not {p_Engine}.");
        return s_Game;
    }
}
