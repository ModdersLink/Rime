using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using fb;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization.Conversion;

namespace RimeLib.Serialization.Frostbite2_0;

/// <summary>
/// Frostbite 2 levels: a level is a PrefabBlueprint whose SubWorldReferenceObjectData include its
/// sub-worlds, and a game mode is a SubWorldData whose setups are linked to the map's objects.
/// </summary>
public partial class LevelComposer : ILevelComposer
{
    public EngineType[] GetSupportedEngines() => new[] { EngineType.Frostbite2_0 };

    private static int EventOf(object p_Connection, string p_End) => (int)Field(Field(p_Connection, p_End)!, "Id")!;

    public IReadOnlyList<LevelEvent> EventsInto(IEngineMounter p_Game, DatabasePartitionBase p_Level, string p_Bundle)
    {
        var s_Events = new List<LevelEvent>();
        // The sub-world an event connection leads to, and the event it gets there.
        (string Bundle, int Event)? Into(DatabasePartitionBase p_Partition, object p_Connection) => Find(p_Game, p_Partition, (CtrRefBase)Field(p_Connection, "Target")!) is { } s_Target
            && s_Target.GetType().Name == nameof(SubWorldReferenceObjectData) ? ((string)Field(s_Target, "BundleName")!, EventOf(p_Connection, "TargetEvent")) : null;

        void Through(LevelEvent p_From, string p_World, int p_Depth)
        {
            if (p_World.Equals(p_Bundle, StringComparison.OrdinalIgnoreCase))
                s_Events.Add(p_From);
            else if (p_Depth < 8 && Parse(p_Game, p_World.ToLowerInvariant()) is { } s_World && InterfaceRef(s_World.PrimaryInstance) is { } s_Interface)
            {
                foreach (var s_Connection in Items(s_World.PrimaryInstance, "EventConnections").Where(p_C => EventOf(p_C, "SourceEvent") == p_From.Into && SameRef((CtrRefBase)Field(p_C, "Source")!, s_Interface)))
                {
                    if (Into(s_World, s_Connection) is { } s_Next)
                        Through(p_From with { Into = s_Next.Event }, s_Next.Bundle, p_Depth + 1);
                }
            }
        }

        foreach (var s_Connection in Items(p_Level.PrimaryInstance, "EventConnections"))
        {
            if (Into(p_Level, s_Connection) is { } s_First)
            {
                var s_Source = (CtrRefBase)Field(s_Connection, "Source")!;
                Through(new LevelEvent(PartitionConversion.InstanceGuid(s_Source.PartitionGuid, s_Source.InstanceId), EventOf(s_Connection, "SourceEvent"), s_First.Event), s_First.Bundle, 0);
            }
        }
        return s_Events.Distinct().ToList();
    }

    public DatabasePartitionBase AddSubWorld(DatabasePartitionBase p_Level, DatabasePartitionBase p_Template, string p_TemplateBundle, string p_Bundle, IReadOnlyList<LevelEvent> p_Events, out string p_Summary)
    {
        if (p_Level.PrimaryInstance is not PrefabBlueprint s_World)
            throw new InvalidDataException($"'{p_Level.Name}' is not a level.");

        var s_Instances = p_Template.Instances.ToDictionary(p_I => PartitionConversion.InstanceGuid(p_Template.PartitionGuid, p_I.InstanceId));
        if (p_Template.Instances.OfType<SubWorldReferenceObjectData>().FirstOrDefault(p_R => p_R.BundleName.Equals(p_TemplateBundle, StringComparison.OrdinalIgnoreCase)) is not { } s_Reference
            || s_Instances.GetValueOrDefault(PartitionConversion.InstanceGuid(p_Template.PartitionGuid, s_Reference.InclusionSettings.InstanceId)) is not SubWorldInclusionSettings s_Inclusion)
        {
            throw new InvalidDataException($"'{p_Template.Name}' includes no sub-world '{p_TemplateBundle}'.");
        }

        GUID NewGuid(string p_Key) => PartitionConversion.Derived(p_Level.PartitionGuid, $"{p_Bundle}/{p_Key}");
        CtrRef<T> Local<T>(DataContainerBase p_Instance) where T : DataContainer => new(p_Level.PartitionGuid, p_Instance.InstanceId);

        var s_Settings = s_Inclusion.Settings.Select(p_S => (SubWorldInclusionSetting)s_Instances[PartitionConversion.InstanceGuid(p_Template.PartitionGuid, p_S.InstanceId)]).ToList();
        for (var i = 0; i < s_Settings.Count; ++i)
            s_Settings[i].InstanceId = new DataContainerId.Guid(NewGuid($"setting/{i}"));
        s_Inclusion.InstanceId = new DataContainerId.Guid(NewGuid("settings"));
        s_Inclusion.Settings = new RefArray<SubWorldInclusionSetting>();
        s_Inclusion.Settings.AddRange(s_Settings.Select(Local<SubWorldInclusionSetting>));

        s_Reference.InstanceId = new DataContainerId.Guid(NewGuid("reference"));
        s_Reference.BundleName = p_Bundle;
        s_Reference.InclusionSettings = Local<SubWorldInclusionSettings>(s_Inclusion);
        s_Reference.IndexInBlueprint = (ushort)s_World.Objects.Count;
        s_World.Objects.Add(Local<GameObjectData>(s_Reference));
        // A level's registry lists each of its sub-worlds.
        p_Level.Instances.OfType<RegistryContainer>().FirstOrDefault()?.ReferenceObjectRegistry.Add(Local<DataContainer>(s_Reference));
        var s_Senders = p_Level.Instances.ToLookup(p_I => PartitionConversion.InstanceGuid(p_Level.PartitionGuid, p_I.InstanceId));
        var s_Sent = p_Events.SelectMany(p_E => s_Senders[p_E.Source].Take(1).Select(p_S => new EventConnection
        {
            Source = Local<DataContainer>(p_S), Target = Local<DataContainer>(s_Reference), SourceEvent = new EventSpec { Id = p_E.Event }, TargetEvent = new EventSpec { Id = p_E.Into },
            TargetType = EventConnectionTargetType.EventConnectionTargetType_Server,
        })).ToList();
        s_World.EventConnections.AddRange(s_Sent);
        if (s_Sent.Count > 0 && s_Reference.IsEventConnectionTarget == (sbyte)Realm.Realm_None)
            s_Reference.IsEventConnectionTarget = (sbyte)Realm.Realm_Server;

        var s_Built = new EbxTypeLibrary().CreatePartition(p_Level.Name, p_Level.PartitionGuid,
            PartitionConversion.InstanceGuid(p_Level.PartitionGuid, s_World.InstanceId),
            p_Level.Instances.Append(s_Reference).Append(s_Inclusion).Concat(s_Settings).ToList());

        p_Summary = string.Join("; ", s_Settings.Select(p_S => string.Join(",", p_S.EnabledOptions))) + (p_Events.Count == 0 ? "" : $"; sent {s_Sent.Count} of the {p_Events.Count} event(s) the source's gets");
        return s_Built;
    }

