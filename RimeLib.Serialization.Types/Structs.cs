using RimeLib.Serialization.Attributes;
using RimeLib.Serialization.Shared;

namespace Rime.Serialization.Types;

[ContainerType(4, 8)]
public class Vec2 : SharedStruct, IVec2
{
    [ContainerField(0, "x")]
    public float x { get; set; }

    [ContainerField(4, "y")]
    public float y { get; set; }
}

[ContainerType(16, 16)]
public class Vec3 : SharedStruct, IVec3
{
    [ContainerField(0, "x")]
    public float x { get; set; }

    [ContainerField(4, "y")]
    public float y { get; set; }

    [ContainerField(8, "z")]
    public float z { get; set; }
}

[ContainerType(16, 16)]
public class Vec4 : SharedStruct, IVec4
{
    [ContainerField(0, "x")]
    public float x { get; set; }

    [ContainerField(4, "y")]
    public float y { get; set; }

    [ContainerField(8, "z")]
    public float z { get; set; }

    [ContainerField(12, "w")]
    public float w { get; set; }
}

[ContainerType(16, 64)]
public class LinearTransform : SharedStruct, ILinearTransform
{
    [ContainerField(0, "right")]
    public IVec3 right { get; set; } = new Vec3();

    [ContainerField(16, "up")]
    public IVec3 up { get; set; } = new Vec3();

    [ContainerField(32, "forward")]
    public IVec3 forward { get; set; } = new Vec3();

    [ContainerField(48, "trans")]
    public IVec3 trans { get; set; } = new Vec3();
}

[ContainerType(16, 32)]
public class AxisAlignedBox : SharedStruct, IAxisAlignedBox
{
    [ContainerField(0, "min")]
    public IVec3 min { get; set; } = new Vec3();

    [ContainerField(16, "max")]
    public IVec3 max { get; set; } = new Vec3();
}

[ContainerType(16, 64)]
public class Mat4 : SharedStruct, IMat4
{
    [ContainerField(0, "m11")]
    public float m11 { get; set; }

    [ContainerField(4, "m12")]
    public float m12 { get; set; }

    [ContainerField(8, "m13")]
    public float m13 { get; set; }

    [ContainerField(12, "m14")]
    public float m14 { get; set; }

    [ContainerField(16, "m21")]
    public float m21 { get; set; }

    [ContainerField(20, "m22")]
    public float m22 { get; set; }

    [ContainerField(24, "m23")]
    public float m23 { get; set; }

    [ContainerField(28, "m24")]
    public float m24 { get; set; }

    [ContainerField(32, "m31")]
    public float m31 { get; set; }

    [ContainerField(36, "m32")]
    public float m32 { get; set; }

    [ContainerField(40, "m33")]
    public float m33 { get; set; }

    [ContainerField(44, "m34")]
    public float m34 { get; set; }

    [ContainerField(48, "m41")]
    public float m41 { get; set; }

    [ContainerField(52, "m42")]
    public float m42 { get; set; }

    [ContainerField(56, "m43")]
    public float m43 { get; set; }

    [ContainerField(60, "m44")]
    public float m44 { get; set; }
}
