using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using RimeLib.Animation.Authoring;
using RimeLib.Animation.EA.GenericData;
using RimeLib.Animation.EA.Types;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using Rimelib.Animation.Frostbite2_0.Frostbite;

namespace RimeLib.Animation.Frostbite2_0.Authoring;

public sealed class SeatPoseBuilder : ISeatPoseBuilder
{
    const string c_StaticBank = "animations/antanimations/s_basicassets";

    static readonly string[] s_VehicleBanks = ["animations/antanimations/b_vehicle", "animations/antanimations/b_vanmodified"];

    // This bank is on every multiplayer level. It has the driver of the Humvee, and otherwise only soldiers on foot.
    const string c_SoldierBank = "animations/antanimations/b_basicassetsmp";
    const string c_HumveeDriver = "Humvee_DriverPose";

    // The layout of the clips for each view.
    static readonly Dictionary<string, string> s_Views = new()
    {
        ["Anim"] = "firstPerson", ["FullBodyWeaponRoot"] = "thirdPerson", ["LowerBodyFullTrajectory"] = "ownWeapon"
    };

    // The clips of the game have the soldier turned like this under the joints that place him in the vehicle.
    internal static readonly Quaternion s_Turn = Quaternion.CreateFromAxisAngle(Vector3.UnitY, -MathF.PI / 2);

