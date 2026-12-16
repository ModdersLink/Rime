using System;
using System.Collections.Generic;
using System.IO;
using System.Numerics;

namespace RimeLib.Havok.Frostbite2_0.Packfile;

public sealed class HkpPhysicsData : HkObject
{
    public override string ClassName => "hkpPhysicsData";
    public List<HkpPhysicsSystem> Systems { get; set; } = [];

    protected internal override void Write(HkWriter p_Writer)
    {
        base.Write(p_Writer);
        p_Writer.WritePointerSlot();
        p_Writer.WriteObjects(Systems);
    }

    protected internal override void Read(HkReader p_Reader)
    {
        base.Read(p_Reader);
        p_Reader.SkipPointerSlot();
        Systems = p_Reader.ReadObjects<HkpPhysicsSystem>();
    }
}

public sealed class HkpPhysicsSystem : HkObject
{
    public override string ClassName => "hkpPhysicsSystem";
    public List<HkpRigidBody> Bodies { get; set; } = [];
    public List<HkpConstraintInstance> Constraints { get; set; } = [];
    public string? Name { get; set; } = "Default Physics System";
    public bool Active { get; set; } = true;

    protected internal override void Write(HkWriter p_Writer)
    {
        base.Write(p_Writer);
        p_Writer.WriteObjects(Bodies);
        p_Writer.WriteObjects(Constraints);
        p_Writer.WriteObjects<HkObject>([]);
        p_Writer.WriteObjects<HkObject>([]);
        p_Writer.WriteString(Name);
        p_Writer.WriteUlong(0);
        p_Writer.Write(Active);
    }

    protected internal override void Read(HkReader p_Reader)
    {
        base.Read(p_Reader);
        Bodies = p_Reader.ReadObjects<HkpRigidBody>();
        Constraints = p_Reader.ReadObjects<HkpConstraintInstance>();
        if (p_Reader.ReadObjects<HkObject>().Count != 0 || p_Reader.ReadObjects<HkObject>().Count != 0)
            throw new NotSupportedException("Ragdoll actions and phantoms are unsupported.");
        Name = p_Reader.ReadString();
        p_Reader.ReadUlong();
        Active = p_Reader.ReadBool();
    }
}

public sealed class HkpConstraintInstance : HkObject
{
    public override string ClassName => "hkpConstraintInstance";
    public HkpJointData? Data { get; set; }
    public HkpRigidBody? Child { get; set; }
    public HkpRigidBody? Parent { get; set; }
    public string? Name { get; set; }

    protected internal override void Write(HkWriter p_Writer)
    {
        var s_Start = p_Writer.Position;
        base.Write(p_Writer);
        p_Writer.WritePointerSlot();
        p_Writer.WriteObject(Data);
        p_Writer.WritePointerSlot();
        p_Writer.WriteObject(Child);
        p_Writer.WriteObject(Parent);
        p_Writer.Write((byte)1);
        p_Writer.Write(true);
        p_Writer.Write((byte)0);
        HkSmallArray.Write(p_Writer, 0);
        p_Writer.WriteString(Name);
        var s_Size = p_Writer.PointerSize == 4 ? 64 : 112;
        while (p_Writer.Position < s_Start + s_Size)
            p_Writer.Write((byte)0);
    }

    protected internal override void Read(HkReader p_Reader)
    {
        base.Read(p_Reader);
        p_Reader.SkipPointerSlot();
        Data = p_Reader.ReadObject<HkpJointData>();
        p_Reader.SkipPointerSlot();
        Child = p_Reader.ReadObject<HkpRigidBody>();
        Parent = p_Reader.ReadObject<HkpRigidBody>();
        p_Reader.ReadByte();
        p_Reader.ReadBool();
        p_Reader.ReadByte();
        HkSmallArray.Read(p_Reader);
        Name = p_Reader.ReadString();
    }
}

// Passive joints have no motor fixups. These offsets are those of Havok 2010's packed atom arrays.
public sealed class HkpJointData(bool p_Hinge) : HkObject
{
    public override string ClassName => p_Hinge ? "hkpLimitedHingeConstraintData" : "hkpRagdollConstraintData";
    public Matrix4x4 ChildFrame { get; set; } = Matrix4x4.Identity;
    public Matrix4x4 ParentFrame { get; set; } = Matrix4x4.Identity;
    public Vector2 Twist { get; set; }
    public Vector2 Plane { get; set; }
    public float Cone { get; set; }

