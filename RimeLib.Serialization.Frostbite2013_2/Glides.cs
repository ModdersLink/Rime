using System;
using System.Collections.Generic;
using System.Linq;
using Rime.Serialization.Types;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization.Conversion;
using RimeLib.Serialization.Frostbite2_0.Ebx;
using RimeLib.Serialization.Shared;
using FbUtils = RimeLib.Frostbite.Utils;

namespace RimeLib.Serialization.Frostbite2013_2;

/// <summary>
/// What glides between two places as a number does, for an engine that has no entity to glide a number, nor any to make a
/// transform of numbers. Here a number is stepped up and reset by events, an interpolator follows it, and its lane of a
/// vector is where a transform is built at. Instead a sequence plays the way there, pauses, and plays the way back.
/// </summary>
internal static class Glides
{
    private static readonly IContainerTypeResolver s_Types = GameTypes.Default(EngineType.Frostbite2013_2);

    /// <summary>How long the sequence stays where it pauses, in milliseconds: it pauses some frames late.</summary>
    private const int c_Rest = 500;

    /// <summary>How many steps a curve that is not linear is played in.</summary>
    private const int c_Steps = 12;

    /// <summary>The flags of an object that events reach on client and server; without them the engine sends it none.</summary>
    internal const uint TakesEvents = 3u << 25;

    private const EventConnectionTargetType c_Both = EventConnectionTargetType.EventConnectionTargetType_ClientAndServer;

    /// <summary>The partition with a sequence for each of its glides; the same partition where it has none.</summary>
    public static DatabasePartitionBase Replace(DatabasePartitionBase p_Partition)
    {
        if (p_Partition.PrimaryInstance is not IPrefabBlueprint s_Prefab || !p_Partition.Instances.Any(p_I => p_I is IFloatInterpolatorEntityData))
            return p_Partition;

        var s_Glides = p_Partition.Instances.OfType<IFloatInterpolatorEntityData>().Select(p_G => Find(p_Partition, s_Prefab, p_G)).OfType<Glide>().ToList();
        if (s_Glides.Count == 0)
            return p_Partition;

        var (s_Result, s_Changed) = Open(p_Partition, s_Prefab);
        foreach (var s_Glide in s_Glides)
            Play(s_Result, s_Changed, s_Glide);
        return s_Result;
    }

    /// <summary>The partition with a prefab whose objects and connections may change: the source is read by others.</summary>
    public static (DatabasePartition Partition, IPrefabBlueprint Prefab) Open(DatabasePartitionBase p_Partition, IPrefabBlueprint p_Prefab)
    {
        var s_Changed = Copy(p_Prefab);
        s_Changed.PropertyConnections = p_Prefab.PropertyConnections.ToList();
        s_Changed.EventConnections = p_Prefab.EventConnections.ToList();
        s_Changed.Objects = p_Prefab.Objects.ToList();

        var s_Result = new DatabasePartition { Name = p_Partition.Name, PartitionGuid = p_Partition.PartitionGuid, PrimaryInstanceGuid = ((DatabasePartition)p_Partition).PrimaryInstanceGuid };
        foreach (var s_Instance in p_Partition.Instances)
            s_Result.InstanceMap.Add(s_Instance.InstanceId, ReferenceEquals(s_Instance, p_Prefab) ? (DataContainerBase)s_Changed : s_Instance);
        return (s_Result, s_Changed);
    }

    /// <param name="Number">The number followed.</param>
    /// <param name="Vector">The place it is a lane of.</param>
    /// <param name="Builder">What builds the transform the glide moves.</param>
    /// <param name="At">Where the transform is when the number is a value.</param>
    private sealed record Glide(IFloatInterpolatorEntityData Interpolator, IFloatEntityData Number, IVecBuilderEntityData Vector, ITransformBuilderEntityData Builder, Func<float, LinearTransform> At);

