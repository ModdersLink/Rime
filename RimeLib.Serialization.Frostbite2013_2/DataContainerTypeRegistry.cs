using System.Collections.Frozen;
using System.Reflection;
using RimeLib.Frostbite;
using RimeLib.Serialization.Attributes;

namespace RimeLib.Serialization.Frostbite2013_2;

/// <summary>
/// The Frostbite 2013.2 EBX types of one game: this assembly's own types, then those its binding
/// assemblies add. This assembly's types win where a name appears in both.
/// </summary>
public sealed class DataContainerTypeRegistry : IContainerTypeResolver
{
    /// <summary>
    /// The registry the parameterless readers use: this assembly's types plus those of every assembly
    /// loaded when it is first used, as before per-game registries. Prefer a per-game registry
    /// (<see cref="ContainerTypeResolverFactory"/>): this one mixes in every loaded game's bindings
    /// and other engines' types.
    /// </summary>
    public static DataContainerTypeRegistry Default => s_Default.Value;

    // Never a game types assembly (PLAN_MULTIGAME.md): its types are one game's and implement the shared
    // interfaces, so mixed with these they'd make partitions no writer accepts. A game reads with its GameTypes.
    private static readonly Lazy<DataContainerTypeRegistry> s_Default = new(() =>
        new DataContainerTypeRegistry(AppDomain.CurrentDomain.GetAssemblies()
            .Where(p_A => p_A != OwnAssembly && p_A.GetCustomAttribute<RimeLib.Serialization.Types.GameTypesAttribute>() == null).ToArray()));

    // This assembly's types are the same for every registry; scan them once.
    private static readonly Lazy<Type[]> s_OwnTypes = new(() => ContainerTypes(OwnAssembly).ToArray());

    private static Assembly OwnAssembly => typeof(DataContainerTypeRegistry).Assembly;

    // Built in full on first use; parsers on other threads wait for it.
    private readonly Lazy<FrozenDictionary<string, Type>> m_Types;

    public DataContainerTypeRegistry(IReadOnlyList<Assembly> p_Bindings)
    {
        m_Types = new Lazy<FrozenDictionary<string, Type>>(() => Build(p_Bindings));
    }

    public Type? FindType(string p_Name) => m_Types.Value.GetValueOrDefault(p_Name);

    /// <summary>The type of this name; throws if there is none.</summary>
    public Type FindByName(string p_Name) => ((IContainerTypeResolver)this).GetType(p_Name);

    private static FrozenDictionary<string, Type> Build(IReadOnlyList<Assembly> p_Bindings)
    {
        var s_Types = new Dictionary<string, Type>(StringComparer.Ordinal);

        foreach (var s_Type in s_OwnTypes.Value)
            s_Types.TryAdd(s_Type.Name, s_Type);

        foreach (var s_Assembly in p_Bindings)
        foreach (var s_Type in ContainerTypes(s_Assembly))
            s_Types.TryAdd(s_Type.Name, s_Type);

        return s_Types.ToFrozenDictionary(StringComparer.Ordinal);
    }

    private static IEnumerable<Type> ContainerTypes(Assembly p_Assembly)
    {
        Type[] s_Types;
        try
        {
            s_Types = p_Assembly.GetTypes();
        }
        catch (ReflectionTypeLoadException s_Ex)
        {
            s_Types = s_Ex.Types.Where(p_T => p_T != null).ToArray()!;
        }

        return s_Types.Where(p_T => p_T.GetCustomAttribute<ContainerTypeAttribute>() != null);
    }
}

public sealed class ContainerTypeResolverFactory : IContainerTypeResolverFactory
{
    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite2013_2];

    public IContainerTypeResolver Create(IReadOnlyList<Assembly> p_Bindings) => new DataContainerTypeRegistry(p_Bindings);
}
