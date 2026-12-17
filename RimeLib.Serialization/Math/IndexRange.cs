using Newtonsoft.Json;
using RimeLib.IO;
using RimeLib.Serialization.Attributes;

namespace RimeLib.Serialization.Types;

// One of the engine's math structs, which every game lays out alike (PLAN_MULTIGAME.md, phase 5): one class
// every game's fields hold, made with `new`. The generator emits no class or interface of a game's own for it,
// and fails if a game lays it out differently (SharedModel.MathTypes). The attributes are what both engines'
// generated classes had; Serialize writes it in Frostbite 2.0, and the 2013.2 writer lays structs out from the
// partition's type descriptors and never calls it.
[ContainerType(4, 8)]
public class IndexRange : EbxSerializable
{
    [ContainerField(0), LayoutImmutable, Blittable, JsonProperty(Order = 0)]
    public uint First { get; set; }

    [ContainerField(4), LayoutImmutable, Blittable, JsonProperty(Order = 4)]
    public uint Last { get; set; }

    public override void Serialize(RimeWriter p_Writer, IEbxWriter p_EbxWriter)
    {
        base.Serialize(p_Writer, p_EbxWriter);
        p_Writer.Write(First);
        p_Writer.Write(Last);
    }
}