    /// <summary>The glide of an interpolator, null where it does not follow a number to one lane of a transform's place.</summary>
    private static Glide? Find(DatabasePartitionBase p_Partition, IPrefabBlueprint p_Prefab, IFloatInterpolatorEntityData p_Interpolator)
    {
        DataContainerBase? At(CtrRefBase p_Ref) => p_Ref.IsNull() || p_Ref.PartitionGuid != p_Partition.PartitionGuid ? null : p_Partition.FindInstance(p_Ref.InstanceId);
        var s_Properties = p_Prefab.PropertyConnections;

        var s_In = s_Properties.Where(p_C => ReferenceEquals(At((CtrRefBase)p_C.Target), p_Interpolator)).ToList();
        var s_Out = s_Properties.Where(p_C => ReferenceEquals(At((CtrRefBase)p_C.Source), p_Interpolator)).ToList();
        if (s_In is not [var s_Followed] || s_Followed.TargetFieldId != Hash("In") || At((CtrRefBase)s_Followed.Source) is not IFloatEntityData s_Number ||
            s_Out is not [var s_Led] || At((CtrRefBase)s_Led.Target) is not IVecBuilderEntityData s_Vector || p_Interpolator.UseVelocity)
            return null;

        var s_Lane = new[] { "X", "Y", "Z" }.ToList().FindIndex(p_L => Hash(p_L) == s_Led.TargetFieldId);
        if (s_Lane < 0 || s_Properties.Count(p_C => ReferenceEquals(At((CtrRefBase)p_C.Target), s_Vector)) != 1 ||
            s_Properties.Where(p_C => ReferenceEquals(At((CtrRefBase)p_C.Source), s_Vector)).ToList() is not [var s_Placing] ||
            s_Placing.TargetFieldId != Hash("Trans") || At((CtrRefBase)s_Placing.Target) is not ITransformBuilderEntityData s_Builder ||
            s_Properties.Count(p_C => ReferenceEquals(At((CtrRefBase)p_C.Target), s_Builder)) != 1)
            return null;

        // Up by its step and back is what a sequence can play: any other event would take the number somewhere else.
        var s_Events = p_Prefab.EventConnections.Where(p_C => ReferenceEquals(At((CtrRefBase)p_C.Target), s_Number)).Select(p_C => p_C.TargetEvent.Id).ToHashSet();
        if (!s_Events.Contains(Hash("Increment")) || !s_Events.All(p_E => p_E == Hash("Increment") || p_E == Hash("Reset") || p_E == Hash("Decrement")))
            return null;

        return new Glide(p_Interpolator, s_Number, s_Vector, s_Builder, p_Value => new LinearTransform
        {
            right = s_Builder.Left,
            up = s_Builder.Up,
            forward = s_Builder.Forward,
            trans = new Vec3 { x = s_Lane == 0 ? p_Value : s_Vector.X, y = s_Lane == 1 ? p_Value : s_Vector.Y, z = s_Lane == 2 ? p_Value : s_Vector.Z },
        });
    }

