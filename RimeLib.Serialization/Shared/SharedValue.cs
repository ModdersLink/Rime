using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace RimeLib.Serialization.Shared;

/// <summary>
/// Converts what is assigned through a shared interface to the game's own types.
/// </summary>
public static class SharedValue
{
    private static readonly ConcurrentDictionary<(Type Shared, Type Game), PropertyInfo[]> s_Copied = new();

    public static TGame ToGame<TGame>(object? p_Value) where TGame : class => p_Value as TGame
        ?? (p_Value is SharedStruct s_Struct ? Copy<TGame>(s_Struct) : null)
        ?? throw new InvalidOperationException($"Expected a {typeof(TGame)}, got {p_Value?.GetType().ToString() ?? "null"}. Values of another game have to be converted first.");

    /// <summary>The struct in the game's type, or null when the two have no shared interface.</summary>
    private static TGame? Copy<TGame>(SharedStruct p_Value) where TGame : class
    {
        var s_Properties = s_Copied.GetOrAdd((p_Value.GetType(), typeof(TGame)), p_Key => p_Key.Shared.GetInterfaces()
            .Where(p_Interface => p_Interface.IsAssignableFrom(p_Key.Game)).SelectMany(p_Interface => p_Interface.GetProperties()).ToArray());

        if (s_Properties.Length == 0)
            return null;

        var s_Copy = Activator.CreateInstance<TGame>();
        foreach (var s_Property in s_Properties)
            s_Property.SetValue(s_Copy, s_Property.GetValue(p_Value));

        return s_Copy;
    }

    public static CtrRef<TGame> ToRef<TGame>(ICtrRef<object> p_Ref) where TGame : DataContainerBase => p_Ref as CtrRef<TGame>
        ?? new CtrRef<TGame>(p_Ref.PartitionGuid, p_Ref.InstanceId);

    /// <summary>
    /// A list as the game's own type of it: a new one, unless it already is that. The list a property had stays as it is,
    /// since a copy of the object can share it.
    /// </summary>
    public static TList ToList<TList, TGame, TShared>(IEnumerable<TShared> p_Values, Func<TShared, TGame> p_ToGame) where TList : class, IList<TGame>, new()
    {
        if (p_Values is TList s_Own)
            return s_Own;

        var s_List = new TList();
        foreach (var s_Value in p_Values)
            s_List.Add(p_ToGame(s_Value));

        return s_List;
    }

    public static Exception WrongType(string p_Property, object? p_Value) =>
        new InvalidOperationException($"{p_Property} cannot hold a {p_Value?.GetType().ToString() ?? "null"} in this game.");
}
