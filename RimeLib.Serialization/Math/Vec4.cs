using Newtonsoft.Json;
using RimeLib.IO;
using RimeLib.Serialization.Attributes;

namespace RimeLib.Serialization.Types;

// One of the engine's math structs, which every game lays out alike (PLAN_MULTIGAME.md, phase 5): one class
// every game's fields hold, made with `new`. The generator emits no class or interface of a game's own for it,
// and fails if a game lays it out differently (SharedModel.MathTypes). The attributes are what both engines'
// generated classes had; Serialize writes it in Frostbite 2.0, and the 2013.2 writer lays structs out from the
// partition's type descriptors and never calls it.
[ContainerType(16, 16)]
public class Vec4 : EbxSerializable
{
    [ContainerField(0), LayoutImmutable, Blittable, JsonProperty(Order = 0)]
    public float x { get; set; }

    [ContainerField(4), LayoutImmutable, Blittable, JsonProperty(Order = 4)]
    public float y { get; set; }

    [ContainerField(8), LayoutImmutable, Blittable, JsonProperty(Order = 8)]
    public float z { get; set; }

    [ContainerField(12), LayoutImmutable, Blittable, JsonProperty(Order = 12)]
    public float w { get; set; }

    public override void Serialize(RimeWriter p_Writer, IEbxWriter p_EbxWriter)
    {
        base.Serialize(p_Writer, p_EbxWriter);
        p_Writer.Write(x);
        p_Writer.Write(y);
        p_Writer.Write(z);
        p_Writer.Write(w);
    }
}
