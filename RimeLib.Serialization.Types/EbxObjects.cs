using System.Collections;
using System.Collections.Concurrent;
using System.Reflection;
using RimeLib.Serialization.Attributes;

namespace RimeLib.Serialization.Types;

/// <summary>Checks over game objects seen through their interfaces.</summary>
public static class EbxObjects
{
    private static readonly ConcurrentDictionary<Type, HashSet<string>> s_FieldNames = new();

    /// <summary>
    /// Whether the game behind the object has the field (its EBX name). An interface has every game's
    /// fields; a field the object's game doesn't have reads as its default and throws when set.
    /// </summary>
    public static bool HasField(this IEbxSerializable p_Object, string p_Field) =>
        s_FieldNames.GetOrAdd(p_Object.GetType(), p_Type => ContainerFields.Of(p_Type)
                .Select(p_P => p_P.GetCustomAttribute<ContainerFieldAttribute>()!.Name)
                .ToHashSet(StringComparer.Ordinal))
            .Contains(p_Field);

    /// <summary>
    /// The factory of the game an object comes from, to make more objects of that game
    /// (<c>p_Mesh.Factory().Create&lt;IMeshLodGroup&gt;()</c>).
    /// </summary>
    /// <exception cref="ArgumentException">The object isn't one of a game's types.</exception>
    public static ITypeFactory Factory(this IEbxSerializable p_Object) => FactoryOf(p_Object);

    /// <inheritdoc cref="Factory(IEbxSerializable)"/>
    public static ITypeFactory Factory(this EbxSerializable p_Object) => FactoryOf(p_Object);

    private static ITypeFactory FactoryOf(object p_Object) =>
        GameTypes.Of(p_Object.GetType())?.Factory
        ?? throw new ArgumentException($"{p_Object.GetType().FullName} is none of a game's types: there's no game to make objects of.", nameof(p_Object));

    /// <summary>A new object of the game, set up by <paramref name="p_Init"/>: <c>p_Types.Create&lt;ILinkConnection&gt;(p_O =&gt; p_O.SourceFieldId = 1)</c>.</summary>
    /// <exception cref="TypeNotInGameException">The game has no class for <typeparamref name="T"/>.</exception>
    public static T Create<T>(this ITypeFactory p_Types, Action<T> p_Init) where T : class
    {
        var s_Object = p_Types.Create<T>();
        p_Init(s_Object);
        return s_Object;
    }

    /// <summary>The factory of the game a partition's instances come from.</summary>
    /// <exception cref="ArgumentException">The partition is empty, or its instances aren't a game's types.</exception>
    public static ITypeFactory Factory(this DatabasePartitionBase p_Partition) => p_Partition.Game().Factory;

    /// <summary>The game a partition's instances come from, to read more of its partitions or make its objects.</summary>
    /// <exception cref="ArgumentException">The partition is empty, or its instances aren't a game's types.</exception>
    public static GameTypes Game(this DatabasePartitionBase p_Partition) =>
        p_Partition.Instances.FirstOrDefault() is { } s_First
            ? GameTypes.Of(s_First.GetType())
              ?? throw new ArgumentException($"Partition {p_Partition.Name} holds {s_First.GetType().FullName}, none of a game's types.", nameof(p_Partition))
            : throw new ArgumentException($"Partition {p_Partition.Name} has no instances: there's no game to make objects of.", nameof(p_Partition));

    /// <summary>
    /// Fails when the objects, or the structs they hold, don't all come from one game's types assembly.
    /// Interface-typed fields let one game's struct be put into another game's object; the writers refuse
    /// to write that.
    /// </summary>
    /// <param name="p_Objects">The instances being written, in order; the first one's assembly is the game's.</param>
    /// <exception cref="InvalidOperationException">An object from another assembly, naming where it is.</exception>
    public static void CheckSameGame(IEnumerable<object> p_Objects)
    {
        Assembly? s_Expected = null;

        foreach (var s_Object in p_Objects)
        {
            s_Expected ??= s_Object.GetType().Assembly;
            Check(s_Object, s_Object.GetType().Name, s_Expected);
        }
    }

    private static void Check(object p_Object, string p_Path, Assembly p_Expected)
    {
        var s_Type = p_Object.GetType();
        // The shared math classes (RimeLib.Serialization/Math) belong to every game.
        if (s_Type.Assembly == typeof(Vec3).Assembly)
            return;
        if (s_Type.Assembly != p_Expected)
            throw new InvalidOperationException(
                $"{p_Path} holds {s_Type.FullName} from {s_Type.Assembly.GetName().Name}, expected {p_Expected.GetName().Name}.");

        foreach (var s_Property in ContainerFields.Of(s_Type))
        {
            switch (s_Property.GetValue(p_Object))
            {
                case EbxSerializable and not DataContainerBase and var s_Struct:
                    Check(s_Struct, $"{p_Path}.{s_Property.Name}", p_Expected);
                    break;
                case IList s_List when s_List is not CtrRefBase:
                    for (var i = 0; i < s_List.Count; ++i)
                        if (s_List[i] is EbxSerializable and not DataContainerBase and var s_Element)
                            Check(s_Element, $"{p_Path}.{s_Property.Name}[{i}]", p_Expected);
                    break;
            }
        }
    }
}
