using System.Linq;
using System.Numerics;

namespace RimeLib.Havok.Frostbite2_0.Packfile;

/// <summary>
/// A constraint between two bodies. BF3's physics resources hold one for an object hung on the world:
/// the game makes its own from the data, between the object's body and the world's, so the bodies
/// here only stand for them.
/// </summary>
public sealed class HkpConstraintInstance : HkObject
{
    public override string ClassName => "hkpConstraintInstance";

    public HkpConstraintData? Data { get; set; }
    public HkObject? ConstraintModifiers { get; set; }
    public HkpRigidBody? EntityA { get; set; }
    public HkpRigidBody? EntityB { get; set; }
    public byte Priority { get; set; } = 1;
    public bool WantRuntime { get; set; } = true;
    public byte DestructionRemapInfo { get; set; }
    public ushort ListenersCapacity { get; set; }
    public string? Name { get; set; }
    public ulong UserData { get; set; }
    public uint Uid { get; set; }

    protected internal override void Write(HkWriter p_Writer)
    {
        base.Write(p_Writer);
        p_Writer.WritePointerSlot();
        p_Writer.WriteObject(Data);
        p_Writer.WriteObject(ConstraintModifiers);
        p_Writer.WriteObject(EntityA);
        p_Writer.WriteObject(EntityB);
        p_Writer.Write(Priority);
        p_Writer.Write(WantRuntime);
        p_Writer.Write(DestructionRemapInfo);
        HkSmallArray.Write(p_Writer, ListenersCapacity);
        p_Writer.WriteString(Name);
        p_Writer.WriteUlong(UserData);
        p_Writer.WritePointerSlot();
        p_Writer.Write(Uid);
        p_Writer.EndClass();
    }

    protected internal override void Read(HkReader p_Reader)
    {
        base.Read(p_Reader);
        p_Reader.SkipPointerSlot();
        Data = p_Reader.ReadObject<HkpConstraintData>();
        ConstraintModifiers = p_Reader.ReadObject();
        EntityA = p_Reader.ReadObject<HkpRigidBody>();
        EntityB = p_Reader.ReadObject<HkpRigidBody>();
        Priority = p_Reader.ReadByte();
        WantRuntime = p_Reader.ReadBool();
        DestructionRemapInfo = p_Reader.ReadByte();
        ListenersCapacity = HkSmallArray.Read(p_Reader);
        Name = p_Reader.ReadString();
        UserData = p_Reader.ReadUlong();
        p_Reader.SkipPointerSlot();
        Uid = p_Reader.ReadUInt32();
        p_Reader.EndClass();
    }
}

/// <summary>How a constraint holds its bodies: a run of atoms, each led by its type.</summary>
public abstract class HkpConstraintData : HkObject
{
    public ulong UserData { get; set; }

    protected internal override void Write(HkWriter p_Writer)
    {
        base.Write(p_Writer);
        p_Writer.WriteUlong(UserData);
    }

    protected internal override void Read(HkReader p_Reader)
    {
        base.Read(p_Reader);
        UserData = p_Reader.ReadUlong();
    }

    protected static void Expect(HkReader p_Reader, ushort p_Type)
    {
        var s_Type = p_Reader.ReadUInt16();
        if (s_Type != p_Type)
            throw new System.IO.InvalidDataException($"A constraint atom of type {s_Type} where {p_Type} belongs.");
    }
}

/// <summary>hkpSetLocalTransformsConstraintAtom: the constraint's frame in each body's space, a hinge's axis first, its pivot last.</summary>
public sealed class HkpSetLocalTransformsAtom
{
    private const ushort c_Type = 2;

    public Vector4[] TransformA { get; set; } = new Vector4[4];
    public Vector4[] TransformB { get; set; } = new Vector4[4];

    internal void Write(HkWriter p_Writer)
    {
        p_Writer.Align(16);
        p_Writer.Write(c_Type);
        foreach (var s_Vector in TransformA.Concat(TransformB))
            p_Writer.Write(s_Vector);
    }

