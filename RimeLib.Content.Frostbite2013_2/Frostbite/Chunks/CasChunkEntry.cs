using RimeLib.Content.Frostbite2_0.Frostbite.Cas;
using RimeLib.Content.Frostbite2_0.Mounting;
using RimeLib.Frostbite.Core;
using RimeLib.IO;

namespace RimeLib.Content.Frostbite2013_2.Frostbite.Chunks;

/// <summary>A chunk of a catalog, in codec blocks.</summary>
internal class CasChunkEntry(GUID p_Id, Sha1 p_Hash, Catalog p_Catalog) : Frostbite2_0.Frostbite.Chunks.CasChunkEntry(p_Id, p_Hash, p_Catalog), IPackedOtherwise
{
    protected override RimeReader Unpack(RimeReader p_Stored) => new CodecRimeReader(p_Stored);
}
