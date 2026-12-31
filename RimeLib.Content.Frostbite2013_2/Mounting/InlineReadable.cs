using RimeLib.Content.Frostbite2_0.Mounting;
using RimeLib.Content.Frostbite2013_2.Frostbite.Bundles;
using RimeLib.Frostbite.Core;
using RimeLib.IO;

namespace RimeLib.Content.Frostbite2013_2.Mounting;

/// <summary>A payload a bundle holds itself, in codec blocks.</summary>
internal class InlineReadable(byte[] p_Data, Sha1 p_Hash, bool p_Compressed, IPatchableEntry? p_Entry = null)
    : Frostbite2_0.Mounting.InlineReadable(p_Data, p_Hash, p_Compressed), IPackedOtherwise
{
    /// <summary>The bundle entry this was mounted from, which a cas build copies.</summary>
    public IPatchableEntry? Entry { get; } = p_Entry;

    protected override RimeReader Unpack(RimeReader p_Stored) => new CodecRimeReader(p_Stored);
}