    protected internal override void Write(HkWriter p_Writer)
    {
        var s_Start = p_Writer.Position;
        var s_Wide = p_Writer.PointerSize == 8;

        void At(int p_Offset)
        {
            if (p_Writer.Position > s_Start + p_Offset)
                throw new InvalidDataException("Overlapping Havok constraint atoms.");
            while (p_Writer.Position < s_Start + p_Offset)
                p_Writer.Write((byte)0);
        }

        void Rotation(Matrix4x4 p_Frame)
        {
            p_Writer.Write(new Vector4(p_Frame.M11, p_Frame.M12, p_Frame.M13, 0));
            p_Writer.Write(new Vector4(p_Frame.M21, p_Frame.M22, p_Frame.M23, 0));
            p_Writer.Write(new Vector4(p_Frame.M31, p_Frame.M32, p_Frame.M33, 0));
        }

        At(s_Wide ? 32 : 16);
        p_Writer.Write(2);
        Rotation(ChildFrame);
        p_Writer.Write(new Vector4(ChildFrame.Translation, 0));
        Rotation(ParentFrame);
        p_Writer.Write(new Vector4(ParentFrame.Translation, 0));
        p_Writer.Write(0x00010017);
        p_Writer.Write(0x5f7ffff0);

        At(s_Wide ? 192 : 176);
        if (p_Hinge)
        {
            p_Writer.Write(0x12);
            p_Writer.Write(0x00440040);
            p_Writer.Write(0x10);
            At(s_Wide ? 216 : 196);
            p_Writer.Write(0x00010011);
            p_Writer.Write(1);
            p_Writer.Write(2f);
            p_Writer.Write(0x0001000e);
            p_Writer.Write(Twist.X);
            p_Writer.Write(Twist.Y);
            p_Writer.Write(1f);
            p_Writer.Write(0x0c);
        }
        else
        {
            p_Writer.Write(0x13);
            p_Writer.Write(0x00640060);
            Rotation(ParentFrame);
            At(s_Wide ? 288 : 256);
            p_Writer.Write(0x00010011);
            p_Writer.Write(3);
            p_Writer.Write(2f);
            p_Writer.Write(0x0001000f);
            p_Writer.Write(1);
            p_Writer.Write(Twist.X);
            p_Writer.Write(Twist.Y);
            p_Writer.Write(0.8f);
            p_Writer.Write(0x00010010);
            p_Writer.Write(0x00380000);
            p_Writer.Write(-100f);
            p_Writer.Write(Cone);
            p_Writer.Write(0.8f);
            p_Writer.Write(0x00010010);
            p_Writer.Write(0x101);
            p_Writer.Write(Plane.X);
            p_Writer.Write(Plane.Y);
            p_Writer.Write(0.8f);
        }
        p_Writer.Write(5);
        p_Writer.Write(0x30);
        p_Writer.Write(0x7f7fffee);
        At(p_Hinge ? (s_Wide ? 272 : 256) : (s_Wide ? 384 : 352));
    }

    protected internal override void Read(HkReader p_Reader)
    {
        var s_Wide = p_Reader.PointerSize == 8;
        void Skip(int p_Bytes)
        {
            for (var i = 0; i < p_Bytes; i += sizeof(uint))
                p_Reader.ReadUInt32();
        }
        Matrix4x4 Frame()
        {
            var a = p_Reader.ReadVector4();
            var b = p_Reader.ReadVector4();
            var c = p_Reader.ReadVector4();
            var t = p_Reader.ReadVector4();
            return new(a.X, a.Y, a.Z, 0, b.X, b.Y, b.Z, 0, c.X, c.Y, c.Z, 0, t.X, t.Y, t.Z, 1);
        }

        Skip(s_Wide ? 48 : 32);
        ChildFrame = Frame();
        ParentFrame = Frame();
        Skip(p_Hinge ? (s_Wide ? 56 : 52) : (s_Wide ? 132 : 116));
        Twist = new Vector2(p_Reader.ReadSingle(), p_Reader.ReadSingle());
        if (!p_Hinge)
        {
            Skip(16);
            Cone = p_Reader.ReadSingle();
            Skip(12);
            Plane = new Vector2(p_Reader.ReadSingle(), p_Reader.ReadSingle());
        }
    }
}
