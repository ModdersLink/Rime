using System.Collections.Generic;
using System.Linq;
using Rime.Serialization.Types;
using RimeLib.Frostbite;
using RimeLib.Serialization.Conversion;

namespace RimeLib.Serialization.Frostbite2013_2;

/// <summary>
/// Switches the server tells its clients of, for an engine that has them one at a time only: several in one object, and a
/// cast that hands a switch of the server's to the clients.
/// </summary>
internal static class Switches
{
    /// <summary>The partition with a synced switch for each; the same partition where it has none.</summary>
    public static DatabasePartitionBase Replace(DatabasePartitionBase p_Partition)
    {
        var s_Several = p_Partition.Instances.OfType<ISyncedMultiBoolEntityData>().ToList();
        var s_Casts = p_Partition.Instances.OfType<IPropertyRealmCastData>().Where(p_C => p_C.propType == PropertyType.PropertyType_Bool && p_C.InputRealm == Realm.Realm_Server).ToList();
        if (p_Partition.PrimaryInstance is not IPrefabBlueprint s_Prefab || s_Several.Count + s_Casts.Count == 0)
            return p_Partition;

        var s_Change = new PrefabChange(p_Partition, s_Prefab, "switch");
        foreach (var s_Switches in s_Several)
            Split(s_Change, s_Switches);
        foreach (var s_Cast in s_Casts)
            Hand(s_Change, s_Cast);
        return s_Change.Partition;
    }

    private static void Split(PrefabChange p_Change, ISyncedMultiBoolEntityData p_Switches)
    {
        var (s_Does, s_Says, s_In, s_Out) = (new Dictionary<int, (object, int)>(), new Dictionary<int, (object, int)>(), new Dictionary<int, (object, int)>(), new Dictionary<int, (object, int)>());
        for (var i = 0; i < p_Switches.NumInputs; i++)
        {
            var s_Default = p_Switches.GetType().GetProperty($"DefaultInValue{i}")?.GetValue(p_Switches) is true;
            var s_Switch = p_Change.Add<ISyncedBoolEntityData>(p_Switches, $"{i}", p_New => p_New.In = s_Default);
            foreach (var s_Event in new[] { "SetTrue", "SetFalse", "Toggle" })
                s_Does[PrefabChange.Hash($"{s_Event}{i}")] = (s_Switch, PrefabChange.Hash(s_Event));
            foreach (var s_Event in new[] { "OnTrue", "OnFalse" })
                s_Says[PrefabChange.Hash($"{s_Event}{i}")] = (s_Switch, PrefabChange.Hash(s_Event));
            s_In[PrefabChange.Hash($"In{i}")] = (s_Switch, PrefabChange.Hash("In"));
            s_Out[PrefabChange.Hash($"Out{i}")] = (s_Switch, PrefabChange.Hash("Out"));
        }

        p_Change.ReplaceEvents(p_C => ReferenceEquals(p_Change.At(p_C.Target), p_Switches) && s_Does.TryGetValue(p_C.TargetEvent.Id, out var s_To)
            ? [p_Change.Event(p_C.Source, p_C.SourceEvent.Id, p_Change.To(s_To.Item1), s_To.Item2, p_C.TargetType)] : [p_C]);
        p_Change.ReplaceEvents(p_C => ReferenceEquals(p_Change.At(p_C.Source), p_Switches) && s_Says.TryGetValue(p_C.SourceEvent.Id, out var s_From)
            ? [p_Change.Event(p_Change.To(s_From.Item1), s_From.Item2, p_C.Target, p_C.TargetEvent.Id, p_C.TargetType)] : [p_C]);
        p_Change.ReplaceProperties(p_C => ReferenceEquals(p_Change.At(p_C.Target), p_Switches) && s_In.TryGetValue(p_C.TargetFieldId, out var s_To)
            ? [p_Change.Property(p_C.Source, p_C.SourceFieldId, p_Change.To(s_To.Item1), s_To.Item2)] : [p_C]);
        p_Change.ReplaceProperties(p_C => ReferenceEquals(p_Change.At(p_C.Source), p_Switches) && s_Out.TryGetValue(p_C.SourceFieldId, out var s_From)
            ? [p_Change.Property(p_Change.To(s_From.Item1), s_From.Item2, p_C.Target, p_C.TargetFieldId)] : [p_C]);
        p_Change.Remove(p_Switches);
    }

    private static void Hand(PrefabChange p_Change, IPropertyRealmCastData p_Cast)
    {
        var s_Followed = p_Change.Prefab.PropertyConnections.Where(p_C => ReferenceEquals(p_Change.At(p_C.Target), p_Cast)).Select(p_C => p_Change.At(p_C.Source)).FirstOrDefault();
        var s_Switch = p_Change.Add<ISyncedBoolEntityData>(p_Cast, "synced", p_New => p_New.In = s_Followed switch
        {
            IBoolEntityData s_Bool => s_Bool.DefaultValue,
            ISyncedBoolEntityData s_Bool => s_Bool.In,
            _ => false,
        });
        p_Change.ReplaceProperties(p_C => ReferenceEquals(p_Change.At(p_C.Target), p_Cast) ? [p_Change.Property(p_C.Source, p_C.SourceFieldId, p_Change.To(s_Switch), PrefabChange.Hash("In"))]
            : ReferenceEquals(p_Change.At(p_C.Source), p_Cast) ? [p_Change.Property(p_Change.To(s_Switch), PrefabChange.Hash("Out"), p_C.Target, p_C.TargetFieldId)] : [p_C]);
        p_Change.Remove(p_Cast);
    }
}