    internal void Read(HkReader p_Reader)
    {
        for (var i = 0; i < 8; ++i)
            (i < 4 ? TransformA : TransformB)[i % 4] = p_Reader.ReadVector4();
    }
}

/// <summary>hkpSetupStabilizationAtom, with the padding its constructor leaves as it was.</summary>
public sealed class HkpSetupStabilizationAtom
{
    internal const ushort c_Type = 0x17;

    public bool Enabled { get; set; }

    /// <summary>What Havok's constructor gives it: no limit.</summary>
    public uint MaxAngle { get; set; } = 0x5F7FFFF0;
    public uint PaddingLow { get; set; } = 0xFFFFFFFF;
    public uint PaddingHigh { get; set; }

    internal void Write(HkWriter p_Writer)
    {
        p_Writer.Write(c_Type);
        p_Writer.Write(Enabled);
        p_Writer.Write(MaxAngle);
        p_Writer.Write(PaddingLow);
        p_Writer.Write(PaddingHigh);
    }

    internal void Read(HkReader p_Reader)
    {
        Enabled = p_Reader.ReadBool();
        MaxAngle = p_Reader.ReadUInt32();
        PaddingLow = p_Reader.ReadUInt32();
        PaddingHigh = p_Reader.ReadUInt32();
    }
}

/// <summary>hkpBallSocketConstraintAtom: what keeps the pivots together.</summary>
public sealed class HkpBallSocketAtom
{
    internal const ushort c_Type = 5;

    public byte SolvingMethod { get; set; } = 1;
    public byte BodiesToNotify { get; set; }
    public byte VelocityStabilizationFactor { get; set; } = 0x30;
    public uint MaxImpulse { get; set; } = 0x7F7FFFEE;
    public float InertiaStabilizationFactor { get; set; }

    internal void Write(HkWriter p_Writer)
    {
        p_Writer.Align(4);
        p_Writer.Write(c_Type);
        p_Writer.Write(SolvingMethod);
        p_Writer.Write(BodiesToNotify);
        p_Writer.Write(VelocityStabilizationFactor);
        p_Writer.Write(MaxImpulse);
        p_Writer.Write(InertiaStabilizationFactor);
    }

    internal void Read(HkReader p_Reader)
    {
        SolvingMethod = p_Reader.ReadByte();
        BodiesToNotify = p_Reader.ReadByte();
        VelocityStabilizationFactor = p_Reader.ReadByte();
        MaxImpulse = p_Reader.ReadUInt32();
        InertiaStabilizationFactor = p_Reader.ReadSingle();
    }
}

/// <summary>A hinge that turns freely about its axis.</summary>
public sealed class HkpHingeConstraintData : HkpConstraintData
{
    private const ushort c_2dAngType = 0xC;

    public override string ClassName => "hkpHingeConstraintData";

    public HkpSetLocalTransformsAtom Transforms { get; set; } = new();
    public HkpSetupStabilizationAtom SetupStabilization { get; set; } = new();
    public byte FreeRotationAxis { get; set; }
    public HkpBallSocketAtom BallSocket { get; set; } = new();

    protected internal override void Write(HkWriter p_Writer)
    {
        base.Write(p_Writer);
        Transforms.Write(p_Writer);
        SetupStabilization.Write(p_Writer);
        p_Writer.Write(c_2dAngType);
        p_Writer.Write(FreeRotationAxis);
        BallSocket.Write(p_Writer);
        p_Writer.EndClass();
    }

    protected internal override void Read(HkReader p_Reader)
    {
        base.Read(p_Reader);
        p_Reader.Align(16);
        Expect(p_Reader, 2);
        Transforms.Read(p_Reader);
        Expect(p_Reader, HkpSetupStabilizationAtom.c_Type);
        SetupStabilization.Read(p_Reader);
        Expect(p_Reader, c_2dAngType);
        FreeRotationAxis = p_Reader.ReadByte();
        p_Reader.Align(4);
        Expect(p_Reader, HkpBallSocketAtom.c_Type);
        BallSocket.Read(p_Reader);
        p_Reader.EndClass();
    }
}