    // The joints right under the ones that place the soldier.
    static readonly string[] s_Upper = ["Hips", "LeftAnkleEffectorAux", "RightAnkleEffectorAux"];

    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite2_0];

    public IReadOnlyList<byte[]> Build(IEngineMounter p_Mounter, IReadOnlyList<IReadOnlyList<SeatPose>> p_Banks)
    {
        var (s_Static, s_ById) = StaticBank(p_Mounter);
        return p_Banks.Select(p_Poses => new SeatPoseWriter(s_Static, s_ById).Write(p_Poses)).ToList();
    }

    static (List<AntObject> Objects, Dictionary<uint, AntObject> ById) StaticBank(IEngineMounter p_Mounter)
    {
        var s_Data = AntBankFile.Read(p_Mounter, c_StaticBank, out _, out var s_Error) ?? throw new InvalidDataException(s_Error);
        var s_Objects = AntBankFile.Load(s_Data).Objects;
        return (s_Objects, s_Objects.ToDictionary(p_Object => p_Object.InstanceId.ReferenceIndex));
    }

    internal static List<string> Slots(ant.ClipControllerAsset p_Controller, Dictionary<uint, AntObject> p_ById) =>
        ClipSampler.Slots(((ant.LayoutHierarchyAsset)p_ById[p_Controller.Target.ReferenceId.ReferenceIndex]).LayoutAssets
            .Select(p_L => (ant.LayoutAsset)p_ById[p_L.ReferenceId.ReferenceIndex]));

    public IReadOnlyList<StockSeatPose> Read(IEngineMounter p_Mounter)
    {
        var (s_Static, s_ById) = StaticBank(p_Mounter);
        var s_Clips = new Dictionary<uint, ant.AnimationAsset>();
        foreach (var s_Name in p_Mounter.GetPartitions().Keys.Where(p_Name => s_VehicleBanks.Any(p_Bank => p_Name.StartsWith(p_Bank, StringComparison.OrdinalIgnoreCase))).Append(c_SoldierBank))
            if (AntBankFile.Read(p_Mounter, s_Name, out _, out _) is { } s_Bank)
                foreach (var s_Clip in AntBankFile.Load(s_Bank).Objects.OfType<ant.AnimationAsset>().Where(p_Clip => s_Name != c_SoldierBank || p_Clip.ObjectName.StartsWith(c_HumveeDriver)))
                    s_Clips.TryAdd(s_Clip.InstanceId.ReferenceIndex, s_Clip);

        return s_Static.OfType<ant.ClipControllerAsset>()
            .Where(p_C => !p_C.ObjectName.Contains("Death") && !p_C.Target.IsNullRef && s_ById.TryGetValue(p_C.Target.ReferenceId.ReferenceIndex, out var s_Target) && s_Views.ContainsKey(s_Target.ObjectName))
            .Select(p_C => !p_C.Anim.IsNullRef && s_Clips.TryGetValue(p_C.Anim.ReferenceId.ReferenceIndex, out var s_Clip) ? Pose(p_C, s_Clip, s_ById) : null)
            .OfType<StockSeatPose>().DistinctBy(p_Pose => (p_Pose.Name, p_Pose.View)).OrderBy(p_Pose => p_Pose.Name).ToList();
    }

    static StockSeatPose? Pose(ant.ClipControllerAsset p_Controller, ant.AnimationAsset p_Clip, Dictionary<uint, AntObject> p_ById)
    {
        if (p_Clip.Additive || !p_ById.TryGetValue(p_Clip.ChannelToDofAsset.ReferenceId.ReferenceIndex, out var s_Map))
            return null;

        var s_Samples = ClipSampler.Read(p_Clip, (ant.ChannelToDofAsset)s_Map, Slots(p_Controller, p_ById));
        var s_Values = s_Samples.Channels.Zip(ClipSampler.At(s_Samples, p_Clip.TrimOffset + (p_Controller.NumTicks > 1 ? p_Clip.EndFrame / 2f : p_Clip.EndFrame)))
            .ToLookup(p_Pair => p_Pair.First.Joint);

        float[]? Of(string p_Joint, ClipChannelKind p_Kind, int p_Numbers) =>
            s_Values[p_Joint].Where(p_Pair => p_Pair.First.Kind == p_Kind).Select(p_Pair => new[] { p_Pair.Second.X, p_Pair.Second.Y, p_Pair.Second.Z, p_Pair.Second.W }[..p_Numbers]).FirstOrDefault();

        // The other clips of the same target do not place a soldier in a vehicle. Connect leads from the soldier to what carries
        // him: the vehicle, the gun mount that turns him, or the seat when he holds his own weapon.
        if (Of("Connect", ClipChannelKind.Rotation, 4) is not { } s_Connect || Of("Connect", ClipChannelKind.Translation, 3) is not { } s_Way)
            return null;

        var s_Back = Quaternion.Conjugate(new Vector4(s_Connect).AsQuaternion());
        var s_Place = new float[3];
        Vector3.Transform(-new Vector3(s_Way), s_Turn * s_Back).CopyTo(s_Place);

        var s_Joints = s_Values.Select(p_G => p_G.Key).Except(["AITrajectory", "Connect", "ConnectEnd"])
            .Select(p_Joint => (Name: p_Joint, Joint: new StockSeatJoint(Of(p_Joint, ClipChannelKind.Rotation, 4), Of(p_Joint, ClipChannelKind.Translation, 3))))
            .Where(p_J => p_J.Joint.Turn != null || p_J.Joint.Place != null).ToDictionary(p_J => p_J.Name, p_J => p_J.Joint);

        // Most clips have no turn in Connect, and a pose for Blender has none.
        foreach (var (_, s_Joint) in s_Joints.Where(p_J => s_Upper.Contains(p_J.Key)))
        {
            if (s_Joint.Turn != null)
                (s_Back * new Vector4(s_Joint.Turn).AsQuaternion()).AsVector4().CopyTo(s_Joint.Turn);
            if (s_Joint.Place != null)
                Vector3.Transform(new Vector3(s_Joint.Place), s_Back).CopyTo(s_Joint.Place);
        }

        return new StockSeatPose(p_Controller.ObjectName, s_Views[p_ById[p_Controller.Target.ReferenceId.ReferenceIndex].ObjectName], s_Place, s_Joints);
    }
}

/// <summary>
/// Writes a bank like the one of a stock vehicle. It has only clips, under the keys that controllers of the static bank name,
/// and it uses the channel maps of the static bank.
/// </summary>
sealed class SeatPoseWriter(List<AntObject> p_Static, Dictionary<uint, AntObject> p_ById) : AnimationSetWriter
{
    /// <summary>The joints that place the soldier in the vehicle.</summary>
    static readonly string[] s_PlaceJoints = ["AITrajectory", "Connect", "ConnectEnd"];