    public DatabasePartitionBase BuildGameMode(string p_Name, IEngineMounter p_TemplateGame, DatabasePartitionBase p_Template,
        IEngineMounter p_SourceGame, DatabasePartitionBase p_Source, string p_Mode, IReadOnlyList<DatabasePartitionBase> p_Parts,
        IReadOnlyDictionary<int, int> p_Fields, Func<string, string?> p_Text, TextWriter p_Log)
    {
        if (p_Template.PrimaryInstance is not SubWorldData s_TemplateWorld)
            throw new InvalidDataException($"'{p_Template.Name}' is not a sub-world.");

        if (SourceLinks(p_Source, p_Mode) is not { } s_SourceLinks)
            throw new InvalidDataException($"'{p_Source.Name}' references no sub-world in bundle '{p_Mode}'.");

        var s_ModePartition = Parse(p_SourceGame, p_Mode.ToLowerInvariant());
        var s_ModeValues = s_ModePartition != null ? InterfaceValues(s_ModePartition) : new Dictionary<int, string>();
        var s_ModeFrames = s_ModePartition != null ? InterfaceFrames(p_SourceGame, s_ModePartition) : new Dictionary<int, LinearTransform>();

        if (s_ModePartition != null && PlacedSetups(p_SourceGame, s_ModePartition, s_SourceLinks) is { } s_Placed && s_Placed.SelectMany(p_S => p_S.Links.Keys).GroupBy(p_F => p_F).Any(p_G => p_G.Count() > 1))
            return BuildPlaced(p_Name, p_TemplateGame, p_Template, s_TemplateWorld, p_SourceGame, s_ModePartition, s_Placed, s_SourceLinks, s_ModeValues, p_Parts, p_Text, p_Log);

        var s_Fields = new Dictionary<int, int>(p_Fields);
        if (s_ModePartition != null)
        {
            foreach (var (s_Field, s_From) in SetupLinks(s_ModePartition).Where(p_L => s_SourceLinks.ContainsKey(p_L.Value) && !s_SourceLinks.ContainsKey(p_L.Key)))
                s_Fields.TryAdd(s_Field, s_From);
            PairTransforms(s_Fields, p_TemplateGame, p_Template, p_SourceGame, s_ModePartition);
        }
        PairLinks(s_Fields, p_TemplateGame, p_Template, s_TemplateWorld, s_SourceLinks, p_Parts);
        foreach (var (s_Field, s_From) in s_Fields.Where(p_F => !p_Fields.ContainsKey(p_F.Key)))
            p_Log.WriteLine($"FIELD {s_Field} is the source's {s_From}");

        return Build(p_Name, p_TemplateGame, p_Template, s_TemplateWorld, s_SourceLinks, s_ModeValues, s_ModeFrames, p_Parts, s_Fields, p_Log);
    }

    /// <summary>By a setup's link field, the interface field a mode's sub-world passes it on as: the setups' own fields are alike in both games.</summary>
    private static Dictionary<int, int> SetupLinks(DatabasePartitionBase p_Mode)
    {
        var s_Fields = new Dictionary<int, int>();
        if (InterfaceRef(p_Mode.PrimaryInstance) is not { } s_Interface)
            return s_Fields;

        foreach (var s_Link in Items(p_Mode.PrimaryInstance, "LinkConnections"))
        {
            if (Field(s_Link, "Target") is CtrRefBase s_Target && SameRef(s_Target, s_Interface))
                s_Fields.TryAdd((int)Field(s_Link, "SourceFieldId")!, (int)Field(s_Link, "TargetFieldId")!);
        }
        return s_Fields;
    }

    /// <summary>
    /// Pairs a link field of the template's that the source has under no name known with the one left of the source's to
    /// objects of the same type, the one with the most alike number of them.
    /// </summary>
    private static void PairLinks(Dictionary<int, int> p_Fields, IEngineMounter p_TemplateGame, DatabasePartitionBase p_TemplatePartition, SubWorldData p_Template,
        IReadOnlyDictionary<int, List<CtrRefBase>> p_SourceLinks, IReadOnlyList<DatabasePartitionBase> p_Parts)
    {
        var s_Types = p_Parts.SelectMany(p_P => p_P.Instances.Select(p_I => (Key: Key(p_P.PartitionGuid, p_I.InstanceId), p_I.GetType().Name))).ToDictionary(p_O => p_O.Key, p_O => p_O.Name);
        var s_Groups = p_Template.LinkConnections.GroupBy(p_L => p_L.SourceFieldId).ToList();
        var s_Taken = s_Groups.Select(p_G => p_Fields.GetValueOrDefault(p_G.Key, p_G.Key)).ToHashSet();
        foreach (var s_Group in s_Groups.Where(p_G => !p_Fields.ContainsKey(p_G.Key) && !p_SourceLinks.ContainsKey(p_G.Key)))
        {
            if (Find(p_TemplateGame, p_TemplatePartition, s_Group.First().Target) is not { } s_Object)
                continue;

            var s_Alike = p_SourceLinks.Where(p_L => !s_Taken.Contains(p_L.Key) && p_L.Value.TrueForAll(p_T =>
                    s_Types.GetValueOrDefault(Key(p_T.PartitionGuid, new DataContainerId.Guid(PartitionConversion.InstanceGuid(p_T.PartitionGuid, p_T.InstanceId)))) == s_Object.GetType().Name))
                .OrderBy(p_L => System.Math.Abs(p_L.Value.Count - s_Group.Count())).ThenBy(p_L => p_L.Key).Select(p_L => (int?)p_L.Key).FirstOrDefault();
            if (s_Alike is not { } s_From)
                continue;

            p_Fields[s_Group.Key] = s_From;
            s_Taken.Add(s_From);
        }
    }

    /// <summary>Pairs each interface field of the template's that places a camera with the source's that does, in their order.</summary>
    private static void PairTransforms(Dictionary<int, int> p_Fields, IEngineMounter p_TemplateGame, DatabasePartitionBase p_Template, IEngineMounter p_SourceGame, DatabasePartitionBase p_Mode)
    {
        foreach (var (s_Field, s_From) in Cameras(p_TemplateGame, p_Template).Zip(Cameras(p_SourceGame, p_Mode)))
            p_Fields.TryAdd(s_Field, s_From);
    }

    /// <summary>The fields of a sub-world's interface that a setup of it places a camera by.</summary>
    private static List<int> Cameras(IEngineMounter p_Game, DatabasePartitionBase p_SubWorld)
    {
        var s_Fields = new List<int>();
        foreach (var (s_Connection, s_Object) in Fed(p_Game, p_SubWorld))
        {
            if (Field(s_Object, "Blueprint") is not CtrRefBase s_Blueprint || !p_Game.TryGetPartitionByGuid(s_Blueprint.PartitionGuid, out var s_Name, out _) || Parse(p_Game, s_Name) is not { } s_Setup)
                continue;

            var s_Id = (int)Field(s_Connection, "TargetFieldId")!;
            if (Fed(p_Game, s_Setup).Any(p_F => (int)Field(p_F.Connection, "SourceFieldId")! == s_Id && p_F.Object.GetType().Name == nameof(CameraEntityData)))
                s_Fields.Add((int)Field(s_Connection, "SourceFieldId")!);
        }
        return s_Fields;
    }

    /// <summary>What a blueprint's interface feeds, with the connection.</summary>
    private static IEnumerable<(object Connection, DataContainerBase Object)> Fed(IEngineMounter p_Game, DatabasePartitionBase p_Blueprint)
    {
        if (InterfaceRef(p_Blueprint.PrimaryInstance) is not { } s_Interface)
            yield break;

        foreach (var s_Connection in Items(p_Blueprint.PrimaryInstance, "PropertyConnections"))
        {
            if (Field(s_Connection, "Source") is CtrRefBase s_Source && SameRef(s_Source, s_Interface) && Field(s_Connection, "Target") is CtrRefBase s_Target && Find(p_Game, p_Blueprint, s_Target) is { } s_Object)
                yield return (s_Connection, s_Object);
        }
    }

    private static IEnumerable<object> Items(object p_Object, string p_Field) => (Field(p_Object, p_Field) as IEnumerable ?? Array.Empty<object>()).Cast<object>();

