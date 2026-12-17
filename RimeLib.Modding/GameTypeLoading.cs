using RimeLib.Frostbite;
using RimeLib.Serialization;
using RimeLib.Serialization.Types;

namespace RimeLib.Modding;

/// <summary>The EBX types a game is read with (PLAN_MULTIGAME.md, phase 5).</summary>
public static class GameTypeLoading
{
    /// <summary>
    /// The game's generated types, RimeLib.Serialization.&lt;<paramref name="p_GameName"/>&gt;. Without a game name, the
    /// engine's own types, until phase 5 removes them.
    /// </summary>
    /// <exception cref="NotSupportedException">The game's types are missing, are for another engine, or the engine has no types of its own.</exception>
    public static IContainerTypeResolver For(EngineType p_Engine, string? p_GameName)
    {
        if (!string.IsNullOrWhiteSpace(p_GameName))
        {
            if (!GameTypes.TryLoad(p_GameName, out var s_Game))
                throw new NotSupportedException($"There are no types for {p_GameName}: {GameTypes.AssemblyName(p_GameName)} is missing. generate_types makes it.");
            if (s_Game.Engine != p_Engine)
                throw new NotSupportedException($"{p_GameName}'s types are for {s_Game.Engine}, not {p_Engine}.");
            return s_Game;
        }

        return EngineInterfaceRegistry.IsSupported<IContainerTypeResolverFactory>(p_Engine)
            ? EngineInterfaceRegistry.Create<IContainerTypeResolverFactory>(p_Engine).Create([])
            : throw new NotSupportedException($"No EBX type lookup is loaded for {p_Engine}; name the game's internal name to read with its types.");
    }
}
