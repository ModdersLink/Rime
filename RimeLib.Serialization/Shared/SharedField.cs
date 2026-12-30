using System;
using System.Collections.Concurrent;

namespace RimeLib.Serialization.Shared;

/// <summary>
/// Tells whether an object's game has a property of a shared interface; reading one it lacks throws.
/// </summary>
public static class SharedField
{
    private static readonly ConcurrentDictionary<(Type Game, Type Shared, string Property), bool> s_Exists = new();

    /// <param name="p_Property">The property, declared by <typeparamref name="TShared"/> itself rather than an interface it inherits</param>
    public static bool Exists<TShared>(TShared p_Object, string p_Property) where TShared : class =>
        s_Exists.GetOrAdd((p_Object.GetType(), typeof(TShared), p_Property), p_Key =>
        {
            var s_Getter = p_Key.Shared.GetProperty(p_Key.Property)?.GetMethod
                ?? throw new ArgumentException($"{p_Key.Shared} doesn't declare {p_Key.Property}.", nameof(p_Property));

            var s_Map = p_Key.Game.GetInterfaceMap(p_Key.Shared);
            var s_Target = s_Map.TargetMethods[Array.IndexOf(s_Map.InterfaceMethods, s_Getter)];

            // The interface's own implementation is the one that throws
            return s_Target.DeclaringType is { IsInterface: false };
        });
}