    /// <summary>
    /// The template's sub-world holding its setups, each output link of theirs to the linked
    /// objects the source gives that field, and the template interface's values from the source
    /// mode's interface, a transform moved from the frame of the object the source feeds it to
    /// into that of the setup the template feeds it to.
    /// </summary>
    private static DatabasePartitionBase Build(string p_Name, IEngineMounter p_TemplateGame, DatabasePartitionBase p_TemplatePartition, SubWorldData p_Template,
        Dictionary<int, List<CtrRefBase>> p_SourceLinks, Dictionary<int, string> p_ModeValues, Dictionary<int, LinearTransform> p_ModeFrames, IReadOnlyList<DatabasePartitionBase> p_Parts,
        IReadOnlyDictionary<int, int> p_Fields, TextWriter p_Writer)
    {
        var s_PartitionGuid = PartitionConversion.Derived(p_TemplatePartition.PartitionGuid, p_Name);
        GUID NewGuid(string p_Key) => PartitionConversion.Derived(s_PartitionGuid, p_Key);
        CtrRef<T> Local<T>(DataContainerBase p_Instance) where T : DataContainer => new(s_PartitionGuid, p_Instance.InstanceId);
        int SourceField(int p_Field) => p_Fields.GetValueOrDefault(p_Field, p_Field);

        // The setups: what the template's sub-world links from and feeds, other than its interface.
        var s_Descriptor = (CtrRefBase)p_Template.Descriptor;
        var s_SetupRefs = p_Template.LinkConnections.Select(p_L => (CtrRefBase)p_L.Source)
            .Concat(p_Template.PropertyConnections.Select(p_C => (CtrRefBase)p_C.Target))
            .Where(p_R => !SameRef(p_R, s_Descriptor))
            .DistinctBy(Key)
            .ToList();

        var s_Setups = new Dictionary<string, ReferenceObjectData>();
        foreach (var s_Ref in s_SetupRefs)
        {
            if (Find(p_TemplateGame, p_TemplatePartition, s_Ref) is not ReferenceObjectData s_Setup)
                continue;
            s_Setup.InstanceId = new DataContainerId.Guid(NewGuid($"setup/{Key(s_Ref)}"));
            s_Setups[Key(s_Ref)] = s_Setup;
        }

        // Every converted object the source links, by its converted reference.
        var s_PartObjects = p_Parts.SelectMany(p_P => p_P.Instances.Select(p_I => (Key: Key(p_P.PartitionGuid, p_I.InstanceId), Instance: p_I)))
            .ToDictionary(p_O => p_O.Key, p_O => p_O.Instance);

        var s_Links = new List<LinkConnection>();
        var s_Linked = new List<DataContainerBase>();
        foreach (var s_Group in p_Template.LinkConnections.GroupBy(p_L => (Source: Key(p_L.Source), p_L.SourceFieldId, p_L.TargetFieldId)))
        {
            if (!s_Setups.TryGetValue(s_Group.Key.Source, out var s_Setup))
                continue;

            var s_Targets = p_SourceLinks.GetValueOrDefault(SourceField(s_Group.Key.SourceFieldId)) ?? [];
            var s_Found = s_Targets.Select(p_T => s_PartObjects.GetValueOrDefault(Key(p_T.PartitionGuid, new DataContainerId.Guid(PartitionConversion.InstanceGuid(p_T.PartitionGuid, p_T.InstanceId)))))
                .OfType<DataContainerBase>().ToList();
            p_Writer.WriteLine($"LINK {s_Group.Key.SourceFieldId}: {s_Found.Count} of the source's {s_Targets.Count} objects (the template links {s_Group.Count()})");

            foreach (var s_Target in s_Found)
            {
                s_Links.Add(new LinkConnection
                {
                    Source = Local<DataContainer>(s_Setup),
                    Target = new CtrRef<DataContainer>(Part(p_Parts, s_Target).PartitionGuid, s_Target.InstanceId),
                    SourceFieldId = s_Group.Key.SourceFieldId,
                    TargetFieldId = s_Group.Key.TargetFieldId,
                });
                s_Linked.Add(s_Target);
            }
        }

        // The interface: the source mode's value for each field, or a spawn spread from the
        // others for a transform it has none for (a team's fallback spawn).
        var s_TemplateDescriptor = (InterfaceDescriptorData)Find(p_TemplateGame, p_TemplatePartition, s_Descriptor)!;
        s_TemplateDescriptor.InstanceId = new DataContainerId.Guid(NewGuid("interface"));
        var s_Spawns = new Queue<LinearTransform>(Spread(s_Linked.OfType<AlternateSpawnEntityData>().Select(p_S => p_S.Transform).ToList()));
        LinearTransform TemplateFrame(int p_Field) => p_Template.PropertyConnections
            .Where(p_C => SameRef(p_C.Source, s_Descriptor) && p_C.SourceFieldId == p_Field)
            .Select(p_C => s_Setups.GetValueOrDefault(Key(p_C.Target))?.BlueprintTransform)
            .FirstOrDefault(p_T => p_T != null) ?? Identity();
        // A field pair may name the interface field or the setup field it feeds.
        int InterfaceSource(int p_Field) => p_Fields.TryGetValue(p_Field, out var s_Mapped) ? s_Mapped
            : p_Template.PropertyConnections
                .Where(p_C => SameRef(p_C.Source, s_Descriptor) && p_C.SourceFieldId == p_Field && p_Fields.ContainsKey(p_C.TargetFieldId))
                .Select(p_C => (int?)p_Fields[p_C.TargetFieldId]).FirstOrDefault() ?? p_Field;
        foreach (var s_Field in s_TemplateDescriptor.Fields)
        {
            var s_Source = InterfaceSource(s_Field.Id);
            if (p_ModeValues.TryGetValue(s_Source, out var s_Value))
                s_Field.Value = TryParseTransform(s_Value, out var s_Transform)
                    ? Format(ToLocal(ToWorld(s_Transform, p_ModeFrames.GetValueOrDefault(s_Source) ?? Identity()), TemplateFrame(s_Field.Id)))
                    : s_Value;
            else if (s_Field.Value.StartsWith("LinearTransform", StringComparison.Ordinal) && s_Spawns.TryDequeue(out var s_Spawn))
                s_Field.Value = Format(ToLocal(s_Spawn, TemplateFrame(s_Field.Id)));
            else
            {
                p_Writer.WriteLine($"FIELD {s_Field.Id} keeps the template's value '{s_Field.Value}'");
                continue;
            }
            p_Writer.WriteLine($"FIELD {s_Field.Id}: '{s_Field.Value}'");
        }

        return Assemble(p_Name, p_TemplateGame, p_TemplatePartition, p_Template, s_TemplateDescriptor, s_Setups, s_Links, s_Linked, p_Parts);
    }

    /// <summary>A mode's sub-world of setups and links, with the template's connections among those setups.</summary>
    /// <param name="p_Descriptor">The template's interface, already under its new id.</param>
    /// <param name="p_Setups">By the template's reference to each.</param>
    private static DatabasePartitionBase Assemble(string p_Name, IEngineMounter p_TemplateGame, DatabasePartitionBase p_TemplatePartition, SubWorldData p_Template,
        InterfaceDescriptorData p_Descriptor, Dictionary<string, ReferenceObjectData> p_Setups, List<LinkConnection> p_Links, List<DataContainerBase> p_Linked, IReadOnlyList<DatabasePartitionBase> p_Parts)
    {
        var s_PartitionGuid = PartitionConversion.Derived(p_TemplatePartition.PartitionGuid, p_Name);
        GUID NewGuid(string p_Key) => PartitionConversion.Derived(s_PartitionGuid, p_Key);
        CtrRef<T> Local<T>(DataContainerBase p_Instance) where T : DataContainer => new(s_PartitionGuid, p_Instance.InstanceId);
        var s_Descriptor = (CtrRefBase)p_Template.Descriptor;

        CtrRef<DataContainer>? Retarget(CtrRefBase p_Ref) =>
            SameRef(p_Ref, s_Descriptor) ? Local<DataContainer>(p_Descriptor)
            : p_Setups.TryGetValue(Key(p_Ref), out var s_Setup) ? Local<DataContainer>(s_Setup)
            : null;

        var s_Properties = p_Template.PropertyConnections
            .Select(p_C => (Source: Retarget(p_C.Source), Target: Retarget(p_C.Target), p_C.SourceFieldId, p_C.TargetFieldId))
            .Where(p_C => p_C.Source != null && p_C.Target != null)
            .Select(p_C => new PropertyConnection { Source = p_C.Source!, Target = p_C.Target!, SourceFieldId = p_C.SourceFieldId, TargetFieldId = p_C.TargetFieldId })
            .ToList();
        var s_Events = p_Template.EventConnections
            .Select(p_C => (Connection: p_C, Source: Retarget(p_C.Source), Target: Retarget(p_C.Target)))
            .Where(p_C => p_C.Source != null && p_C.Target != null)
            .Select(p_C => { p_C.Connection.Source = p_C.Source!; p_C.Connection.Target = p_C.Target!; return p_C.Connection; })
            .ToList();

        // A world part reference per partition of linked objects, so the sub-world creates them.
        var s_PartReference = p_Template.Objects.First(p_O => Find(p_TemplateGame, p_TemplatePartition, p_O) is WorldPartReferenceObjectData);
        var s_PartReferences = p_Linked.Select(p_O => Part(p_Parts, p_O)).Distinct().Select(p_P =>
        {
            var s_Reference = (WorldPartReferenceObjectData)Find(p_TemplateGame, Parse(p_TemplateGame, p_TemplatePartition.Name)!, s_PartReference)!;
            s_Reference.InstanceId = new DataContainerId.Guid(NewGuid($"part/{p_P.Name}"));
            s_Reference.Blueprint = new CtrRef<Blueprint>(p_P.PartitionGuid, p_P.PrimaryInstance.InstanceId);
            return s_Reference;
        }).ToList();

        var s_Objects = s_PartReferences.Cast<ReferenceObjectData>().Concat(p_Setups.Values).ToList();
        for (var i = 0; i < s_Objects.Count; ++i)
            s_Objects[i].IndexInBlueprint = (ushort)i;

        p_Template.Name = p_Name;
        p_Template.InstanceId = new DataContainerId.Guid(NewGuid("world"));
        p_Template.Descriptor = Local<InterfaceDescriptorData>(p_Descriptor);
        p_Template.Objects = new RefArray<GameObjectData>();
        p_Template.Objects.AddRange(s_Objects.Select(Local<GameObjectData>));
        p_Template.LinkConnections = p_Links;
        p_Template.PropertyConnections = s_Properties;
        p_Template.EventConnections = s_Events;
        p_Template.RegistryContainer = new CtrRef<RegistryContainer>();

        var s_Instances = new List<DataContainerBase> { p_Template, p_Descriptor };
        s_Instances.AddRange(s_Objects);
        return new EbxTypeLibrary()
            .CreatePartition(p_Name.ToLowerInvariant(), s_PartitionGuid, NewGuid("world"), s_Instances);
    }