    public byte[] Write(IReadOnlyList<SeatPose> p_Poses)
    {
        foreach (var s_Pose in p_Poses)
        {
            try
            {
                WeaponMotionBuilder.CheckSamples(s_Pose.Motion);
                var s_Controller = p_Static.OfType<ant.ClipControllerAsset>().FirstOrDefault(p_C => p_C.ObjectName == s_Pose.Motion.Controller)
                    ?? throw new InvalidDataException($"The game has no seat motion '{s_Pose.Motion.Controller}'.");
                Clip(s_Pose, s_Controller, SeatPoseBuilder.Slots(s_Controller, p_ById).Select(ClipSampler.Channel).ToList());
            }
            catch (InvalidDataException s_Problem)
            {
                throw new InvalidDataException($"{s_Pose.Motion.Name} cannot be used. {s_Problem.Message}");
            }
        }

        // The game expects the clips in the order of their keys.
        m_Objects.Sort((a, b) => KeyNumber(a).CompareTo(KeyNumber(b)));

        var s_Stream = Serialize().AsSpan(sizeof(uint));
        var s_Count = (uint)m_Objects.Count;
        const uint c_Type = (uint)fb.AntPackagingType.AntPackagingType_Bundle;

        // The type, the bytes of the other six numbers, the type, the objects, the imports, the memory for the objects, and
        // zero for no more data. The memory is more than enough: in a bank of the game it is less than the bank's size.
        uint[] s_Header = [c_Type, 24, c_Type, s_Count, s_Count, (uint)s_Stream.Length * 2, 0];
        var s_Bank = new byte[s_Header.Length * sizeof(uint) + s_Stream.Length];
        for (var i = 0; i < s_Header.Length; i++)
            BinaryPrimitives.WriteUInt32BigEndian(s_Bank.AsSpan(i * sizeof(uint)), s_Header[i]);
        s_Stream.CopyTo(s_Bank.AsSpan(s_Header.Length * sizeof(uint)));
        return s_Bank;
    }

    static uint KeyNumber(Instance p_Object) => BinaryPrimitives.ReadUInt32BigEndian(Key(p_Object).ToByteArray());

    void Clip(SeatPose p_Pose, ant.ClipControllerAsset p_Controller, List<ClipChannel> p_Slots)
    {
        var s_Motion = p_Pose.Motion;

        // A map does not say to which layouts it belongs. For each view, the seats of the game use the largest one that fits.
        var (s_Map, s_Channels) = p_Static.OfType<ant.ChannelToDofAsset>()
            .Where(p_Map => p_Map.StorageType == 1 && p_Map.IndexData.All(p_Slot => p_Slot < p_Slots.Count && p_Slots[p_Slot].Kind != ClipChannelKind.Scale))
            .Select(p_Map => (Map: p_Map, Channels: p_Map.IndexData.Select(p_Slot => p_Slots[p_Slot]).ToList()))
            .Where(p_Map => s_PlaceJoints.All(p_Joint => p_Map.Channels.Any(p_C => p_C.Joint == p_Joint)))
            .OrderByDescending(p_Map => p_Map.Channels.Count).FirstOrDefault();
        if (s_Map == null)
            throw new InvalidDataException($"The game's motion '{p_Controller.ObjectName}' is not one of a soldier in a seat.");

        var s_Missing = s_Channels.Where(p_C => p_C.Kind != ClipChannelKind.Float).Select(p_C => p_C.Joint).Except(s_PlaceJoints).Except(s_Motion.Joints).ToList();
        if (s_Missing.Count > 0)
            throw new InvalidDataException($"It does not have {WeaponMotionBuilder.Names(s_Missing)}. Send it from Blender again.");

        var s_Fixed = Place(p_Pose, s_Channels.Any(p_C => p_C.Joint == "CameraJoint"));

        var s_End = (int)MathF.Max(1, p_Controller.NumTicks * p_Controller.FPSScale);
        var s_Length = s_Motion.Frames - 1;
        var s_Turns = MathF.Max(1, MathF.Round(p_Controller.NumTicks / AnimationBankWriter.TicksPerSecond * s_Motion.Rate / s_Length));
        var s_Times = s_Length < 1 ? [0, s_End] : Enumerable.Range(0, s_End + 1).ToList();
        var s_Frames = new List<Vector4[]>();

        foreach (var s_Time in s_Times)
        {
            var s_Frame = s_Length < 1 || s_Time == s_End ? 0 : s_Time * s_Turns * s_Length / s_End % s_Length;
            var s_Values = s_Channels.Select(p_C => s_Fixed.TryGetValue(p_C.Joint, out var s_Place)
                ? p_C.Kind == ClipChannelKind.Rotation ? s_Place.Rotation.AsVector4() : new Vector4(s_Place.Translation, 0)
                : p_C.Kind == ClipChannelKind.Float ? Vector4.Zero : Value(s_Motion, p_C, s_Frame)).ToArray();

            // The game blends the four numbers of two keys, so both keys need the same sign.
            for (var i = 0; i < s_Values.Length && s_Frames.Count > 0; i++)
                s_Values[i] = Near(s_Values[i], s_Frames[^1][i], s_Channels[i].Kind);

            s_Frames.Add(s_Values);
        }

        var s_Base = Record("AnimationAsset");
        s_Base["CodecType"] = AnimationBankWriter.RawCodec;
        s_Base["AnimId"] = RimeLib.Frostbite.Utils.HashQuickLowerCase(s_Motion.Id);
        s_Base["EndFrame"] = (ushort)s_End;
        s_Base["Additive"] = (byte)0;
        s_Base["ChannelToDofAsset"] = new Guid(s_Map.InstanceId.Value);

        var s_Clip = Add("RawAnimationAsset", s_Motion.Name);
        s_Clip["__guid"] = new Guid(p_Controller.Anim.ReferenceId.Value);
        s_Clip["__base"] = s_Base;
        s_Clip["NumKeys"] = s_Times.Count;
        s_Clip["QuatCount"] = s_Channels.Count(p_C => p_C.Kind == ClipChannelKind.Rotation);
        s_Clip["Vec3Count"] = s_Channels.Count(p_C => p_C.Kind == ClipChannelKind.Translation);
        s_Clip["FloatCount"] = s_Channels.Count(p_C => p_C.Kind == ClipChannelKind.Float);
        Items(s_Clip, "KeyTimes").AddRange(s_Times.Select(p_Time => (object?)(short)p_Time));
        s_Clip["Data"] = ClipWriter.Uncompressed(s_Frames, s_Channels.Count(p_C => p_C.Kind != ClipChannelKind.Float)).Cast<object?>().ToList();
    }

