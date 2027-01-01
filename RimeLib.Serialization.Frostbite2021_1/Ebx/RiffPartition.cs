using System.ComponentModel;
using Newtonsoft.Json;
using RimeLib.Frostbite.Core;

namespace RimeLib.Serialization.Frostbite2021_1.Ebx;

public class RiffPartition : Frostbite2_0.Ebx.DatabasePartition
{
    /// <summary>The type the file says it is of. Most are EBX, a few EBXS.</summary>
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore), DefaultValue(c_FileType)]
    public string FileType { get; internal set; } = c_FileType;

    /// <summary>Whether the file has room to list boxed values once more.</summary>
    internal bool ListsBoxedValues { get; set; }

    internal const string c_FileType = "EBX\0";

    /// <summary>
    /// Pointers in the file that no field of the types accounts for. Any mean that the types differ from the ones the file was made
    /// with, so values can be missing.
    /// </summary>
    [JsonIgnore]
    public int UnreadPointers { get; internal set; }

    /// <summary>Fields that point somewhere where the file has no pointer; they keep their default.</summary>
    [JsonIgnore]
    public int UnlistedPointers { get; internal set; }

    /// <summary>
    /// Instances of types the game doesn't have, which aren't among the others: files don't describe their types. By the type's guid.
    /// </summary>
    [JsonIgnore]
    public IReadOnlyList<(DataContainerId Instance, GUID Type)> SkippedInstances => m_Skipped;

    /// <summary>
    /// Whether the file has something the partition doesn't, or a type with other fields than the game, so that some values can be
    /// missing or wrong. Values the game does without don't count; those are in <see cref="LeftOut"/>.
    /// </summary>
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
    public bool IsIncomplete { get; internal set; }

    /// <summary>The classes with a value in the file that the game has no field for, and does without.</summary>
    public SortedSet<string> LeftOut { get; } = new(StringComparer.Ordinal);

    public bool ShouldSerializeLeftOut() => LeftOut.Count > 0;

    /// <summary>
    /// The signatures of types, by name, whose layout in this file the game's types alone don't tell: it has another version than the
    /// game, or the game keeps something of its own in it. With one, a type is written as the file has it.
    /// </summary>
    public SortedDictionary<string, uint> TypeVersions { get; } = new(StringComparer.Ordinal);

    public bool ShouldSerializeTypeVersions() => TypeVersions.Count > 0;

    private readonly List<(DataContainerId Instance, GUID Type)> m_Skipped = [];

    internal void Skip(DataContainerId p_Instance, GUID p_Type) => m_Skipped.Add((p_Instance, p_Type));
}