    /// <summary>A setup a source mode places on the map, a flag or a base, with the objects it links by field.</summary>
    private sealed record Placed(DataContainerBase Setup, Dictionary<int, List<CtrRefBase>> Links, string Blueprint)
    {
        public LinearTransform Frame => Transform(Field(Setup, "BlueprintTransform")!);
    }

    /// <summary>The setups a source mode's sub-world links from; what they link through its interface is the outer sub-world's.</summary>
    private static List<Placed> PlacedSetups(IEngineMounter p_Game, DatabasePartitionBase p_Mode, IReadOnlyDictionary<int, List<CtrRefBase>> p_Outer)
    {
        var s_Interface = InterfaceRef(p_Mode.PrimaryInstance);
        var s_Placed = new List<Placed>();
        foreach (var s_Group in Items(p_Mode.PrimaryInstance, "LinkConnections").GroupBy(p_L => Key(Normalized((CtrRefBase)Field(p_L, "Source")!))))
        {
            if (Find(p_Game, p_Mode, (CtrRefBase)Field(s_Group.First(), "Source")!) is not { } s_Setup || s_Setup.GetType().Name != nameof(ReferenceObjectData)
                || Field(s_Setup, "Blueprint") is not CtrRefBase s_Blueprint || !p_Game.TryGetPartitionByGuid(s_Blueprint.PartitionGuid, out var s_Name, out _))
                continue;

            var s_Links = s_Group.GroupBy(p_L => (int)Field(p_L, "SourceFieldId")!).ToDictionary(p_G => p_G.Key, p_G => p_G.SelectMany(p_L =>
            {
                var s_Target = (CtrRefBase)Field(p_L, "Target")!;
                return s_Interface != null && SameRef(s_Target, s_Interface) ? p_Outer.GetValueOrDefault((int)Field(p_L, "TargetFieldId")!) ?? [] : [s_Target];
            }).ToList());
            s_Placed.Add(new Placed(s_Setup, s_Links, s_Name.ToLowerInvariant()));
        }
        return s_Placed;
    }