    /// <summary>What <see cref="s_PlaceJoints"/> have. Connect leads back to what carries the soldier.</summary>
    static Dictionary<string, (Quaternion Rotation, Vector3 Translation)> Place(SeatPose p_Pose, bool p_IsFirstPerson)
    {
        var s_Place = p_Pose.Place;
        if (p_IsFirstPerson)
        {
            JointTransform First(string p_Joint) =>
                JointTransform.FromSample(p_Pose.Motion.Samples.AsSpan(p_Pose.Motion.SampleAt(Array.IndexOf(p_Pose.Motion.Joints, p_Joint), 0)));

            var s_Base = First("CameraBase");
            s_Place -= Vector3.Transform(s_Base.Translation + Vector3.Transform(First("CameraJoint").Translation, s_Base.Rotation), SeatPoseBuilder.s_Turn);
        }

        return new Dictionary<string, (Quaternion, Vector3)>
        {
            ["AITrajectory"] = (SeatPoseBuilder.s_Turn, s_Place),
            ["Connect"] = (Quaternion.Identity, new Vector3(-s_Place.Z, -s_Place.Y, s_Place.X)),
            ["ConnectEnd"] = (Quaternion.Identity, Vector3.Zero)
        };
    }

    static Vector4 Value(WeaponMotion p_Motion, ClipChannel p_Channel, float p_Frame)
    {
        var s_Joint = Array.IndexOf(p_Motion.Joints, p_Channel.Joint);
        var s_Whole = (int)p_Frame;
        var s_Value = WeaponMotionBuilder.Sample(p_Motion.Samples, p_Motion.SampleAt(s_Joint, s_Whole), p_Channel.Kind);
        if (s_Whole == p_Frame)
            return s_Value;

        var s_Next = Near(WeaponMotionBuilder.Sample(p_Motion.Samples, p_Motion.SampleAt(s_Joint, s_Whole + 1), p_Channel.Kind), s_Value, p_Channel.Kind);
        var s_Between = Vector4.Lerp(s_Value, s_Next, p_Frame - s_Whole);
        return p_Channel.Kind == ClipChannelKind.Rotation ? Vector4.Normalize(s_Between) : s_Between;
    }

    /// <summary>The value, or for a rotation its negative when that is closer to the other one.</summary>
    static Vector4 Near(Vector4 p_Value, Vector4 p_Other, ClipChannelKind p_Kind) =>
        p_Kind == ClipChannelKind.Rotation && Vector4.Dot(p_Value, p_Other) < 0 ? -p_Value : p_Value;
}
