using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Reflection;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Utils;

namespace RimeLib.Serialization;

/// <summary>
/// The generated types of the games. Engine code reads instances through the shared interfaces and creates them here,
/// from the types of the game they are for.
/// </summary>
public static class GameTypes
{
    private static readonly ConcurrentDictionary<Assembly, GeneratedTypeResolver> s_Resolvers = new();
    private static readonly ConcurrentDictionary<EngineType, GeneratedTypeResolver> s_Defaults = new();
    private static readonly ConcurrentDictionary<Type, PropertyInfo[]> s_Filled = new();

    /// <summary>The game whose types are used when nobody says which game of the engine it is, or none.</summary>
    public static string? DefaultGame(EngineType p_Engine) => p_Engine switch
    {
        EngineType.Frostbite2_0 => "Venice",
        EngineType.Frostbite2013_2 => "Warsaw",
        EngineType.Frostbite2014_1 => "DAI",
        EngineType.Frostbite2014_4 => "Tunguska",
        EngineType.Frostbite2015_4 => "Contact",
        EngineType.Frostbite2016_4 => "Walrus",
        EngineType.Frostbite2018_2 => "Casablanca",
        EngineType.Frostbite2021_1 => "Kingston",
        EngineType.Frostbite2024_1 => "Glacier",
        _ => null,
    };

    /// <summary>The types of <see cref="DefaultGame"/>.</summary>
    public static IContainerTypeResolver Default(EngineType p_Engine) => s_Defaults.GetOrAdd(p_Engine, p_E => DefaultGame(p_E) is not { } s_Game
        ? throw new NotSupportedException($"There are no types for a game of {p_E}.")
        : AssemblyUtils.TryLoadBindingAssembly(s_Game, out var s_Assembly) ? In(s_Assembly)
        : throw new NotSupportedException($"RimeLib.Serialization.{s_Game}, the types of {p_E}'s default game, could not be loaded."));

    /// <summary>The types of a mounted game, or of the engine's default game where it is not known.</summary>
    public static IContainerTypeResolver Mounted(IEngineMounter p_Mounter) =>
        p_Mounter.GetGameTypes() is { } s_Game ? In(s_Game) : Default(p_Mounter.GetEngineType());

    /// <summary>The types of the game a generated assembly is for.</summary>
    public static GeneratedTypeResolver In(Assembly p_Game) => s_Resolvers.GetOrAdd(p_Game, p_G => new GeneratedTypeResolver(p_G));

    /// <summary>The types of the game an instance or struct is of.</summary>
    public static GeneratedTypeResolver Of(object p_Instance) => In(p_Instance.GetType().Assembly);

    /// <summary>A new instance or struct of the game's class that <typeparamref name="T"/> is the shared interface of.</summary>
    public static T Create<T>(this IContainerTypeResolver p_Types) where T : class => (T)Activator.CreateInstance(p_Types.GetType(typeof(T).Name[1..]))!;

    /// <summary>A new instance or struct, with the game's values, and its fields set by <paramref name="p_Fill"/>.</summary>
    public static T Create<T>(this IContainerTypeResolver p_Types, Action<T> p_Fill) where T : class
    {
        var s_New = p_Types.Create<T>();
        p_Fill(s_New);
        return s_New;
    }

    /// <summary>
    /// A number of a binary format as the game's own enum. Games of one engine can number an enum differently, and the
    /// engine's enum names only the values they agree on.
    /// </summary>
    public static Enum InGame(this IContainerTypeResolver p_Types, Enum p_Value) =>
        (Enum)Enum.ToObject(p_Types.GetType(p_Value.GetType().Name), Convert.ToInt64(p_Value));

    /// <summary>
    /// A new instance or struct with every number zero and everything else empty, not the values the game gives a new one:
    /// for code that says itself what an object holds.
    /// </summary>
    public static T CreateEmpty<T>(this IContainerTypeResolver p_Types) where T : class => (T)CreateEmpty(p_Types.GetType(typeof(T).Name[1..]));

    /// <summary>An empty instance or struct with its fields set by <paramref name="p_Fill"/>.</summary>
    public static T CreateEmpty<T>(this IContainerTypeResolver p_Types, Action<T> p_Fill) where T : class
    {
        var s_New = p_Types.CreateEmpty<T>();
        p_Fill(s_New);
        return s_New;
    }

    /// <inheritdoc cref="CreateEmpty{T}(IContainerTypeResolver)"/>
    public static object CreateEmpty(Type p_Type)
    {
        var s_New = Activator.CreateInstance(p_Type)!;
        foreach (var s_Field in s_Filled.GetOrAdd(p_Type, FieldsWithDefaults))
            s_Field.SetValue(s_New, Empty(s_Field.PropertyType));

        return s_New;
    }

    private static PropertyInfo[] FieldsWithDefaults(Type p_Type)
    {
        var s_New = Activator.CreateInstance(p_Type)!;
        return ValueCloner.Fields(p_Type).Where(p_F => !ValueCloner.ValueEquals(p_F.GetValue(s_New), Empty(p_F.PropertyType))).ToArray();
    }

    private static object? Empty(Type p_Type) =>
        p_Type == typeof(string) ? "" : p_Type.IsAssignableTo(typeof(EbxSerializable)) ? CreateEmpty(p_Type)
        : p_Type == typeof(GUID) ? GUID.Empty : Activator.CreateInstance(p_Type);
}