    /// <summary>
    /// A mode of flags and bases: each the template places takes the place, the objects, the name and the cameras of one of
    /// the source's, the first flag of the first and so on, and one too many goes. The rest of the template's setups (tickets,
    /// teams, voices) stay as they are.
    /// </summary>
    private static DatabasePartitionBase BuildPlaced(string p_Name, IEngineMounter p_TemplateGame, DatabasePartitionBase p_TemplatePartition, SubWorldData p_Template,
        IEngineMounter p_SourceGame, DatabasePartitionBase p_Mode, List<Placed> p_Placed, IReadOnlyDictionary<int, List<CtrRefBase>> p_Outer, Dictionary<int, string> p_ModeValues,
        IReadOnlyList<DatabasePartitionBase> p_Parts, Func<string, string?> p_Text, TextWriter p_Log)
    {
        var s_PartitionGuid = PartitionConversion.Derived(p_TemplatePartition.PartitionGuid, p_Name);
        GUID NewGuid(string p_Key) => PartitionConversion.Derived(s_PartitionGuid, p_Key);
        var s_Descriptor = (CtrRefBase)p_Template.Descriptor;
        var s_Interface = (InterfaceDescriptorData)Find(p_TemplateGame, p_TemplatePartition, s_Descriptor)!;

        // What the template's own layers hold: the game's prefabs among it are its setups, all else is its map.
        var s_Objects = new Dictionary<string, DataContainerBase>();
        var s_Setups = new Dictionary<string, ReferenceObjectData>();
        var s_Blueprints = new Dictionary<string, DatabasePartitionBase>();
        var s_Folder = p_TemplatePartition.Name[..(p_TemplatePartition.Name.LastIndexOf('/') + 1)];
        foreach (var s_Part in p_TemplatePartition.Instances.OfType<WorldPartReferenceObjectData>().Where(p_R => !p_R.Blueprint.IsNull()))
        {
            if (!p_TemplateGame.TryGetPartitionByGuid(s_Part.Blueprint.PartitionGuid, out var s_PartName, out _) || Parse(p_TemplateGame, s_PartName) is not { } s_Layer)
                continue;

            foreach (var s_Instance in s_Layer.Instances)
            {
                var s_Key = Key(s_Layer.PartitionGuid, s_Instance.InstanceId);
                s_Objects[s_Key] = s_Instance;
                if (s_Instance is ReferenceObjectData s_Setup and not SpawnReferenceObjectData && !s_Setup.Blueprint.IsNull()
                    && p_TemplateGame.TryGetPartitionByGuid(s_Setup.Blueprint.PartitionGuid, out var s_Of, out _) && !s_Of.StartsWith(s_Folder, StringComparison.OrdinalIgnoreCase)
                    && Parse(p_TemplateGame, s_Of) is { PrimaryInstance: PrefabBlueprint } s_Blueprint)
                    (s_Setups[s_Key], s_Blueprints[s_Key]) = (s_Setup, s_Blueprint);
            }
        }

        var s_TemplateLinks = p_Template.LinkConnections.Where(p_L => s_Setups.ContainsKey(Key(p_L.Source))).ToLookup(p_L => Key(p_L.Source));
        var s_Pairs = Pair(p_Template, s_Setups, s_Blueprints, s_TemplateLinks, p_SourceGame, p_Placed, p_Log);
        // Each a source setup's kind but without one.
        var s_Kinds = p_Placed.SelectMany(p_P => p_P.Links.Keys).GroupBy(p_F => p_F).Where(p_G => p_G.Count() > 1).Select(p_G => p_G.Key).ToHashSet();
        foreach (var s_Key in s_Setups.Keys.Where(p_K => !s_Pairs.ContainsKey(p_K) && s_TemplateLinks[p_K].Any(p_L => s_Kinds.Contains(p_L.SourceFieldId))).ToList())
            s_Setups.Remove(s_Key);

        var s_PartObjects = p_Parts.SelectMany(p_P => p_P.Instances.Select(p_I => (Key: Key(p_P.PartitionGuid, p_I.InstanceId), Instance: p_I))).ToDictionary(p_O => p_O.Key, p_O => p_O.Instance);
        List<DataContainerBase> Converted(IEnumerable<CtrRefBase>? p_Refs) => (p_Refs ?? []).Select(p_R => s_PartObjects.GetValueOrDefault(Key(Normalized(p_R)))).OfType<DataContainerBase>().ToList();

        // The areas the mode has for each team, which no flag links: each keeps the other's base out.
        var s_Areas = new Dictionary<(string, int), List<DataContainerBase>>();
        var s_Bases = s_Pairs.Where(p_P => TeamOf(p_SourceGame, p_P.Value.Blueprint).Length > 0).ToList();
        if (s_Bases.Count == 2)
        {
            var s_Linked = p_Placed.SelectMany(p_P => p_P.Links.Values.SelectMany(p_L => p_L)).Select(p_R => Key(Normalized(p_R))).ToHashSet();
            var s_Shapes = Converted(p_Outer.Values.SelectMany(p_T => p_T).Where(p_T => !s_Linked.Contains(Key(Normalized(p_T))))).OfType<VolumeVectorShapeData>().Distinct().ToList();
            foreach (var s_Link in s_Setups.Keys.Where(p_K => !s_Pairs.ContainsKey(p_K)).SelectMany(p_K => s_TemplateLinks[p_K]))
            {
                if (s_Objects.GetValueOrDefault(Key(s_Link.Target)) is not VolumeVectorShapeData s_Shape)
                    continue;

                var s_Excluded = s_Bases.Where(p_B => !Holds(s_Shape, s_Setups[p_B.Key].BlueprintTransform.trans)).ToList();
                if (s_Excluded.Count == 1 && s_Shapes.Find(p_S => !Holds(p_S, s_Excluded[0].Value.Frame.trans)) is { } s_Same)
                    s_Areas[(Key(s_Link.Source), s_Link.SourceFieldId)] = [s_Same];
            }
        }

        var s_Links = new List<LinkConnection>();
        var s_AllLinked = new List<DataContainerBase>();
        var s_NewIds = s_Setups.ToDictionary(p_S => p_S.Key, p_S => new DataContainerId.Guid(NewGuid($"setup/{p_S.Key}")));
        foreach (var s_Key in s_Setups.Keys)
        {
            foreach (var s_Group in s_TemplateLinks[s_Key].GroupBy(p_L => (p_L.SourceFieldId, p_L.TargetFieldId)))
            {
                var s_Targets = s_Pairs.TryGetValue(s_Key, out var s_Source) ? Converted(s_Source.Links.GetValueOrDefault(s_Group.Key.SourceFieldId))
                    : s_Areas.GetValueOrDefault((s_Key, s_Group.Key.SourceFieldId)) ?? [];
                p_Log.WriteLine($"LINK {s_Blueprints[s_Key].Name} {s_Group.Key.SourceFieldId}: {s_Targets.Count} of the source's {s_Source?.Links.GetValueOrDefault(s_Group.Key.SourceFieldId)?.Count ?? s_Targets.Count} objects (the template links {s_Group.Count()})");
                s_Links.AddRange(s_Targets.Select(p_T => new LinkConnection
                {
                    Source = new CtrRef<DataContainer>(s_PartitionGuid, s_NewIds[s_Key]),
                    Target = new CtrRef<DataContainer>(Part(p_Parts, p_T).PartitionGuid, p_T.InstanceId),
                    SourceFieldId = s_Group.Key.SourceFieldId,
                    TargetFieldId = s_Group.Key.TargetFieldId,
                }));
                s_AllLinked.AddRange(s_Targets);
            }
        }

        foreach (var s_Field in s_Interface.Fields)
        {
            var s_Fed = p_Template.PropertyConnections.Where(p_C => SameRef(p_C.Source, s_Descriptor) && p_C.SourceFieldId == s_Field.Id && s_Setups.ContainsKey(Key(p_C.Target))).ToList();
            if (s_Fed.Count == 0)
                continue;

            var (s_To, s_Id) = (Key(s_Fed[0].Target), s_Fed[0].TargetFieldId);
            var s_Source = s_Pairs.GetValueOrDefault(s_To);
            if (s_Field.Value.StartsWith("LinearTransform", StringComparison.Ordinal))
            {
                // The cameras a player looks through who is to spawn there, one a team; anything else is moved for the template's map.
                var s_Cameras = Fed(p_TemplateGame, s_Blueprints[s_To]).Where(p_F => p_F.Object is CameraEntityData).Select(p_F => (int)Field(p_F.Connection, "SourceFieldId")!).Distinct().ToList();
                var s_Placed = s_Source == null ? [] : CamerasOf(p_SourceGame, p_Mode, s_Source.Setup);
                var s_At = p_Template.PropertyConnections.Where(p_C => SameRef(p_C.Source, s_Descriptor) && Key(p_C.Target) == s_To && s_Cameras.Contains(p_C.TargetFieldId)).Select(p_C => p_C.TargetFieldId).Order().ToList().IndexOf(s_Id);
                if (s_Source != null)
                    s_Field.Value = Format(s_At >= 0 && s_Placed.Count > 0 ? ToLocal(s_Placed[s_At % s_Placed.Count], s_Source.Frame) : Identity());
            }
            else if (s_Source != null && Items(p_Mode.PrimaryInstance, "PropertyConnections").FirstOrDefault(p_C => (int)Field(p_C, "TargetFieldId")! == s_Id
                && Key(Normalized((CtrRefBase)Field(p_C, "Target")!)) == Key(Normalized(RefTo(p_SourceGame, p_Mode, s_Source.Setup)))
                && InterfaceRef(p_Mode.PrimaryInstance) is { } s_Ours && SameRef((CtrRefBase)Field(p_C, "Source")!, s_Ours)) is { } s_Same
                && p_ModeValues.TryGetValue((int)Field(s_Same, "SourceFieldId")!, out var s_Value))
                s_Field.Value = Spelled(s_Value, p_Text);
            p_Log.WriteLine($"FIELD {s_Field.Id}: '{s_Field.Value}'");
        }

        // What the source gives its setups that these take as well but the template gives none of, as the radius of a flag without an area.
        foreach (var s_Key in s_Pairs.Keys)
        {
            var (s_Source, s_Takes) = (Key(Normalized(RefTo(p_SourceGame, p_Mode, s_Pairs[s_Key].Setup))), s_Blueprints[s_Key].Instances.OfType<InterfaceDescriptorData>().SelectMany(p_I => p_I.Fields).ToList());
            foreach (var s_Given in Items(p_Mode.PrimaryInstance, "PropertyConnections").Where(p_C => Key(Normalized((CtrRefBase)Field(p_C, "Target")!)) == s_Source
                         && InterfaceRef(p_Mode.PrimaryInstance) is { } s_Ours && SameRef((CtrRefBase)Field(p_C, "Source")!, s_Ours)))
            {
                var (s_From, s_To) = ((int)Field(s_Given, "SourceFieldId")!, (int)Field(s_Given, "TargetFieldId")!);
                if (s_Takes.Find(p_F => p_F.Id == s_To) is not { } s_Taken || !p_ModeValues.TryGetValue(s_From, out var s_Value)
                    || p_Template.PropertyConnections.Exists(p_C => Key(p_C.Target) == s_Key && p_C.TargetFieldId == s_To))
                    continue;

                if (!s_Interface.Fields.Exists(p_F => p_F.Id == s_From))
                    s_Interface.Fields.Add(new DataField { Id = s_From, Value = Spelled(s_Value, p_Text), AccessType = s_Taken.AccessType });
                p_Template.PropertyConnections.Add(new PropertyConnection
                {
                    Source = new CtrRef<DataContainer>(s_Descriptor.PartitionGuid, s_Descriptor.InstanceId), Target = p_Template.LinkConnections.First(p_L => Key(p_L.Source) == s_Key).Source,
                    SourceFieldId = s_From, TargetFieldId = s_To,
                });
                p_Log.WriteLine($"FIELD {s_From}: '{s_Value}' for {s_To} of {s_Pairs[s_Key].Blueprint}");
            }
        }

        foreach (var (s_Key, s_Setup) in s_Setups)
        {
            s_Setup.InstanceId = s_NewIds[s_Key];
            if (s_Pairs.TryGetValue(s_Key, out var s_Source))
                s_Setup.BlueprintTransform = s_Source.Frame;
        }
        s_Interface.InstanceId = new DataContainerId.Guid(NewGuid("interface"));
        return Assemble(p_Name, p_TemplateGame, p_TemplatePartition, p_Template, s_Interface, s_Setups, s_Links, s_AllLinked, p_Parts);
    }