/// <summary>A hinge that turns between two angles, from where its body is put into the world.</summary>
public sealed class HkpLimitedHingeConstraintData : HkpConstraintData
{
    private const ushort c_MotorType = 0x12, c_FrictionType = 0x11, c_LimitType = 0xE, c_2dAngType = 0xC;

    public override string ClassName => "hkpLimitedHingeConstraintData";

    public HkpSetLocalTransformsAtom Transforms { get; set; } = new();
    public HkpSetupStabilizationAtom SetupStabilization { get; set; } = new();

    public bool MotorEnabled { get; set; }
    public byte MotorAxis { get; set; }

    /// <summary>Where the motor keeps its state among the solver's results, as Havok's constructor sets them.</summary>
    public ushort[] MotorOffsets { get; set; } = [0x40, 0x44, 0x10];
    public float MotorTargetAngle { get; set; }
    public HkObject? Motor { get; set; }

    public bool FrictionEnabled { get; set; } = true;
    public byte FirstFrictionAxis { get; set; }
    public byte NumFrictionAxes { get; set; } = 1;
    public float MaxFrictionTorque { get; set; }

    public bool LimitEnabled { get; set; } = true;
    public byte LimitAxis { get; set; }

    /// <summary>In radians.</summary>
    public float MinAngle { get; set; }
    public float MaxAngle { get; set; }
    public float AngularLimitsTauFactor { get; set; } = 1f;

    public byte FreeRotationAxis { get; set; }
    public HkpBallSocketAtom BallSocket { get; set; } = new();

    protected internal override void Write(HkWriter p_Writer)
    {
        base.Write(p_Writer);
        Transforms.Write(p_Writer);
        SetupStabilization.Write(p_Writer);

        p_Writer.Write(c_MotorType);
        p_Writer.Write(MotorEnabled);
        p_Writer.Write(MotorAxis);
        foreach (var s_Offset in MotorOffsets)
            p_Writer.Write(s_Offset);
        p_Writer.Write(MotorTargetAngle);
        p_Writer.WriteObject(Motor);

        p_Writer.Write(c_FrictionType);
        p_Writer.Write(FrictionEnabled);
        p_Writer.Write(FirstFrictionAxis);
        p_Writer.Write(NumFrictionAxes);
        p_Writer.Write(MaxFrictionTorque);

        p_Writer.Write(c_LimitType);
        p_Writer.Write(LimitEnabled);
        p_Writer.Write(LimitAxis);
        p_Writer.Write(MinAngle);
        p_Writer.Write(MaxAngle);
        p_Writer.Write(AngularLimitsTauFactor);

        p_Writer.Write(c_2dAngType);
        p_Writer.Write(FreeRotationAxis);
        BallSocket.Write(p_Writer);
        p_Writer.EndClass();
    }

    protected internal override void Read(HkReader p_Reader)
    {
        base.Read(p_Reader);
        p_Reader.Align(16);
        Expect(p_Reader, 2);
        Transforms.Read(p_Reader);
        Expect(p_Reader, HkpSetupStabilizationAtom.c_Type);
        SetupStabilization.Read(p_Reader);

        Expect(p_Reader, c_MotorType);
        MotorEnabled = p_Reader.ReadBool();
        MotorAxis = p_Reader.ReadByte();
        for (var i = 0; i < MotorOffsets.Length; ++i)
            MotorOffsets[i] = p_Reader.ReadUInt16();
        MotorTargetAngle = p_Reader.ReadSingle();
        Motor = p_Reader.ReadObject();

        Expect(p_Reader, c_FrictionType);
        FrictionEnabled = p_Reader.ReadBool();
        FirstFrictionAxis = p_Reader.ReadByte();
        NumFrictionAxes = p_Reader.ReadByte();
        MaxFrictionTorque = p_Reader.ReadSingle();

        Expect(p_Reader, c_LimitType);
        LimitEnabled = p_Reader.ReadBool();
        LimitAxis = p_Reader.ReadByte();
        MinAngle = p_Reader.ReadSingle();
        MaxAngle = p_Reader.ReadSingle();
        AngularLimitsTauFactor = p_Reader.ReadSingle();

        Expect(p_Reader, c_2dAngType);
        FreeRotationAxis = p_Reader.ReadByte();
        p_Reader.Align(4);
        Expect(p_Reader, HkpBallSocketAtom.c_Type);
        BallSocket.Read(p_Reader);
        p_Reader.EndClass();
    }
}

