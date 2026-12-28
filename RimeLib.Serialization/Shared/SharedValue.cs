using System;
using System.Collections.Generic;
using System.Linq;

namespace RimeLib.Serialization.Shared;

/// <summary>
/// Converts what is assigned through a shared interface to the game's own types.
/// </summary>
public static class SharedValue
{
    public static TGame ToGame<TGame>(object? p_Value) where TGame : class => p_Value as TGame
        ?? throw new InvalidOperationException($"Expected a {typeof(TGame)}, got {p_Value?.GetType().ToString() ?? "null"}. Values of another game have to be converted first.");

    public static CtrRef<TGame> ToRef<TGame>(ICtrRef<object> p_Ref) where TGame : DataContainerBase => p_Ref as CtrRef<TGame>
        ?? new CtrRef<TGame>(p_Ref.PartitionGuid, p_Ref.InstanceId);

    /// <summary>Replaces the contents of a game's list.</summary>
    public static void Assign<TGame, TShared>(IList<TGame> p_List, IEnumerable<TShared> p_Values, Func<TShared, TGame> p_ToGame)
    {
        var s_Values = p_Values.Select(p_ToGame).ToList();
        p_List.Clear();

        foreach (var s_Value in s_Values)
            p_List.Add(s_Value);
    }

    public static Exception WrongType(string p_Property, object? p_Value) =>
        new InvalidOperationException($"{p_Property} cannot hold a {p_Value?.GetType().ToString() ?? "null"} in this game.");
}