    /// <summary>
    /// The source's setup for each of the template's: those that link by the same fields, in the order of their team or letter.
    /// </summary>
    private static Dictionary<string, Placed> Pair(SubWorldData p_Template, Dictionary<string, ReferenceObjectData> p_Setups, Dictionary<string, DatabasePartitionBase> p_Blueprints,
        ILookup<string, LinkConnection> p_Links, IEngineMounter p_SourceGame, List<Placed> p_Placed, TextWriter p_Log)
    {
        // The template's have theirs from the mode's own setup: a team, and the texts of a flag's letter.
        string Given(string p_Key) => string.Join("|", p_Template.PropertyConnections.Where(p_C => Key(p_C.Target) == p_Key && p_Setups.ContainsKey(Key(p_C.Source)))
            .OrderBy(p_C => p_C.TargetFieldId).Select(p_C => Constant(p_Blueprints[Key(p_C.Source)], p_C.SourceFieldId)));

        var s_Pairs = new Dictionary<string, Placed>();
        foreach (var s_Field in p_Placed.SelectMany(p_P => p_P.Links.Keys).GroupBy(p_F => p_F).Where(p_G => p_G.Count() > 1)
                     // By what all of a kind have: a flag may be without an area of its own.
                     .OrderByDescending(p_G => p_G.Count()).ThenBy(p_G => p_G.Key).Select(p_G => p_G.Key))
        {
            var s_Theirs = p_Setups.Keys.Where(p_K => !s_Pairs.ContainsKey(p_K) && p_Links[p_K].Any(p_L => p_L.SourceFieldId == s_Field)).OrderBy(Given, StringComparer.Ordinal);
            var s_Ours = p_Placed.Where(p_P => !s_Pairs.ContainsValue(p_P) && p_P.Links.ContainsKey(s_Field)).OrderBy(p_P => TeamOf(p_SourceGame, p_P.Blueprint), StringComparer.Ordinal).ThenBy(p_P => p_P.Blueprint, StringComparer.Ordinal);
            foreach (var (s_Their, s_Our) in s_Theirs.Zip(s_Ours))
            {
                s_Pairs[s_Their] = s_Our;
                p_Log.WriteLine($"SETUP {p_Blueprints[s_Their].Name} ({Given(s_Their)}) is the source's {s_Our.Blueprint}");
            }
        }
        return s_Pairs;
    }

    /// <summary>The value a blueprint's interface gives out by a field when it only passes a constant on.</summary>
    private static string Constant(DatabasePartitionBase p_Blueprint, int p_Field)
    {
        if (InterfaceRef(p_Blueprint.PrimaryInstance) is not { } s_Interface)
            return "";

        var s_From = Items(p_Blueprint.PrimaryInstance, "PropertyConnections").FirstOrDefault(p_C => (int)Field(p_C, "TargetFieldId")! == p_Field
            && SameRef((CtrRefBase)Field(p_C, "Source")!, s_Interface) && SameRef((CtrRefBase)Field(p_C, "Target")!, s_Interface));
        return s_From == null ? "" : InterfaceValues(p_Blueprint).GetValueOrDefault((int)Field(s_From, "SourceFieldId")!) ?? "";
    }

    /// <summary>The team a base's blueprint gives it to; empty for a flag, which has none.</summary>
    private static string TeamOf(IEngineMounter p_Game, string p_Blueprint) =>
        Parse(p_Game, p_Blueprint)?.Instances.Select(p_I => Field(p_I, "InitialOwnerTeam")?.ToString()).FirstOrDefault(p_T => p_T != null) ?? "";

    /// <summary>Where the cameras are a source mode has for one of its setups: those that report to it.</summary>
    private static List<LinearTransform> CamerasOf(IEngineMounter p_Game, DatabasePartitionBase p_Mode, DataContainerBase p_Setup)
    {
        var s_Setup = Key(Normalized(RefTo(p_Game, p_Mode, p_Setup)));
        return Items(p_Mode.PrimaryInstance, "EventConnections").Where(p_C => Key(Normalized((CtrRefBase)Field(p_C, "Target")!)) == s_Setup)
            .Select(p_C => Find(p_Game, p_Mode, (CtrRefBase)Field(p_C, "Source")!)).OfType<DataContainerBase>()
            .Where(p_O => p_O.GetType().Name == nameof(CameraEntityData)).Select(p_O => Transform(Field(p_O, "Transform")!)).ToList();
    }

    /// <summary>The mode's reference to one of the setups it links from.</summary>
    private static CtrRefBase RefTo(IEngineMounter p_Game, DatabasePartitionBase p_Mode, DataContainerBase p_Setup) =>
        Items(p_Mode.PrimaryInstance, "LinkConnections").Select(p_L => (CtrRefBase)Field(p_L, "Source")!)
            .First(p_R => PartitionConversion.InstanceGuid(p_R.PartitionGuid, p_R.InstanceId) == PartitionConversion.InstanceGuid(p_R.PartitionGuid, p_Setup.InstanceId));

    /// <summary>Whether a point is inside a shape, seen from above.</summary>
    internal static bool Holds(VectorShapeData p_Shape, Vec3 p_Point)
    {
        var (s_Inside, s_Points) = (false, p_Shape.Points);
        for (int i = 0, j = s_Points.Count - 1; i < s_Points.Count; j = i++)
        {
            if (s_Points[i].z > p_Point.z != s_Points[j].z > p_Point.z
                && p_Point.x < (s_Points[j].x - s_Points[i].x) * (p_Point.z - s_Points[i].z) / (s_Points[j].z - s_Points[i].z) + s_Points[i].x)
                s_Inside = !s_Inside;
        }
        return s_Inside;
    }

    /// <summary>
    /// The text for a text's id, as this game has no such text and would show the id. Without one the id is spelled out
    /// but for its kind and the level: ID_CAP_MESS_HALL is MESS HALL, ID_CAP_XP4_YARD_MESS_HALL as well.
    /// </summary>
    internal static string Spelled(string p_Value, Func<string, string?> p_Text) => Regex.Replace(p_Value, "^CString \"(ID_[A-Z0-9]+_(?:(?:MP|XP[0-9])_[A-Z0-9]+_)?([A-Z0-9_]+))\"$",
        p_M => $"CString \"{p_Text(p_M.Groups[1].Value) ?? p_M.Groups[2].Value.Replace('_', ' ')}\"");

    /// <summary>By field id, the objects the source sub-world links its reference to the mode's sub-world to.</summary>
    private static Dictionary<int, List<CtrRefBase>>? SourceLinks(DatabasePartitionBase p_Source, string p_Mode)
    {
        var s_Mode = p_Source.Instances.FirstOrDefault(p_I => Field(p_I, "BundleName") is string s_Bundle && s_Bundle.Equals(p_Mode, StringComparison.OrdinalIgnoreCase));
        if (s_Mode == null)
            return null;

        var s_ModeKey = Key(p_Source.PartitionGuid, s_Mode.InstanceId);
        return (Field(p_Source.PrimaryInstance, "LinkConnections") as IEnumerable ?? Array.Empty<object>()).Cast<object>()
            .Where(p_L => Field(p_L, "Source") is CtrRefBase s_Ref && Key(Normalized(s_Ref)) == s_ModeKey)
            .GroupBy(p_L => (int)Field(p_L, "SourceFieldId")!)
            .ToDictionary(p_G => p_G.Key, p_G => p_G.Select(p_L => (CtrRefBase)Field(p_L, "Target")!).ToList());
    }

