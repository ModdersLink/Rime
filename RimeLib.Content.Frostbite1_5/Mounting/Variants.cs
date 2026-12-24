using System.Diagnostics.CodeAnalysis;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.IO;

namespace RimeLib.Content.Frostbite1_5.Mounting;

/// <summary>An entry of an archive. Its bytes are read from the archive each time.</summary>
internal class ObjectVariant(Archive p_Archive, ArchiveEntry p_Entry, string p_Superbundle, string p_Bundle) : IObjectVariant
{
    public bool Cas => false;

    public RimeReader GetReader() => new(new MemoryStream(p_Archive.Read(p_Entry), false));
    public long GetSize() => p_Entry.Size;
    public Sha1? GetSha1() => null;
    public string GetContainedSuperbundle() => p_Superbundle;
    public string GetContainedBundle() => p_Bundle;
}

internal sealed class ResourceVariant(Archive p_Archive, ArchiveEntry p_Entry, string p_Superbundle, string p_Bundle)
    : ObjectVariant(p_Archive, p_Entry, p_Superbundle, p_Bundle), IResourceVariant
{
    private readonly ResourceType m_Type = (ResourceType)RimeLib.Frostbite.Utils.HashQuickLowerCase(p_Entry.Type);
    private ResourceRef? m_Id;

    public ResourceType GetResourceType() => m_Type;

    public bool TryGetMeta([NotNullWhen(true)] out byte[]? p_Meta)
    {
        p_Meta = null;
        return false;
    }

    public ResourceRef GetId(string? p_Name = null) => m_Id ??= p_Name != null
        ? new ResourceRef(p_Name, this)
        : throw new InvalidOperationException("Resource has no ID.");
}

/// <summary>The copies of an entry in the mounted archives, in the order they were mounted.</summary>
internal class MountedObject<T>(string p_OriginalName) : IMountedObject<T> where T : IObjectVariant
{
    // Replaced, never changed, as it is read while archives are mounted.
    private T[] m_Variants = [];

    public IEnumerable<T> Variants => m_Variants;
    public T FirstVariant => m_Variants[0];
    public string OriginalName { get; } = p_OriginalName;

    public void Add(T p_Variant) => m_Variants = [.. m_Variants, p_Variant];
}

internal sealed class MountedPartition(string p_OriginalName) : MountedObject<IObjectVariant>(p_OriginalName), IMountedObject;
