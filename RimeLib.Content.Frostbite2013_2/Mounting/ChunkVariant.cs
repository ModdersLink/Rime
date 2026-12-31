using RimeLib.Content.Frostbite2_0.Frostbite.Chunks;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite.Db;

namespace RimeLib.Content.Frostbite2013_2.Mounting;

/// <summary>A chunk that a bundle holds a logical range of, counted in unpacked bytes.</summary>
internal class ChunkVariant : Frostbite2_0.Mounting.ChunkVariant
{
    // Null until asked for when the caller did not know it: working it out means decompressing the whole chunk.
    private uint? m_LogicalSize;

    public ChunkVariant(IReadableObjectWithHash p_Readable, uint p_LogicalOffset, uint? p_LogicalSize, ChunkEntry.ChunkMetaEntry? p_Meta, string p_ContainedSuperbundle, string? p_ContainedBundle)
        : base(p_Readable, 0, null, p_LogicalOffset, p_Meta, p_ContainedSuperbundle, p_ContainedBundle)
    {
        m_LogicalSize = p_LogicalSize;
    }

    public override IChunkVariant WithMeta(DbObject p_Meta) =>
        new ChunkVariant(m_Readable, m_LogicalOffset, m_LogicalSize, DbObjectConverter.FromDbObject<ChunkEntry.ChunkMetaEntry>(p_Meta),
            m_ContainedSuperbundle, m_ContainedBundle);

    public override uint GetRangeStart() => throw new NotImplementedException();

    public override uint GetRangeEnd() => throw new NotImplementedException();

    public override uint GetLogicalSize() => m_LogicalSize ??= (uint)m_Readable.GetSize();
}
