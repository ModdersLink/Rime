using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization.Attributes;

namespace RimeLib.Serialization.Frostbite2021_1.Ebx;

/// <summary>
/// Where an array or a boxed value is in an instance: the offset of its field, in the elements of an array also those of the arrays
/// around it.
/// </summary>
/// <param name="Root">The type of the instance.</param>
internal readonly record struct FieldPath(Type Root, ulong Offsets)
{
    private const ulong c_Prime = 0x100000001B3;

    public static FieldPath Of(Type p_Root) => new(p_Root, 0);

    public FieldPath At(int p_Offset) => this with { Offsets = (Offsets + (ulong)p_Offset + 1) * c_Prime };
}

/// <summary>
/// What a game's partitions have that its types don't tell. It is learned from every partition read, as it is the same in all of them.
/// </summary>
internal sealed class GameKnowledge
{
    private static readonly ConcurrentDictionary<Assembly, GameKnowledge> s_Games = new();

    private readonly ConcurrentDictionary<GUID, uint> m_Signatures = new();
    private readonly ConcurrentDictionary<FieldPath, uint> m_PathHashes = new();
    private readonly ConcurrentDictionary<Type, GUID> m_Guids = new();
    private readonly ConcurrentDictionary<GUID, bool> m_ListedTypes = new();
    private readonly ConcurrentDictionary<(GUID Type, uint Signature), bool> m_Versions = new();
    private readonly ConcurrentDictionary<(Type Type, uint Signature), bool> m_ForeignLayouts = new();

    /// <summary>What is known of the game whose types the assembly has.</summary>
    public static GameKnowledge Of(Assembly p_Game) => s_Games.GetOrAdd(p_Game, _ => new GameKnowledge());

    /// <summary>Whether files list some boxed values once more, which the first games of the engine don't.</summary>
    public bool? ListsBoxedValues { get; set; }

    /// <summary>The signature of a type as the game has it, or 0 if the game's type information isn't known to have one.</summary>
    public static uint SignatureInMemory(Type p_Type) => p_Type.GetCustomAttribute<ContainerIdAttribute>(false)?.Signature ?? 0;

    /// <summary>The signature a file has a type with. It changes with the type's layout, so it can be another than the game's.</summary>
    public void AddSignature(GUID p_Type, uint p_Signature)
    {
        m_Signatures.TryAdd(p_Type, p_Signature);
        m_Versions.TryAdd((p_Type, p_Signature), true);
    }

    /// <summary>Whether a partition was read that has a type with a signature.</summary>
    public bool HasVersion(GUID p_Type, uint p_Signature) => m_Versions.ContainsKey((p_Type, p_Signature));

    /// <summary>A signature files have a type with, for those the game's type information has none of.</summary>
    public bool TryGetSignature(GUID p_Type, out uint p_Signature) => m_Signatures.TryGetValue(p_Type, out p_Signature);

    /// <summary>A number per place of an array or boxed value, which changes with the layout of the types around it.</summary>
    public void AddPathHash(FieldPath p_Path, uint p_Hash) => m_PathHashes.TryAdd(p_Path, p_Hash);

    /// <summary>The hash of a place, or 0 if no partition read so far has anything there.</summary>
    public uint GetPathHash(FieldPath p_Path) => m_PathHashes.GetValueOrDefault(p_Path);

    /// <summary>Whether the flags of types say what category they are of, which later games' don't.</summary>
    public bool? HasCategories { get; set; }

    /// <summary>The guid of a type all games share, which it doesn't have itself.</summary>
    public void AddGuid(Type p_Type, GUID p_Guid) => m_Guids.TryAdd(p_Type, p_Guid);

    public bool TryGetGuid(Type p_Type, [NotNullWhen(true)] out GUID? p_Guid) => m_Guids.TryGetValue(p_Type, out p_Guid);

    /// <summary>A version of a type that files have with other fields than the game, which nothing describes.</summary>
    public void AddForeignLayout(Type p_Type, uint p_Signature) => m_ForeignLayouts.TryAdd((p_Type, p_Signature), true);

    public bool HasForeignLayout(Type p_Type, uint p_Signature) => m_ForeignLayouts.ContainsKey((p_Type, p_Signature));

    /// <summary>A type whose boxed values are listed once more.</summary>
    public void AddListedType(GUID p_Type) => m_ListedTypes.TryAdd(p_Type, true);

    public bool IsListedType(GUID p_Type) => m_ListedTypes.ContainsKey(p_Type);
}
