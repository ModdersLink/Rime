using System;
using System.Collections.Generic;
using System.Linq;
using Rime.Serialization.Types;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization.Conversion;
using RimeLib.Serialization.Shared;

namespace RimeLib.Serialization.Frostbite2013_2;

/// <summary>
/// What a sequence moves that a switch has play forwards or backwards, as Hardline's doors, for an engine whose sequences
/// only ever go one way. A sequence of its own plays each way on the server, which tells the clients where that is.
/// </summary>
internal static class Reflections
{
    /// <summary>
    /// How long a start waits, in seconds, which is until the next tick: the event that starts a sequence can come before
    /// the one that says which way it goes.
    /// </summary>
    private const float c_Wait = 0.001f;

    /// <summary>One way a sequence is played, and the field it gives out where to.</summary>
    private sealed record Way(ISequenceEntityData Sequence, int Field);

    /// <summary>The partition with sequences for each way; the same partition where none goes both.</summary>
    public static DatabasePartitionBase Replace(DatabasePartitionBase p_Partition)
    {
        if (p_Partition.PrimaryInstance is not IPrefabBlueprint s_Prefab)
            return p_Partition;

        var s_Reflected = p_Partition.Instances.OfType<IReflectedSequenceEntityData>().Where(p_S => p_S.Realm != Realm.Realm_Client && MovesOnly(p_Partition, p_S)
            && s_Prefab.PropertyConnections.Where(p_C => ReferenceEquals(PrefabChange.At(p_Partition, p_C.Target), p_S)).All(IsWay)).ToList();
        if (s_Reflected.Count == 0)
            return p_Partition;

        var s_Change = new PrefabChange(p_Partition, s_Prefab, "reflected");
        var s_Ways = s_Reflected.ToDictionary(p_S => (object)p_S, p_S => Play(s_Change, p_S), ReferenceEqualityComparer.Instance);
        Move(s_Change, s_Ways);
        foreach (var s_Sequence in s_Reflected)
            s_Change.Remove(s_Sequence);
        return s_Change.Partition;
    }

    private static bool IsWay(IPropertyConnection p_Connection) => p_Connection.TargetFieldId == PrefabChange.Hash("IsPlayInReverse");

    private static bool MovesOnly(DatabasePartitionBase p_Partition, ISequenceEntityData p_Sequence) => p_Sequence.CustomSequenceTracks.Count == 0 && p_Sequence.PropertyTracks.Count > 0 &&
        p_Sequence.PropertyTracks.All(p_T => p_Partition.FindInstance(((CtrRefBase)p_T).InstanceId) is ITransformPartPropertyTrackData or ITransformPropertyTrackData);

    /// <summary>The sequences that stand in for one, with the events to and from it.</summary>
    private static IReadOnlyList<ISequenceEntityData> Play(PrefabChange p_Change, IReflectedSequenceEntityData p_Sequence)
    {
        ISequenceEntityData Sequence(string p_Way, bool p_Reverse) => p_Change.Add<ISequenceEntityData>(p_Sequence, p_Way, p_New =>
        {
            p_New.Realm = Realm.Realm_Server;
            p_New.PlayInReverse = p_Reverse;
            p_New.SequenceStartTime = p_Sequence.SequenceStartTime;
            p_New.SequenceLength = p_Sequence.SequenceLength;
            p_New.Looping = p_Sequence.Looping;
            p_New.AutoStart = p_Sequence.AutoStart && p_Reverse == p_Sequence.IsPlayInReverse;
            p_New.ClientUpdatePass = p_Sequence.ClientUpdatePass;
            p_New.ServerUpdatePass = p_Sequence.ServerUpdatePass;
            p_New.PropertyTracks = p_Sequence.PropertyTracks.ToList();
            p_New.Events = p_Sequence.Events.ToList();
        });

        var s_Switched = p_Change.Prefab.PropertyConnections.Any(p_C => ReferenceEquals(p_Change.At(p_C.Target), p_Sequence));
        IReadOnlyList<ISequenceEntityData> s_Ways = s_Switched ? [Sequence("forwards", false), Sequence("backwards", true)] : [Sequence("only", p_Sequence.IsPlayInReverse)];
        IDelayEntityData? s_Start = null;
        if (s_Switched)
        {
            s_Start = p_Change.Add<IDelayEntityData>(p_Sequence, "start", p_New =>
            {
                p_New.Realm = Realm.Realm_Server;
                p_New.Delay = c_Wait;
            });
            var s_Which = p_Change.Add<ICompareBoolEntityData>(p_Sequence, "which", p_New =>
            {
                p_New.Realm = Realm.Realm_Server;
                p_New.Bool = p_Sequence.IsPlayInReverse;
            });
            p_Change.ReplaceProperties(p_C => ReferenceEquals(p_Change.At(p_C.Target), p_Sequence) ? [p_Change.Property(p_C.Source, p_C.SourceFieldId, p_Change.To(s_Which), PrefabChange.Hash("Bool"))] : [p_C]);
            p_Change.Tell(s_Start, "Out", s_Which, "In");
            foreach (var s_Way in s_Ways)
                p_Change.Tell(s_Which, s_Way.PlayInReverse ? "OnTrue" : "OnFalse", s_Way, "Start");
        }

        p_Change.ReplaceEvents(p_C => !ReferenceEquals(p_Change.At(p_C.Target), p_Sequence) ? [p_C]
            : s_Start != null && p_C.TargetEvent.Id == PrefabChange.Hash("Start") ? [p_Change.Event(p_C.Source, p_C.SourceEvent.Id, p_Change.To(s_Start), PrefabChange.Hash("In"), p_C.TargetType)]
            : s_Ways.Select(p_W => p_Change.Event(p_C.Source, p_C.SourceEvent.Id, p_Change.To(p_W), p_C.TargetEvent.Id, p_C.TargetType)));
        p_Change.ReplaceEvents(p_C => !ReferenceEquals(p_Change.At(p_C.Source), p_Sequence) ? [p_C]
            : s_Ways.Select(p_W => p_Change.Event(p_Change.To(p_W), p_C.SourceEvent.Id, p_C.Target, p_C.TargetEvent.Id, FromServer(p_C.TargetType))));
        return s_Ways;
    }

