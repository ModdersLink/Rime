using System.Collections.Concurrent;
using System.Collections.Frozen;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using RimeLib.Frostbite;
using RimeLib.Serialization.Attributes;
using RimeLib.Utils;

namespace RimeLib.Serialization.Types;

/// <summary>
/// One game's types (PLAN_MULTIGAME.md, phase 4): its generated assembly, <c>RimeLib.Serialization.{Game}</c>,
/// with its factory, and the EBX type lookup the engine readers use. Only that assembly's types: no engine
/// types and nothing else loaded in the process, so two games on one engine never see each other's.
/// </summary>
/// <remarks>
/// There is one instance per game in a process (<see cref="TryLoad"/>, <see cref="FromAssembly"/>), so an
/// engine can keep per-game state, such as the layouts read so far, keyed by it.
/// </remarks>
public sealed class GameTypes : IGameTypes
{
    private static readonly ConcurrentDictionary<Assembly, GameTypes> s_ByAssembly = new();

    private readonly Lazy<FrozenDictionary<string, Type>> m_Types;

    private GameTypes(Assembly p_Assembly, GameTypesAttribute p_Attribute)
    {
        Assembly = p_Assembly;
        Game = p_Attribute.Game;
        Engine = p_Attribute.Engine;
        Factory = (ITypeFactory)Activator.CreateInstance(p_Attribute.Factory)!;
        m_Types = new Lazy<FrozenDictionary<string, Type>>(() => ContainerTypes(p_Assembly));
    }

    /// <summary>The game's internal name (<c>Warsaw</c>).</summary>
    public string Game { get; }

    /// <summary>The engine whose readers and writers the types are laid out for.</summary>
    public EngineType Engine { get; }

    public Assembly Assembly { get; }

    public ITypeFactory Factory { get; }

    /// <summary>The name of a game's types assembly.</summary>
    public static string AssemblyName(string p_Game) => $"RimeLib.Serialization.{p_Game}";

    /// <summary>
    /// Loads a game's types by its internal name. False when the assembly is missing (it's made by
    /// <c>generate_types</c>) or isn't a game types assembly.
    /// </summary>
    public static bool TryLoad(string p_Game, [NotNullWhen(true)] out GameTypes? p_Types)
    {
        p_Types = null;

        // An internal name is a bare identifier; anything else would name some other assembly.
        if (p_Game.Length == 0 || !p_Game.All(char.IsAsciiLetterOrDigit))
            return false;

        if (!AssemblyUtils.TryLoadGameTypes(p_Game, out var s_Assembly) || s_Assembly.GetCustomAttribute<GameTypesAttribute>() == null)
            return false;

        p_Types = FromAssembly(s_Assembly);
        return p_Types.Game == p_Game;
    }

    /// <exception cref="ArgumentException">The assembly isn't a game types assembly.</exception>
    public static GameTypes FromAssembly(Assembly p_Assembly) =>
        s_ByAssembly.GetOrAdd(p_Assembly, p_A => new GameTypes(p_A,
            p_A.GetCustomAttribute<GameTypesAttribute>() ?? throw new ArgumentException($"{p_A.GetName().Name} is not a game types assembly: it has no GameTypes attribute.", nameof(p_Assembly))));

    /// <summary>The game types an object's class comes from, or null for a class of no game assembly (an engine's own).</summary>
    public static GameTypes? Of(Type p_Class) =>
        p_Class.Assembly.GetCustomAttribute<GameTypesAttribute>() != null ? FromAssembly(p_Class.Assembly) : null;

    public Type? FindType(string p_Name) => m_Types.Value.GetValueOrDefault(p_Name);

    public override string ToString() => $"{Game} ({Engine})";

    private static FrozenDictionary<string, Type> ContainerTypes(Assembly p_Assembly)
    {
        // The shared math classes (RimeLib.Serialization/Math) are every game's.
        var s_Types = new Dictionary<string, Type>(StringComparer.Ordinal)
        {
            [nameof(Vec2)] = typeof(Vec2), [nameof(Vec3)] = typeof(Vec3), [nameof(Vec4)] = typeof(Vec4),
            [nameof(LinearTransform)] = typeof(LinearTransform), [nameof(AxisAlignedBox)] = typeof(AxisAlignedBox),
            [nameof(IndexRange)] = typeof(IndexRange),
        };
        foreach (var s_Type in p_Assembly.GetTypes())
        {
            if (s_Type.GetCustomAttribute<ContainerTypeAttribute>() == null)
                continue;

            if (!s_Types.TryAdd(s_Type.Name, s_Type))
                throw new InvalidDataException($"{p_Assembly.GetName().Name} has two types named {s_Type.Name}: {s_Types[s_Type.Name].FullName} and {s_Type.FullName}.");
        }

        return s_Types.ToFrozenDictionary(StringComparer.Ordinal);
    }
}