    /// <summary>
    /// The mode's sub-world with what the source links its interface to. Where the source has the flags or the bases itself,
    /// for all its modes, it is the source joined with that sub-world instead.
    /// </summary>
    private static (DatabasePartitionBase Mode, Dictionary<int, List<CtrRefBase>> Outer)? SourceMode(IEngineMounter p_Game, DatabasePartitionBase p_Source, string p_Mode)
    {
        if (Parse(p_Game, p_Mode.ToLowerInvariant()) is not { } s_Mode || SourceLinks(p_Source, p_Mode) is not { } s_Outer)
            return null;
        var s_Teams = PlacedSetups(p_Game, s_Mode, s_Outer).Where(p_P => p_P.Links.Count > 0).Select(p_P => TeamOf(p_Game, p_P.Blueprint).Length > 0).Distinct().Count();
        if (s_Teams == 2 || Parse(p_Game, p_Source.Name) is not { } s_Joined)
        {
            GiveValues(p_Source, p_Mode, s_Mode);
            return (s_Mode, s_Outer);
        }

        var s_Worlds = s_Joined.Instances.Where(p_I => Field(p_I, "BundleName") is string { Length: > 0 })
            .ToDictionary(p_I => Key(s_Joined.PartitionGuid, p_I.InstanceId), p_I => ((string)Field(p_I, "BundleName")!).Equals(p_Mode, StringComparison.OrdinalIgnoreCase));
        foreach (var s_Kind in new[] { "LinkConnections", "PropertyConnections", "EventConnections" })
        {
            var s_Connections = (IList)Field(s_Joined.PrimaryInstance, s_Kind)!;
            var s_Join = Join(Connections(s_Joined.PrimaryInstance, s_Kind), Connections(s_Mode.PrimaryInstance, s_Kind), InterfaceRef(s_Mode.PrimaryInstance), s_Worlds).ToList();
            s_Connections.Clear();
            s_Join.ForEach(p_C => s_Connections.Add(p_C));
        }

        var s_Objects = (IList)Field(s_Joined.PrimaryInstance, "Objects")!;
        foreach (var s_Object in Items(s_Mode.PrimaryInstance, "Objects").ToList())
            s_Objects.Add(s_Object);

        // What it has from the world around it, which is beside it.
        var s_Folder = p_Source.Name[..(p_Source.Name.LastIndexOf('/') + 1)];
        var s_Around = p_Game.GetPartitions().Keys.Where(p_N => p_N.StartsWith(s_Folder, StringComparison.OrdinalIgnoreCase) && p_N.IndexOf('/', s_Folder.Length) < 0).Order(StringComparer.Ordinal)
            .Select(p_N => Parse(p_Game, p_N)).OfType<DatabasePartitionBase>().Select(p_P => SourceLinks(p_P, p_Source.Name)).FirstOrDefault(p_L => p_L != null);
        return (s_Joined, s_Around ?? []);
    }

    /// <summary>Has the mode's interface say what the source gives it, as the names of the flags that all its modes have.</summary>
    internal static void GiveValues(DatabasePartitionBase p_Source, string p_Bundle, DatabasePartitionBase p_Mode)
    {
        if (p_Source.Instances.FirstOrDefault(p_I => Field(p_I, "BundleName") is string s_Bundle && s_Bundle.Equals(p_Bundle, StringComparison.OrdinalIgnoreCase)) is not { } s_Reference
            || InterfaceRef(p_Source.PrimaryInstance) is not { } s_From || InterfaceRef(p_Mode.PrimaryInstance) is not { } s_To
            || p_Mode.Instances.FirstOrDefault(p_I => Key(p_Mode.PartitionGuid, p_I.InstanceId) == Key(Normalized(s_To))) is not { } s_Interface)
            return;

        var (s_Values, s_Key) = (InterfaceValues(p_Source), Key(p_Source.PartitionGuid, s_Reference.InstanceId));
        foreach (var s_Given in Connections(p_Source.PrimaryInstance, "PropertyConnections").Where(p_C => SameRef((CtrRefBase)Field(p_C, "Source")!, s_From) && Key(Normalized((CtrRefBase)Field(p_C, "Target")!)) == s_Key))
        {
            if (s_Values.TryGetValue((int)Field(s_Given, "SourceFieldId")!, out var s_Value) && Items(s_Interface, "Fields").FirstOrDefault(p_F => Equals(Field(p_F, "Id"), Field(s_Given, "TargetFieldId"))) is { } s_Field)
                s_Field.GetType().GetProperty("Value")!.SetValue(s_Field, s_Value);
        }
    }

    private static List<object> Connections(DataContainerBase p_World, string p_Kind) =>
        Items(p_World, p_Kind).Where(p_C => !((CtrRefBase)Field(p_C, "Source")!).IsNull() && !((CtrRefBase)Field(p_C, "Target")!).IsNull()).ToList();

    /// <summary>The connections of a world and of a sub-world it loads as those of one: what went through the sub-world's interface goes straight to where it leads.</summary>
    /// <param name="p_Loaded">The world's sub-worlds by key, with whether each is that one.</param>
    private static IEnumerable<object> Join(List<object> p_World, List<object> p_Inner, CtrRefBase? p_Interface, IReadOnlyDictionary<string, bool> p_Loaded)
    {
        // Whether an end is that sub-world; null for an object.
        bool? End(object p_Connection, string p_End) => p_Loaded.TryGetValue(Key(Normalized((CtrRefBase)Field(p_Connection, p_End)!)), out var s_IsMode) ? s_IsMode : null;
        bool IsInterface(object p_Connection, string p_End) => p_Interface != null && SameRef((CtrRefBase)Field(p_Connection, p_End)!, p_Interface);
        static object Id(object p_Connection, string p_End) => Field(p_Connection, p_End + "FieldId") ?? EventOf(p_Connection, p_End + "Event");

        foreach (var s_Connection in p_World)
        {
            switch (End(s_Connection, "Source"), End(s_Connection, "Target"))
            {
                case (null, null):
                    yield return s_Connection;
                    break;
                case (null, true):
                    foreach (var s_On in p_Inner.Where(p_C => IsInterface(p_C, "Source") && !IsInterface(p_C, "Target") && Id(p_C, "Source").Equals(Id(s_Connection, "Target"))))
                        yield return From(s_Connection, s_On);
                    break;
                case (true, null):
                    foreach (var s_On in p_Inner.Where(p_C => IsInterface(p_C, "Target") && !IsInterface(p_C, "Source") && Id(p_C, "Target").Equals(Id(s_Connection, "Source"))))
                        yield return From(s_On, s_Connection);
                    break;
            }
        }

        foreach (var s_Connection in p_Inner.Where(p_C => !IsInterface(p_C, "Source") && !IsInterface(p_C, "Target")))
            yield return s_Connection;

        // The one with where the other leads.
        static object From(object p_From, object p_To)
        {
            var s_Joined = Activator.CreateInstance(p_From.GetType())!;
            foreach (var s_Property in p_From.GetType().GetProperties().Where(p_P => p_P is { CanRead: true, CanWrite: true }))
                s_Property.SetValue(s_Joined, s_Property.GetValue(s_Property.Name.StartsWith("Target", StringComparison.Ordinal) ? p_To : p_From));
            return s_Joined;
        }
    }

    /// <summary>A sub-world's interface: its descriptor, or what newer engines call its interface.</summary>
    private static CtrRefBase? InterfaceRef(DataContainerBase p_SubWorld) =>
        (Field(p_SubWorld, "Descriptor") ?? Field(p_SubWorld, "Interface")) as CtrRefBase;

    /// <summary>The values of a sub-world's interface fields, by id.</summary>
    private static Dictionary<int, string> InterfaceValues(DatabasePartitionBase p_SubWorld)
    {
        var s_Values = new Dictionary<int, string>();
        if (InterfaceRef(p_SubWorld.PrimaryInstance) is not { } s_Ref
            || p_SubWorld.Instances.FirstOrDefault(p_I => Key(p_SubWorld.PartitionGuid, p_I.InstanceId) == Key(Normalized(s_Ref))) is not { } s_Descriptor)
            return s_Values;

        foreach (var s_Field in (Field(s_Descriptor, "Fields") as IEnumerable ?? Array.Empty<object>()).Cast<object>())
            if (Field(s_Field, "Value") is string { Length: > 0 } s_Value)
                s_Values[(int)Field(s_Field, "Id")!] = s_Value;
        return s_Values;
    }

