using System;
using System.Collections.Concurrent;
using System.Reflection;
using RimeLib.Frostbite;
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

    /// <summary>The game whose types are used when nobody says which game of the engine it is, or none.</summary>
    public static string? DefaultGame(EngineType p_Engine) => p_Engine switch
    {
        EngineType.Frostbite2_0 => "Venice",
        EngineType.Frostbite2013_2 => "Warsaw",
        _ => null,
    };

    /// <summary>The types of <see cref="DefaultGame"/>.</summary>
    public static IContainerTypeResolver Default(EngineType p_Engine) => s_Defaults.GetOrAdd(p_Engine, p_E => DefaultGame(p_E) is not { } s_Game
        ? throw new NotSupportedException($"There are no types for a game of {p_E}.")
        : AssemblyUtils.TryLoadBindingAssembly(s_Game, out var s_Assembly) ? In(s_Assembly)
        : throw new NotSupportedException($"RimeLib.Serialization.{s_Game}, the types of {p_E}'s default game, could not be loaded."));

    /// <summary>The types of the game a generated assembly is for.</summary>
    public static GeneratedTypeResolver In(Assembly p_Game) => s_Resolvers.GetOrAdd(p_Game, p_G => new GeneratedTypeResolver(p_G));

    /// <summary>The types of the game an instance or struct is of.</summary>
    public static GeneratedTypeResolver Of(object p_Instance) => In(p_Instance.GetType().Assembly);

    /// <summary>A new instance or struct of the game's class that <typeparamref name="T"/> is the shared interface of.</summary>
    public static T Create<T>(this IContainerTypeResolver p_Types) where T : class => (T)Activator.CreateInstance(p_Types.GetType(typeof(T).Name[1..]))!;
}