    private static void Play(DatabasePartition p_Partition, IPrefabBlueprint p_Prefab, Glide p_Glide)
    {
        var (s_Start, s_End) = (p_Glide.Number.DefaultValue, p_Glide.Number.DefaultValue + p_Glide.Number.IncDecValue);
        var s_Duration = System.Math.Max(1, (int)MathF.Round(p_Glide.Interpolator.Duration * 1000));
        var s_Steps = p_Glide.Interpolator.InterpolationType == PropertyInterpolationType.PropertyInterpolationType_Linear ? 1 : c_Steps;
        var s_Track = s_Types.Create<ITransformPropertyTrackData>(p_New => { p_New.Id = Hash("Transform"); p_New.InterpolationType = InterpolationType.InterpolationType_Linear; });
        foreach (var (s_Offset, s_From, s_To) in new[] { (0, s_Start, s_End), (s_Duration + c_Rest, s_End, s_Start) })
        {
            for (var i = 0; i <= s_Steps; i++)
            {
                s_Track.Times.Add(s_Offset + s_Duration * i / s_Steps);
                s_Track.Values.Add(p_Glide.At(s_From + (s_To - s_From) * Eased(p_Glide.Interpolator, (float)i / s_Steps)));
            }
        }

        var s_Arrived = Hash("Arrived");
        var s_Realm = p_Glide.Number.Realm;
        var s_Sequence = s_Types.Create<ISequenceEntityData>(p_New =>
        {
            p_New.Flags = TakesEvents;
            p_New.Realm = s_Realm;
            p_New.SequenceLength = 2 * s_Duration + c_Rest;
            p_New.AutoPlayFirstFrame = true;
        });
        s_Sequence.Events.Add(s_Types.Create<ISequenceEventData>(p_New => { p_New.Event = s_Types.Create<IEventSpec>(p_EventSpec => p_EventSpec.Id = s_Arrived); p_New.Time = s_Duration; }));
        // The number says which way is next, so events that would not change it do not move anything.
        var s_Away = s_Types.Create<IEventGateEntityData>(p_New => { p_New.Flags = TakesEvents; p_New.Realm = s_Realm; p_New.Default = true; });
        var s_Back = s_Types.Create<IEventGateEntityData>(p_New => { p_New.Flags = TakesEvents; p_New.Realm = s_Realm; p_New.Default = false; });

        var s_Id = ((DataContainerBase)p_Glide.Interpolator).InstanceId;
        CtrRefBase Add(IDataContainer p_Instance, string p_What)
        {
            ((DataContainerBase)p_Instance).InstanceId = new DataContainerId.Guid(PartitionConversion.Derived(p_Partition.PartitionGuid, $"glide/{s_Id}/{p_What}"));
            ((DataContainerBase)p_Instance).Partition = p_Partition;
            p_Partition.InstanceMap.Add(((DataContainerBase)p_Instance).InstanceId, (DataContainerBase)p_Instance);
            return new CtrRefBase(p_Partition.PartitionGuid, ((DataContainerBase)p_Instance).InstanceId);
        }

        var s_TrackRef = Add(s_Track, "track");
        s_Sequence.PropertyTracks.Add(new SharedRef<IPropertyTrackData>(s_TrackRef));
        var (s_SequenceRef, s_AwayRef, s_BackRef) = (Add(s_Sequence, "sequence"), Add(s_Away, "away"), Add(s_Back, "back"));
        foreach (var s_Ref in new[] { s_SequenceRef, s_AwayRef, s_BackRef })
            p_Prefab.Objects.Add(new SharedRef<IGameObjectData>(s_Ref));

        bool Is(CtrRefBase p_Ref, IDataContainer p_Instance) => p_Ref.PartitionGuid == p_Partition.PartitionGuid && p_Ref.InstanceId.Equals(((DataContainerBase)p_Instance).InstanceId);
        p_Prefab.PropertyConnections = p_Prefab.PropertyConnections
            .Where(p_C => !Is((CtrRefBase)p_C.Target, p_Glide.Interpolator) && !Is((CtrRefBase)p_C.Target, p_Glide.Vector) && !Is((CtrRefBase)p_C.Target, p_Glide.Builder)).Select(p_C => !Is((CtrRefBase)p_C.Source, p_Glide.Builder) ? p_C : s_Types.Create<IPropertyConnection>(p_New =>
            {
                p_New.Source = To(s_SequenceRef);
                p_New.Target = p_C.Target;
                p_New.SourceFieldId = Hash("Transform");
                p_New.TargetFieldId = p_C.TargetFieldId;
                p_New.ShouldNetworkValue = p_C.ShouldNetworkValue;
            })).ToList();
        p_Prefab.EventConnections = p_Prefab.EventConnections.Select(p_C => !Is((CtrRefBase)p_C.Target, p_Glide.Number) ? p_C : s_Types.Create<IEventConnection>(p_New =>
        {
            p_New.Source = p_C.Source;
            p_New.Target = To(p_C.TargetEvent.Id == Hash("Increment") ? s_AwayRef : s_BackRef);
            p_New.SourceEvent = p_C.SourceEvent;
            p_New.TargetEvent = s_Types.Create<IEventSpec>(p_EventSpec => p_EventSpec.Id = Hash("In"));
            p_New.TargetType = p_C.TargetType;
        })).ToList();

        void Connect(CtrRefBase p_Source, int p_Event, CtrRefBase p_Target, string p_Does) => p_Prefab.EventConnections.Add(s_Types.Create<IEventConnection>(p_New =>
        {
            p_New.Source = To(p_Source);
            p_New.Target = To(p_Target);
            p_New.SourceEvent = s_Types.Create<IEventSpec>(p_EventSpec => p_EventSpec.Id = p_Event);
            p_New.TargetEvent = s_Types.Create<IEventSpec>(p_EventSpec => p_EventSpec.Id = Hash(p_Does));
            p_New.TargetType = c_Both;
        }));
        foreach (var (s_Gate, s_Other) in new[] { (s_AwayRef, s_BackRef), (s_BackRef, s_AwayRef) })
        {
            Connect(s_Gate, Hash("Out"), s_SequenceRef, "Start");
            Connect(s_Gate, Hash("Out"), s_Gate, "Close");
            Connect(s_Gate, Hash("Out"), s_Other, "Open");
        }

        Connect(s_SequenceRef, s_Arrived, s_SequenceRef, "Pause");
    }

