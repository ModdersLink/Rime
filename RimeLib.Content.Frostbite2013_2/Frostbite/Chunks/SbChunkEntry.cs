using RimeLib.Content.Frostbite2_0.Frostbite.Sb;
using RimeLib.Content.Frostbite2_0.Mounting;
using RimeLib.Frostbite.Core;
using RimeLib.IO;

namespace RimeLib.Content.Frostbite2013_2.Frostbite.Chunks;

/// <summary>A chunk of a superbundle, in codec blocks.</summary>
internal class SbChunkEntry(GUID p_Id, long p_Offset, long p_Size, SuperbundleEntry p_ContainedSb, bool p_InPatch)
    : Frostbite2_0.Frostbite.Chunks.SbChunkEntry(p_Id, p_Offset, p_Size, p_ContainedSb, p_InPatch), IPackedOtherwise
{
    protected override RimeReader Unpack(RimeReader p_Stored) => new CodecRimeReader(p_Stored);
}