    /// <summary>
    /// By interface field id, the transform of the object a sub-world feeds the field to: an
    /// object's transform field is relative to it.
    /// </summary>
    private static Dictionary<int, LinearTransform> InterfaceFrames(IEngineMounter p_Game, DatabasePartitionBase p_SubWorld)
    {
        var s_Frames = new Dictionary<int, LinearTransform>();
        if (InterfaceRef(p_SubWorld.PrimaryInstance) is not { } s_Interface)
            return s_Frames;

        foreach (var s_Connection in (Field(p_SubWorld.PrimaryInstance, "PropertyConnections") as IEnumerable ?? Array.Empty<object>()).Cast<object>())
        {
            if (Field(s_Connection, "Source") is CtrRefBase s_Source && SameRef(s_Source, s_Interface)
                && Field(s_Connection, "Target") is CtrRefBase s_Target
                && Find(p_Game, p_SubWorld, s_Target) is { } s_Object && Field(s_Object, "BlueprintTransform") is { } s_Transform)
                s_Frames[(int)Field(s_Connection, "SourceFieldId")!] = Transform(s_Transform);
        }
        return s_Frames;
    }

    /// <summary>Any engine's transform as this engine's.</summary>
    private static LinearTransform Transform(object p_Transform)
    {
        Vec3 Vector(string p_Name) => Field(p_Transform, p_Name) is { } s_V
            ? new Vec3 { x = (float)Field(s_V, "x")!, y = (float)Field(s_V, "y")!, z = (float)Field(s_V, "z")! }
            : new Vec3();
        return new LinearTransform { right = Vector("right"), up = Vector("up"), forward = Vector("forward"), trans = Vector("trans") };
    }

    public static LinearTransform Identity() => new() { right = new Vec3 { x = 1 }, up = new Vec3 { y = 1 }, forward = new Vec3 { z = 1 }, trans = new Vec3() };

    /// <summary>A transform relative to a frame, in the frame's parent.</summary>
    public static LinearTransform ToWorld(LinearTransform p_Local, LinearTransform p_Frame)
    {
        Vec3 Rotate(Vec3 p_V) => new()
        {
            x = p_V.x * p_Frame.right.x + p_V.y * p_Frame.up.x + p_V.z * p_Frame.forward.x,
            y = p_V.x * p_Frame.right.y + p_V.y * p_Frame.up.y + p_V.z * p_Frame.forward.y,
            z = p_V.x * p_Frame.right.z + p_V.y * p_Frame.up.z + p_V.z * p_Frame.forward.z,
        };
        var s_Trans = Rotate(p_Local.trans);
        return new LinearTransform
        {
            right = Rotate(p_Local.right),
            up = Rotate(p_Local.up),
            forward = Rotate(p_Local.forward),
            trans = new Vec3 { x = s_Trans.x + p_Frame.trans.x, y = s_Trans.y + p_Frame.trans.y, z = s_Trans.z + p_Frame.trans.z },
        };
    }

    /// <summary>A transform in a frame's parent, relative to the frame (a rotation without scale).</summary>
    private static LinearTransform ToLocal(LinearTransform p_World, LinearTransform p_Frame)
    {
        static float Dot(Vec3 p_A, Vec3 p_B) => p_A.x * p_B.x + p_A.y * p_B.y + p_A.z * p_B.z;
        Vec3 Unrotate(Vec3 p_V) => new() { x = Dot(p_V, p_Frame.right), y = Dot(p_V, p_Frame.up), z = Dot(p_V, p_Frame.forward) };
        return new LinearTransform
        {
            right = Unrotate(p_World.right),
            up = Unrotate(p_World.up),
            forward = Unrotate(p_World.forward),
            trans = Unrotate(new Vec3 { x = p_World.trans.x - p_Frame.trans.x, y = p_World.trans.y - p_Frame.trans.y, z = p_World.trans.z - p_Frame.trans.z }),
        };
    }

    /// <summary>An interface field's transform value, as <see cref="Format"/> writes it.</summary>
    private static bool TryParseTransform(string p_Value, out LinearTransform p_Transform)
    {
        p_Transform = new LinearTransform();
        if (!p_Value.StartsWith("LinearTransform", StringComparison.Ordinal))
            return false;

        var s_Numbers = Regex.Matches(p_Value, @"[-+]?(?:\d+\.?\d*|\.\d+)(?:[eE][-+]?\d+)?")
            .Select(p_M => float.Parse(p_M.Value, NumberStyles.Float, CultureInfo.InvariantCulture)).ToArray();
        if (s_Numbers.Length != 12)
            return false;

        Vec3 Vector(int p_At) => new() { x = s_Numbers[p_At], y = s_Numbers[p_At + 1], z = s_Numbers[p_At + 2] };
        p_Transform = new LinearTransform { right = Vector(0), up = Vector(3), forward = Vector(6), trans = Vector(9) };
        return true;
    }

    /// <summary>The transforms ordered so each is the farthest from those before it.</summary>
    private static IEnumerable<LinearTransform> Spread(List<LinearTransform> p_Transforms)
    {
        var s_Left = p_Transforms.ToList();
        var s_Chosen = new List<LinearTransform>();
        while (s_Left.Count > 0)
        {
            var s_Next = s_Chosen.Count == 0 ? s_Left[0] : s_Left.MaxBy(p_T => s_Chosen.Min(p_C => Distance(p_T, p_C)))!;
            s_Left.Remove(s_Next);
            s_Chosen.Add(s_Next);
            yield return s_Next;
        }
    }

    private static float Distance(LinearTransform p_A, LinearTransform p_B) =>
        MathF.Sqrt(MathF.Pow(p_A.trans.x - p_B.trans.x, 2) + MathF.Pow(p_A.trans.y - p_B.trans.y, 2) + MathF.Pow(p_A.trans.z - p_B.trans.z, 2));

    /// <summary>A transform as an interface field's value.</summary>
    public static string Format(LinearTransform p_Transform)
    {
        static string Vector(Vec3 p_V) => string.Create(CultureInfo.InvariantCulture, $"({p_V.x},{p_V.y},{p_V.z})");
        return $"LinearTransform ({Vector(p_Transform.right)},{Vector(p_Transform.up)},{Vector(p_Transform.forward)},{Vector(p_Transform.trans)})";
    }

    private static DatabasePartitionBase? Parse(IEngineMounter p_Game, string p_Name) =>
        p_Game.TryGetPartition(p_Name, out var s_Mounted) && s_Mounted.FirstVariant is { } s_Variant
            ? EngineInterfaceRegistry.Create<IPartitionConverter>(p_Game.GetEngineType()).FromPartitionObject(p_Name, s_Variant)
            : null;

    /// <summary>The instance a reference points at, in the partition or another of the game, parsed afresh.</summary>
    private static DataContainerBase? Find(IEngineMounter p_Game, DatabasePartitionBase p_Partition, CtrRefBase p_Ref)
    {
        var s_Partition = p_Ref.PartitionGuid == p_Partition.PartitionGuid
            ? p_Partition
            : p_Game.TryGetPartitionByGuid(p_Ref.PartitionGuid, out var s_Name, out _) ? Parse(p_Game, s_Name) : null;
        return s_Partition?.Instances.FirstOrDefault(p_I => Key(s_Partition.PartitionGuid, p_I.InstanceId) == Key(Normalized(p_Ref)));
    }

    private static DatabasePartitionBase Part(IReadOnlyList<DatabasePartitionBase> p_Parts, DataContainerBase p_Instance) =>
        p_Parts.First(p_P => p_P.Instances.Contains(p_Instance));

    /// <summary>A reference by GUID, as the converted partitions refer to the instance.</summary>
    private static CtrRefBase Normalized(CtrRefBase p_Ref) =>
        new CtrRef<DataContainer>(p_Ref.PartitionGuid, PartitionConversion.InstanceGuid(p_Ref.PartitionGuid, p_Ref.InstanceId));

    private static bool SameRef(CtrRefBase p_A, CtrRefBase p_B) => Key(Normalized(p_A)) == Key(Normalized(p_B));

    private static string Key(CtrRefBase p_Ref) => Key(p_Ref.PartitionGuid, p_Ref.InstanceId);

    private static string Key(GUID p_Partition, DataContainerId p_Id) => $"{p_Partition}/{PartitionConversion.InstanceGuid(p_Partition, p_Id)}";

    private static object? Field(object p_Object, string p_Name) => p_Object.GetType().GetProperty(p_Name)?.GetValue(p_Object);
}