    /// <summary>How far along the way it is after a part of the time.</summary>
    private static float Eased(IFloatInterpolatorEntityData p_Interpolator, float p_Time)
    {
        float In(float t) => p_Interpolator.InterpolationType switch
        {
            PropertyInterpolationType.PropertyInterpolationType_Quad => t * t,
            PropertyInterpolationType.PropertyInterpolationType_Cubic => t * t * t,
            PropertyInterpolationType.PropertyInterpolationType_Quart => t * t * t * t,
            PropertyInterpolationType.PropertyInterpolationType_Quint => t * t * t * t * t,
            PropertyInterpolationType.PropertyInterpolationType_Sine => 1 - MathF.Cos(t * MathF.PI / 2),
            PropertyInterpolationType.PropertyInterpolationType_Circ => 1 - MathF.Sqrt(1 - t * t),
            PropertyInterpolationType.PropertyInterpolationType_Expo => t <= 0 ? 0 : t >= 1 ? 1 : MathF.Pow(2, 10 * (t - 1)),
            _ => t,
        };
        float Out(float t) => 1 - In(1 - t);
        return p_Interpolator.InterpolationMode switch
        {
            PropertyInterpolationMode.PropertyInterpolationMode_Out => Out(p_Time),
            PropertyInterpolationMode.PropertyInterpolationMode_InOut => p_Time < 0.5f ? In(2 * p_Time) / 2 : 0.5f + Out(2 * p_Time - 1) / 2,
            PropertyInterpolationMode.PropertyInterpolationMode_OutIn => p_Time < 0.5f ? Out(2 * p_Time) / 2 : 0.5f + In(2 * p_Time - 1) / 2,
            _ => In(p_Time),
        };
    }

    private static ICtrRef<IDataContainer> To(CtrRefBase p_Ref)
    {
        var s_Ref = new SharedRef<IDataContainer>();
        s_Ref.SetValue(p_Ref.PartitionGuid, p_Ref.InstanceId);
        return s_Ref;
    }

    internal static T Copy<T>(T p_Object) where T : class
    {
        var s_Copy = (T)Activator.CreateInstance(p_Object.GetType())!;
        foreach (var s_Field in p_Object.GetType().GetProperties().Where(p_P => p_P.CanWrite && p_P.CanRead && p_P.GetIndexParameters().Length == 0))
            s_Field.SetValue(s_Copy, s_Field.GetValue(p_Object));
        return s_Copy;
    }

    private static int Hash(string p_Name) => (int)FbUtils.HashQuick(p_Name);
}