/// <summary>A pivot the body turns about in any direction.</summary>
public sealed class HkpBallAndSocketConstraintData : HkpConstraintData
{
    private const ushort c_TranslationsType = 3;

    public override string ClassName => "hkpBallAndSocketConstraintData";

    public Vector4 TranslationA { get; set; }
    public Vector4 TranslationB { get; set; }
    public HkpSetupStabilizationAtom SetupStabilization { get; set; } = new();
    public HkpBallSocketAtom BallSocket { get; set; } = new();

    protected internal override void Write(HkWriter p_Writer)
    {
        base.Write(p_Writer);
        p_Writer.Align(16);
        p_Writer.Write(c_TranslationsType);
        p_Writer.Write(TranslationA);
        p_Writer.Write(TranslationB);
        SetupStabilization.Write(p_Writer);
        BallSocket.Write(p_Writer);
        p_Writer.EndClass();
    }

    protected internal override void Read(HkReader p_Reader)
    {
        base.Read(p_Reader);
        p_Reader.Align(16);
        Expect(p_Reader, c_TranslationsType);
        TranslationA = p_Reader.ReadVector4();
        TranslationB = p_Reader.ReadVector4();
        Expect(p_Reader, HkpSetupStabilizationAtom.c_Type);
        SetupStabilization.Read(p_Reader);
        Expect(p_Reader, HkpBallSocketAtom.c_Type);
        BallSocket.Read(p_Reader);
        p_Reader.EndClass();
    }
}

/// <summary>Another constraint that lets go where the impulse on it passes a threshold.</summary>
public sealed class HkpBreakableConstraintData : HkpConstraintData
{
    private const ushort c_BridgeType = 1;

    public override string ClassName => "hkpBreakableConstraintData";

    /// <summary>hkpBridgeConstraintAtom's data: the constraint itself, set as it is built.</summary>
    public HkObject? Bridged { get; set; }
    public HkpConstraintData? Data { get; set; }
    public ushort ChildRuntimeSize { get; set; }
    public ushort ChildNumSolverResults { get; set; }
    public float SolverResultLimit { get; set; }
    public bool RemoveWhenBroken { get; set; }
    public bool RevertBackVelocityOnBreak { get; set; }

    protected internal override void Write(HkWriter p_Writer)
    {
        base.Write(p_Writer);
        p_Writer.Write(c_BridgeType);
        p_Writer.WritePointerSlot();
        p_Writer.WriteObject(Bridged);
        p_Writer.WriteObject(Data);
        p_Writer.Write(ChildRuntimeSize);
        p_Writer.Write(ChildNumSolverResults);
        p_Writer.Write(SolverResultLimit);
        p_Writer.Write(RemoveWhenBroken);
        p_Writer.Write(RevertBackVelocityOnBreak);
        p_Writer.EndClass();
    }

    protected internal override void Read(HkReader p_Reader)
    {
        base.Read(p_Reader);
        Expect(p_Reader, c_BridgeType);
        p_Reader.SkipPointerSlot();
        Bridged = p_Reader.ReadObject();
        Data = p_Reader.ReadObject<HkpConstraintData>();
        ChildRuntimeSize = p_Reader.ReadUInt16();
        ChildNumSolverResults = p_Reader.ReadUInt16();
        SolverResultLimit = p_Reader.ReadSingle();
        RemoveWhenBroken = p_Reader.ReadBool();
        RevertBackVelocityOnBreak = p_Reader.ReadBool();
        p_Reader.EndClass();
    }
}
