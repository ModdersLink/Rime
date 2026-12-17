using Newtonsoft.Json;
using RimeLib.IO;
using RimeLib.Serialization.Attributes;

namespace RimeLib.Serialization.Types;

// The engine's math structs, which every game lays out alike (PLAN_MULTIGAME.md, phase 5): one class each,
// which every game's fields hold, made with `new`. The generator emits no class or interface of a game's own
// for them, and fails if a game lays one out differently (SharedModel.MathTypes).
//
// The attributes are what both engines' generated classes had. Serialize writes a struct in Frostbite 2.0;
// the 2013.2 writer lays structs out from the partition's type descriptors and never calls it.

[ContainerType(4, 8)]
public class Vec2 : EbxSerializable
{
    [ContainerField(0), LayoutImmutable, Blittable, JsonProperty(Order = 0)]
    public float x { get; set; }

    [ContainerField(4), LayoutImmutable, Blittable, JsonProperty(Order = 4)]
    public float y { get; set; }

    public override void Serialize(RimeWriter p_Writer, IEbxWriter p_EbxWriter)
    {
        base.Serialize(p_Writer, p_EbxWriter);
        p_Writer.Write(x);
        p_Writer.Write(y);
    }
}

[ContainerType(16, 16)]
public class Vec3 : EbxSerializable
{
    [ContainerField(0), LayoutImmutable, Blittable, JsonProperty(Order = 0)]
    public float x { get; set; }

    [ContainerField(4), LayoutImmutable, Blittable, JsonProperty(Order = 4)]
    public float y { get; set; }

    [ContainerField(8), LayoutImmutable, Blittable, JsonProperty(Order = 8)]
    public float z { get; set; }

    public override void Serialize(RimeWriter p_Writer, IEbxWriter p_EbxWriter)
    {
        base.Serialize(p_Writer, p_EbxWriter);
        p_Writer.Write(x);
        p_Writer.Write(y);
        p_Writer.Write(z);
        p_Writer.WriteNullBytes(4);
    }

    public override string ToString() => $"{x} {y} {z}";
}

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

[ContainerType(16, 32)]
public class AxisAlignedBox : EbxSerializable
{
    [ContainerField(0), Homogeneous, LayoutImmutable, Blittable, JsonProperty(Order = 0)]
    public Vec3 min { get; set; } = new();

    [ContainerField(16), Homogeneous, LayoutImmutable, Blittable, JsonProperty(Order = 16)]
    public Vec3 max { get; set; } = new();

    public override void Serialize(RimeWriter p_Writer, IEbxWriter p_EbxWriter)
    {
        base.Serialize(p_Writer, p_EbxWriter);
        min.Serialize(p_Writer, p_EbxWriter);
        max.Serialize(p_Writer, p_EbxWriter);
    }
}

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
