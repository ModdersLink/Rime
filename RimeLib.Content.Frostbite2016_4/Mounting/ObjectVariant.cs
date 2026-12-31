using System.Diagnostics.CodeAnalysis;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Frostbite2016_4.Frostbite.Bundles;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite.Core;
using RimeLib.Frostbite.Db;
using RimeLib.IO;

namespace RimeLib.Content.Frostbite2016_4.Mounting;

internal class ObjectVariant(CasReadable p_Readable, string p_Superbundle, string? p_Bundle) : IObjectVariant
{
    public bool Cas => true;

    public RimeReader GetReader() => p_Readable.GetReader();
    public long GetSize() => p_Readable.GetSize();
    public Sha1? GetSha1() => p_Readable.GetSha1();
    public string GetContainedSuperbundle() => p_Superbundle;
    public string? GetContainedBundle() => p_Bundle;
}

internal sealed class ResourceVariant(CasReadable p_Readable, ResourceEntry p_Entry, string p_Superbundle, string p_Bundle)
    : ObjectVariant(p_Readable, p_Superbundle, p_Bundle), IResourceVariant
{
    public ResourceType GetResourceType() => p_Entry.Type;
    public ResourceRef GetId(string? p_Name = null) => p_Entry.Id;

    public bool TryGetMeta([NotNullWhen(true)] out byte[]? p_Meta)
    {
        p_Meta = p_Entry.Meta;
        return true;
    }
}

/// <summary>A chunk of a bundle, or, without an entry, one a superbundle lists itself.</summary>
internal sealed class ChunkVariant(CasReadable p_Readable, ChunkEntry? p_Entry, string p_Superbundle, string? p_Bundle)
    : ObjectVariant(p_Readable, p_Superbundle, p_Bundle), IChunkVariant
{
    public bool TryGetMeta([NotNullWhen(true)] out DbObject? p_Meta)
    {
        p_Meta = p_Entry?.Meta.ToDbObject();
        return p_Meta != null;
    }

    // A bundle's entry holds just the part it needs, so there is no range to take out of it
    public uint GetRangeStart() => 0;
    public uint GetRangeEnd() => 0;
    public uint GetLogicalOffset() => p_Entry?.LogicalOffset ?? 0;
    public uint GetLogicalSize() => p_Entry?.LogicalSize ?? (uint)GetSize();
    public int? GetAssetNameHash() => p_Entry?.Meta.AssetNameHash;
}
