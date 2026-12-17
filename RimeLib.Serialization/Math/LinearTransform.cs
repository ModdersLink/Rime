using Newtonsoft.Json;
using RimeLib.IO;
using RimeLib.Serialization.Attributes;

namespace RimeLib.Serialization.Types;

// One of the engine's math structs, which every game lays out alike (PLAN_MULTIGAME.md, phase 5): one class
// every game's fields hold, made with `new`. The generator emits no class or interface of a game's own for it,
// and fails if a game lays it out differently (SharedModel.MathTypes). The attributes are what both engines'
// generated classes had; Serialize writes it in Frostbite 2.0, and the 2013.2 writer lays structs out from the
// partition's type descriptors and never calls it.
[ContainerType(16, 64)]
public class LinearTransform : EbxSerializable
{
    [ContainerField(0), Homogeneous, LayoutImmutable, Blittable, JsonProperty(Order = 0)]
    public Vec3 right { get; set; } = new();

    [ContainerField(16), Homogeneous, LayoutImmutable, Blittable, JsonProperty(Order = 16)]
    public Vec3 up { get; set; } = new();

    [ContainerField(32), Homogeneous, LayoutImmutable, Blittable, JsonProperty(Order = 32)]
    public Vec3 forward { get; set; } = new();

    [ContainerField(48), Homogeneous, LayoutImmutable, Blittable, JsonProperty(Order = 48)]
    public Vec3 trans { get; set; } = new();

    public override void Serialize(RimeWriter p_Writer, IEbxWriter p_EbxWriter)
    {
        base.Serialize(p_Writer, p_EbxWriter);
        right.Serialize(p_Writer, p_EbxWriter);
        up.Serialize(p_Writer, p_EbxWriter);
        forward.Serialize(p_Writer, p_EbxWriter);
        trans.Serialize(p_Writer, p_EbxWriter);
    }
}
