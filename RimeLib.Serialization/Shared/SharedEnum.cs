using System;
using System.Collections.Generic;

namespace RimeLib.Serialization.Shared;

/// <summary>
/// Maps a game's enum to the general one and back by member name, since their values differ.
/// </summary>
public static class SharedEnum<TGame, TShared>
    where TGame : struct, Enum
    where TShared : struct, Enum
{
    private static readonly Dictionary<TGame, TShared> s_ToShared = new();
    private static readonly Dictionary<TShared, TGame> s_ToGame = new();

    static SharedEnum()
    {
        foreach (var s_Name in Enum.GetNames<TGame>())
        {
            if (!Enum.TryParse<TShared>(s_Name, true, out var s_Shared))
                continue;

            var s_Game = Enum.Parse<TGame>(s_Name);
            s_ToShared.TryAdd(s_Game, s_Shared);
            s_ToGame.TryAdd(s_Shared, s_Game);
        }
    }

    public static TShared ToShared(TGame p_Value) => s_ToShared.TryGetValue(p_Value, out var s_Shared)
        ? s_Shared
        : throw new InvalidOperationException($"{typeof(TGame)} value {p_Value} has no member in {typeof(TShared)}.");

    public static TGame ToGame(TShared p_Value) => s_ToGame.TryGetValue(p_Value, out var s_Game)
        ? s_Game
        : throw new InvalidOperationException($"{typeof(TShared)}.{p_Value} does not exist in {typeof(TGame)}.");
}