    /// <summary>Where an event of a sequence goes that the clients have none of any more.</summary>
    private static EventConnectionTargetType FromServer(EventConnectionTargetType p_Where) => p_Where switch
    {
        EventConnectionTargetType.EventConnectionTargetType_Client => EventConnectionTargetType.EventConnectionTargetType_NetworkedClient,
        EventConnectionTargetType.EventConnectionTargetType_ClientAndServer => EventConnectionTargetType.EventConnectionTargetType_NetworkedClientAndServer,
        _ => p_Where,
    };

    /// <summary>
    /// Has all sequences that move a thing move it. Of several connections to a field only the last counts, so selectors
    /// choose between the sequences: the one that started last, which has said where it begins by then.
    /// </summary>
    private static void Move(PrefabChange p_Change, IReadOnlyDictionary<object, IReadOnlyList<ISequenceEntityData>> p_Ways)
    {
        bool Moves(IPropertyConnection p_C) => p_Change.At(p_C.Source) is { } s_Source && p_Ways.ContainsKey(s_Source);
        var s_Moved = p_Change.Prefab.PropertyConnections.Where(Moves).GroupBy(p_C => (p_C.Target.PartitionGuid, p_C.Target.InstanceId, p_C.TargetFieldId)).Select(p_G => p_G.ToList()).ToList();
        p_Change.ReplaceProperties(p_C => Moves(p_C) ? [] : [p_C]);
        foreach (var s_Connections in s_Moved)
        {
            var s_Target = s_Connections[0].Target;
            var s_Ways = s_Connections.SelectMany(p_C => p_Ways[p_Change.At(p_C.Source)!].Select(p_W => new Way(p_W, p_C.SourceFieldId))).ToList();
            var s_What = $"{s_Target.InstanceId}/{s_Connections[0].TargetFieldId}";
            ILinearTransform s_Rest = p_Change.At(s_Target) is IReferenceObjectData s_Placed ? s_Placed.BlueprintTransform : p_Change.New<ILinearTransform>(p_New =>
            {
                p_New.right = p_Change.New<IVec3>(p_V => p_V.x = 1);
                p_New.up = p_Change.New<IVec3>(p_V => p_V.y = 1);
                p_New.forward = p_Change.New<IVec3>(p_V => p_V.z = 1);
            });

            object s_From = s_Ways[0].Sequence;
            var s_Field = s_Ways[0].Field;
            for (var i = 1; i < s_Ways.Count; i++)
            {
                var s_Last = p_Change.Add<IBoolEntityData>(s_Ways[i].Sequence, $"last/{s_What}", p_New => p_New.Realm = Realm.Realm_Server);
                for (var j = 0; j < i; j++)
                    p_Change.Tell(s_Ways[j].Sequence, "OnStarted", s_Last, "SetFalse");
                p_Change.Tell(s_Ways[i].Sequence, "OnStarted", s_Last, "SetTrue");
                var s_Selector = p_Change.Add<ITransformSelectorEntityData>(s_Ways[i].Sequence, $"selector/{s_What}", p_New => (p_New.Realm, p_New.In1, p_New.In2) = (Realm.Realm_Server, s_Rest, s_Rest));
                p_Change.Lead(s_From, s_Field, s_Selector, "In1");
                p_Change.Lead(s_Ways[i].Sequence, s_Ways[i].Field, s_Selector, "In2");
                p_Change.Lead(s_Last, PrefabChange.Hash("Value"), s_Selector, "Selection");
                (s_From, s_Field) = (s_Selector, PrefabChange.Hash("Out"));
            }

            var s_Synced = p_Change.Add<ISyncedTransformEntityData>(s_Ways[0].Sequence, $"synced/{s_What}", p_New => (p_New.In, p_New.Interpolate) = (s_Rest, true));
            p_Change.Lead(s_From, s_Field, s_Synced, "In");
            p_Change.Prefab.PropertyConnections.Add(p_Change.Property(p_Change.To(s_Synced), PrefabChange.Hash("Out"), s_Target, s_Connections[0].TargetFieldId));
        }
    }
}
