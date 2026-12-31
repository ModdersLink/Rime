using RimeLib.Content.Frostbite2_0.Frostbite.Cas;
using RimeLib.Content.Frostbite2_0.Mounting;
using RimeLib.Content.Frostbite2013_2.Frostbite.Bundles;
using RimeLib.Content.Frostbite2013_2.IO;
using RimeLib.Frostbite.Core;
using RimeLib.IO;

namespace RimeLib.Content.Frostbite2013_2.Mounting;

/// <summary>A payload of a catalog, in codec blocks. The patch can hold only what changed in it.</summary>
internal class CatalogReadable(Catalog p_Catalog, Sha1 p_Hash, bool p_Compressed, IPatchableEntry? p_Entry = null)
    : Frostbite2_0.Mounting.CatalogReadable(p_Catalog, p_Hash, p_Compressed), IPackedOtherwise
{
    /// <summary>The bundle entry this was mounted from, which a cas build copies as a reference.</summary>
    public IPatchableEntry? Entry { get; } = p_Entry;

    protected override RimeReader Unpack(RimeReader p_Stored) => new CodecRimeReader(p_Stored);

    public override RimeReader GetReader()
    {
        switch (Entry?.CasPatchType)
        {
            case null or 1:
                return base.GetReader();

            case 2 when Entry.DeltaHash != null:
                return new RimePatchEntryReader(m_Catalog.ReadEntry(Entry.BaseHash!), m_Catalog.ReadEntry(Entry.DeltaHash));

            case 2 when Entry.DeltaIndex != null:
                throw new NotImplementedException();

            case 2:
                throw new InvalidDataException("A patched entry without what changed in it.");

            default:
                throw new Exception($"Patch type [{Entry.CasPatchType}] not supported");
        }
    }
}
