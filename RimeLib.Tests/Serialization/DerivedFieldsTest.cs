using RimeLib.Cmd;
using System;
using System.Linq;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;
using RimeLib.Serialization.Conversion;
using RimeLib.Serialization.Frostbite2_0;
using Xunit;
using Bf4 = RimeLib.Serialization.Frostbite2013_2.Ebx.DatabasePartition;

namespace RimeLib.Tests.Serialization;

public class DerivedFieldsTest
{
    private static readonly GUID s_Partition = new(Guid.Parse("11111111-2222-3333-4444-555555555555"));
    private static readonly GUID s_Primary = new(Guid.Parse("aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee"));

    /// <summary>
    /// A BF4 static model with a part that has a part of its own, an aiming component BF3 does
    /// not have and a child static model with one part, which has an aiming component of its own.
    /// </summary>
    private static Bf4 Bf4Model()
    {
        var s_Partition4 = new Bf4 { Name = "objects/crate/crate", PartitionGuid = s_Partition, PrimaryInstanceGuid = s_Primary };
        var s_Model = new fb.GameShared.StaticModelEntityData { InstanceId = new DataContainerId.Guid(s_Primary) };
        var s_Part = new fb.GameShared.PartComponentData { InstanceId = new DataContainerId.Index(1) };
        var s_Inner = new fb.GameShared.PartComponentData { InstanceId = new DataContainerId.Index(2) };
        var s_Aiming = new fb.Venice.AimingComponentData { InstanceId = new DataContainerId.Index(3) };
        var s_Child = new fb.GameShared.StaticModelEntityData { InstanceId = new DataContainerId.Index(4) };
        var s_ChildPart = new fb.GameShared.PartComponentData { InstanceId = new DataContainerId.Index(5) };
        var s_ChildAiming = new fb.Venice.AimingComponentData { InstanceId = new DataContainerId.Index(6) };

        s_Model.Components.AddRef(new CtrRefBase(s_Partition, s_Part.InstanceId));
        s_Model.Components.AddRef(new CtrRefBase(s_Partition, s_Aiming.InstanceId));
        s_Model.Components.AddRef(new CtrRefBase(s_Partition, s_Child.InstanceId));
        s_Part.Components.AddRef(new CtrRefBase(s_Partition, s_Inner.InstanceId));
        s_Child.Components.AddRef(new CtrRefBase(s_Partition, s_ChildPart.InstanceId));
        s_ChildPart.Components.AddRef(new CtrRefBase(s_Partition, s_ChildAiming.InstanceId));

        foreach (var s_Instance in new DataContainerBase[] { s_Model, s_Part, s_Inner, s_Aiming, s_Child, s_ChildPart, s_ChildAiming })
            s_Partition4.InstanceMap.Add(s_Instance.InstanceId, s_Instance);
        return s_Partition4;
    }

    private static PartitionConversion Conversion() => new(new EbxTypeLibrary(), null, new DerivedFields());

    /// <summary>
    /// A mesh particle's axes as Frostbite 2 turns them, while they are as long as its sizes, and stands them upright
    /// again (fb::EmitterInstance::processEmittable): the turns a second it really makes.
    /// </summary>
    private static double Turns(double p_Speed, double p_X, double p_Y, double p_Z)
    {
        const double c_Time = 1 / 240.0;
        static double[] Normal(double[] v) => v.Select(p_C => p_C / System.Math.Sqrt(v.Sum(p_V => p_V * p_V))).ToArray();
        static double[] Cross(double[] a, double[] b) => [a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0]];
        var (s_Sin, s_Cos, k) = (System.Math.Sin(p_Speed * c_Time * 2 * System.Math.PI), System.Math.Cos(p_Speed * c_Time * 2 * System.Math.PI), 1 / System.Math.Sqrt(3));
        double[][] s_Turn = Enumerable.Range(0, 3).Select(r => Enumerable.Range(0, 3).Select(c =>
            k * k * (1 - s_Cos) + (r == c ? s_Cos : (c - r + 3) % 3 == 1 ? k * s_Sin : -k * s_Sin)).ToArray()).ToArray();

        double[] s_Size = [p_X, p_Y, p_Z];
        double[][] s_Axes = [[1, 0, 0], [0, 1, 0], [0, 0, 1]];
        double s_Turned = 0;
        for (var i = 0; i < 240; ++i)
        {
            var s_Long = s_Axes.Select((p_A, a) => p_A.Select(p_C => p_C * s_Size[a]).ToArray()).ToArray();
            var s_Moved = s_Turn.Select(p_R => Enumerable.Range(0, 3).Select(c => p_R[0] * s_Long[0][c] + p_R[1] * s_Long[1][c] + p_R[2] * s_Long[2][c]).ToArray()).ToArray();
            var s_Up = Normal(s_Moved[1]);
            var s_Forward = Normal(Cross(s_Moved[0], s_Up));
            double[][] s_New = [Normal(Cross(s_Up, s_Forward)), s_Up, s_Forward];
            var s_Same = Enumerable.Range(0, 3).Sum(a => Enumerable.Range(0, 3).Sum(c => s_New[a][c] * s_Axes[a][c]));
            s_Turned += System.Math.Acos(System.Math.Clamp((s_Same - 1) / 2, -1, 1));
            s_Axes = s_New;
        }

        return s_Turned / (2 * System.Math.PI);
    }

    /// <summary>A flat shard turns as fast in Frostbite 2 as it is told to in BF4.</summary>
    [Fact]
    public void SlowsAFlatParticleByWhatTheEngineAddsToItsTurning()
    {
        var s_Document = new fb.Emitter.ScalableEmitterDocument { InstanceId = new DataContainerId.Guid(s_Primary) };
        var s_Template = new fb.Emitter.EmitterTemplateData { InstanceId = new DataContainerId.Index(1), EmittableType = fb.Emitter.EmittableType.EmittableType_Mesh };
        var s_Speed = new fb.Emitter.SpawnRotationSpeedData { InstanceId = new DataContainerId.Index(2), RotationSpeed = 0.5f };
        var s_Flat = new fb.Emitter.UpdateSizeYData { InstanceId = new DataContainerId.Index(3) };
        var s_Thickness = new fb.Emitter.DefaultEvaluatorData { InstanceId = new DataContainerId.Index(4), Values = new fb.Core.Vec4 { x = 0.2f, y = 0.2f, z = 0.2f, w = 0.2f } };
        s_Document.TemplateDataHigh.SetValue(new CtrRefBase(s_Partition, s_Template.InstanceId));
        s_Template.RootProcessor.SetValue(new CtrRefBase(s_Partition, s_Speed.InstanceId));
        s_Speed.NextProcessor.SetValue(new CtrRefBase(s_Partition, s_Flat.InstanceId));
        s_Flat.Pre.SetValue(new CtrRefBase(s_Partition, s_Thickness.InstanceId));
        var s_Source = new Bf4 { Name = "fx/shard", PartitionGuid = s_Partition, PrimaryInstanceGuid = s_Primary };
        foreach (var s_Instance in new DataContainerBase[] { s_Document, s_Template, s_Speed, s_Flat, s_Thickness })
            s_Source.InstanceMap.Add(s_Instance.InstanceId, s_Instance);

        var s_Converted = PartitionConversion.Between(EngineType.Frostbite2013_2, EngineType.Frostbite2_0).Convert(s_Source);

        var s_Told = s_Converted.Instances.OfType<fb.SpawnRotationSpeedData>().Single().RotationSpeed;
        Assert.InRange(Turns(0.5, 1, 0.2, 1), 1.5, 2.5);
        Assert.InRange(Turns(s_Told, 1, 0.2, 1), 0.4, 0.6);
    }

    /// <summary>A component the target has no type for is left out, and its own components with it.</summary>
    [Fact]
    public void CountsTheComponentsTheTargetKeepsThroughComponentsOnly()
    {
        var s_Partition = Conversion().Convert(Bf4Model());

        var s_Model = (fb.StaticModelEntityData)s_Partition.PrimaryInstance;
        var s_Child = s_Partition.Instances.OfType<fb.StaticModelEntityData>().Single(p_M => p_M != s_Model);
        Assert.Equal(2, s_Model.RuntimeComponentCount);
        Assert.Equal(1, s_Child.RuntimeComponentCount);
        Assert.Equal(2, s_Model.Components.Count);
    }

    /// <summary>BF4's handles lie inside what they open, where BF3's own sight test never reaches.</summary>
    [Fact]
    public void OffersInteractionsWhosePointIsInsideAnObject()
    {
        var s_Interaction = new fb.GameShared.GameInteractionEntityData { InstanceId = new DataContainerId.Guid(s_Primary), TestIfOccluded = true };
        var s_Source = new Bf4 { Name = "gate", PartitionGuid = s_Partition, PrimaryInstanceGuid = s_Primary };
        s_Source.InstanceMap.Add(s_Interaction.InstanceId, s_Interaction);

        var s_Converted = PartitionConversion.Between(EngineType.Frostbite2013_2, EngineType.Frostbite2_0).Convert(s_Source);

        Assert.False(((fb.GameInteractionEntityData)s_Converted.PrimaryInstance).TestIfOccluded);
    }

    /// <summary>BF4's hub has no count of its inputs, and BF3's reads one where it is told none.</summary>
    [Fact]
    public void CountsAHubsConnectedInputs()
    {
        var s_Blueprint = new fb.Entity.SpatialPrefabBlueprint { InstanceId = new DataContainerId.Guid(s_Primary), Name = "gate" };
        var s_Hub = new fb.Entity.BoolHubEntityData { InstanceId = new DataContainerId.Index(1) };
        var s_Bool = new fb.Entity.BoolEntityData { InstanceId = new DataContainerId.Index(2) };
        s_Blueprint.Objects.AddRef(new CtrRefBase(s_Partition, s_Hub.InstanceId));
        s_Blueprint.Objects.AddRef(new CtrRefBase(s_Partition, s_Bool.InstanceId));
        foreach (var s_Input in new[] { "In0", "In1", "InputSelect" })
        {
            var s_Connection = new fb.Core.PropertyConnection { TargetFieldId = (int)Frostbite.Utils.HashQuick(s_Input) };
            s_Connection.Source.SetValue(new CtrRefBase(s_Partition, s_Bool.InstanceId));
            s_Connection.Target.SetValue(new CtrRefBase(s_Partition, s_Hub.InstanceId));
            s_Blueprint.PropertyConnections.Add(s_Connection);
        }

        var s_Source = new Bf4 { Name = "gate", PartitionGuid = s_Partition, PrimaryInstanceGuid = s_Primary };
        foreach (var s_Instance in new DataContainerBase[] { s_Blueprint, s_Hub, s_Bool })
            s_Source.InstanceMap.Add(s_Instance.InstanceId, s_Instance);

        var s_Converted = PartitionConversion.Between(EngineType.Frostbite2013_2, EngineType.Frostbite2_0).Convert(s_Source);

        Assert.Equal(2, s_Converted.Instances.OfType<fb.BoolHubEntityData>().Single().InputCount);
    }

    /// <summary>A null reference among an entity's components counts, as one Frostbite 2's build left out.</summary>
    [Fact]
    public void CountsANullComponentAsOneLeftOut()
    {
        var s_Source = Bf4Model();
        ((fb.GameShared.StaticModelEntityData)s_Source.PrimaryInstance).Components.AddRef(new CtrRefBase());

        var s_Model = (fb.StaticModelEntityData)Conversion().Convert(s_Source).PrimaryInstance;

        Assert.Equal(3, s_Model.RuntimeComponentCount);
    }

    [Fact]
    public void NumbersTheBlueprintsObjectsAndTheirComponents()
    {
        var s_Source = Bf4Model();
        var s_Blueprint = new fb.Entity.ObjectBlueprint { InstanceId = new DataContainerId.Guid(s_Primary) };
        var s_Model = (fb.GameShared.StaticModelEntityData)s_Source.InstanceMap[new DataContainerId.Guid(s_Primary)];
        s_Model.InstanceId = new DataContainerId.Index(7);
        s_Source.InstanceMap.Remove(new DataContainerId.Guid(s_Primary));
        s_Source.InstanceMap.Add(s_Model.InstanceId, s_Model);
        s_Source.InstanceMap.Add(s_Blueprint.InstanceId, s_Blueprint);
        s_Blueprint.Object.SetValue(new CtrRefBase(s_Partition, s_Model.InstanceId));

        var s_Partition3 = Conversion().Convert(s_Source);

        // The model, its part and its child are numbered; the part's part and the child's part are not.
        var s_Object = ((fb.ObjectBlueprint)s_Partition3.PrimaryInstance).Object;
        var s_Root = s_Partition3.Instances.OfType<fb.StaticModelEntityData>().Single(p_M => p_M.InstanceId == s_Object.InstanceId);
        Assert.Equal(0, s_Root.IndexInBlueprint);
        Assert.Equal(new ushort[] { 0, 1, 2, ushort.MaxValue, ushort.MaxValue },
            s_Partition3.Instances.OfType<fb.GameObjectData>().Select(p_O => p_O.IndexInBlueprint).Order().ToArray());
    }

    [Fact]
    public void LeavesTheDerivedFieldOutOfTheMissingFields()
    {
        var s_Conversion = Conversion();
        s_Conversion.Convert(Bf4Model());

        Assert.DoesNotContain("GameEntityData.RuntimeComponentCount", s_Conversion.Report.MissingFields.Keys);
        Assert.Contains("GameObjectData.IsEventConnectionTarget", s_Conversion.Report.MissingFields.Keys);
    }

    [Fact]
    public void KeepsTheCountConvertedWhenAComponentIsInAnotherPartition()
    {
        var s_Source = Bf4Model();
        ((fb.GameShared.StaticModelEntityData)s_Source.PrimaryInstance).Components
            .AddRef(new CtrRefBase(new GUID(Guid.NewGuid()), new DataContainerId.Guid(new GUID(Guid.NewGuid()))));
        var s_Conversion = Conversion();

        var s_Model = (fb.StaticModelEntityData)s_Conversion.Convert(s_Source).PrimaryInstance;

        Assert.Equal(0, s_Model.RuntimeComponentCount);
        Assert.Equal(1, s_Conversion.Report.Underived["GameEntityData.RuntimeComponentCount: a component in another partition"]);
    }

    /// <summary>A partition of a prefab blueprint of these objects, BF4's way: the blueprint has the GUID.</summary>
    private static Bf4 Prefab(GUID p_Guid, fb.Entity.PrefabBlueprint p_Blueprint, params fb.Entity.GameObjectData[] p_Objects)
    {
        var s_Partition4 = new Bf4 { Name = $"levels/test/{p_Guid}", PartitionGuid = p_Guid, PrimaryInstanceGuid = p_Guid };
        p_Blueprint.InstanceId = new DataContainerId.Guid(p_Guid);
        s_Partition4.InstanceMap.Add(p_Blueprint.InstanceId, p_Blueprint);
        for (var i = 0; i < p_Objects.Length; i++)
        {
            p_Objects[i].InstanceId = new DataContainerId.Index(i + 1);
            s_Partition4.InstanceMap.Add(p_Objects[i].InstanceId, p_Objects[i]);
            p_Blueprint.Objects.AddRef(new CtrRefBase(p_Guid, p_Objects[i].InstanceId));
        }

        return s_Partition4;
    }

    /// <summary>
    /// A sequence that starts by itself before a sound that plays on creation starts the sound first, and BF3's sound then
    /// makes a second one over it that nothing releases; the sound goes before the sequence.
    /// </summary>
    [Fact]
    public void PutsASoundThatPlaysOnCreationBeforeASequenceThatStartsByItself()
    {
        var s_Guid = new GUID(Guid.Parse("00000000-0000-0000-0000-000000005000"));
        var s_Sequence = new fb.Entity.SequenceEntityData { AutoStart = true };
        var s_Sound = new fb.Audio.SoundEntityData { PlayOnCreation = true };
        var s_Quiet = new fb.Audio.SoundEntityData();
        var s_Converted = Conversion().Convert(Prefab(s_Guid, new fb.Entity.PrefabBlueprint(), s_Sequence, s_Quiet, s_Sound));

        var s_Prefab = (fb.PrefabBlueprint)s_Converted.PrimaryInstance;
        var s_Order = s_Prefab.Objects.Select(p_O => s_Converted.Instances.Single(p_I => p_I.InstanceId.Equals(p_O.InstanceId))).ToList();
        Assert.True(Assert.IsType<fb.SoundEntityData>(s_Order[0]).PlayOnCreation);
        Assert.IsType<fb.SequenceEntityData>(s_Order[1]);
        Assert.False(Assert.IsType<fb.SoundEntityData>(s_Order[2]).PlayOnCreation);
        Assert.Equal([0, 1, 2], s_Order.Cast<fb.GameObjectData>().Select(p_O => (int)p_O.IndexInBlueprint));
    }

    [Fact]
    public void NumbersALevelsLayersAfterItsObjectsInTheOrderItReferencesThem()
    {
        var s_First = new GUID(Guid.Parse("00000000-0000-0000-0000-000000001000"));
        var s_Second = new GUID(Guid.Parse("00000000-0000-0000-0000-000000002000"));
        var s_Level = new GUID(Guid.Parse("00000000-0000-0000-0000-000000003000"));
        // The level references the second layer before the first.
        var s_ToSecond = new fb.Entity.WorldPartReferenceObjectData();
        s_ToSecond.Blueprint.SetValue(s_Second, new DataContainerId.Guid(s_Second));
        var s_ToFirst = new fb.Entity.WorldPartReferenceObjectData();
        s_ToFirst.Blueprint.SetValue(s_First, new DataContainerId.Guid(s_First));
        var s_Conversion = Conversion();

        var s_Partitions = new[]
        {
            s_Conversion.Convert(Prefab(s_Level, new fb.Entity.SubWorldData(), s_ToSecond, s_ToFirst)),
            s_Conversion.Convert(Prefab(s_First, new fb.Entity.WorldPartData(), new fb.GameShared.StaticModelEntityData())),
            s_Conversion.Convert(Prefab(s_Second, new fb.Entity.WorldPartData(), new fb.GameShared.StaticModelEntityData(), new fb.GameShared.StaticModelEntityData())),
        };
        s_Conversion.DeriveAcross(s_Partitions);

        ushort[] Indices(int p_Partition) => s_Partitions[p_Partition].Instances.OfType<fb.GameObjectData>().Select(p_O => p_O.IndexInBlueprint).Order().ToArray();
        Assert.Equal(new ushort[] { 0, 1 }, Indices(0));
        Assert.Equal(new ushort[] { 4 }, Indices(1));
        Assert.Equal(new ushort[] { 2, 3 }, Indices(2));
        Assert.Empty(s_Conversion.Report.Underived);
    }

    /// <summary>BF3 reads no connection of a layer, only those of the world it is in, so a looping movie of a layer is started again by the world.</summary>
    [Fact]
    public void GivesALayersConnectionsToItsWorld()
    {
        var s_World = new GUID(Guid.Parse("00000000-0000-0000-0000-000000006000"));
        var s_Layer = new GUID(Guid.Parse("00000000-0000-0000-0000-000000007000"));
        var s_ToLayer = new fb.Entity.WorldPartReferenceObjectData();
        s_ToLayer.Blueprint.SetValue(s_Layer, new DataContainerId.Guid(s_Layer));
        var s_Conversion = new PartitionConversion(new EbxTypeLibrary(), new RimeLib.Serialization.Frostbite2013_2.ConversionRules().For(EngineType.Frostbite2_0), new DerivedFields());
        var s_Partitions = new[]
        {
            s_Conversion.Convert(Prefab(s_World, new fb.Entity.SubWorldData(), s_ToLayer)),
            s_Conversion.Convert(Prefab(s_Layer, new fb.Entity.WorldPartData(), new fb.GameShared.MovieEntityData { IsLooping = true })),
        };
        s_Conversion.DeriveAcross(s_Partitions);

        var s_Movie = s_Partitions[1].Instances.OfType<fb.MovieEntityData>().Single();
        var s_Again = Assert.Single(((fb.SubWorldData)s_Partitions[0].PrimaryInstance).EventConnections);
        Assert.Equal((s_Layer, s_Movie.InstanceId, s_Movie.InstanceId), (s_Again.Source.PartitionGuid, s_Again.Source.InstanceId, s_Again.Target.InstanceId));
        Assert.Equal(((int)Frostbite.Utils.HashQuick("Stop"), (int)Frostbite.Utils.HashQuick("Start")), (s_Again.SourceEvent.Id, s_Again.TargetEvent.Id));
        Assert.Empty(((fb.WorldPartData)s_Partitions[1].PrimaryInstance).EventConnections);
    }

    [Fact]
    public void CountsALayerNoLevelReferences()
    {
        var s_Layer = new GUID(Guid.Parse("00000000-0000-0000-0000-000000001000"));
        var s_Conversion = Conversion();

        var s_Partition3 = s_Conversion.Convert(Prefab(s_Layer, new fb.Entity.WorldPartData(), new fb.GameShared.StaticModelEntityData()));
        s_Conversion.DeriveAcross([s_Partition3]);

        Assert.Equal(0, s_Partition3.Instances.OfType<fb.GameObjectData>().Single().IndexInBlueprint);
        Assert.Equal(1, s_Conversion.Report.Underived["GameObjectData.IndexInBlueprint: a world part no level converted with it references, numbered from 0"]);
    }

    /// <summary>BF4 scales a group's instances in its physics alone; a member of unscaled ones gets no scales.</summary>
    [Fact]
    public void ScalesAGroupsInstancesAsItsPhysicsPlacesThem()
    {
        var s_Asset = new fb.Physics.GroupHavokAsset { InstanceId = new DataContainerId.Index(1), Name = "level/group_physics" };
        var s_Physics = new fb.Physics.PhysicsEntityData { InstanceId = new DataContainerId.Index(2) };
        s_Physics.Asset.SetValue(s_Partition, s_Asset.InstanceId);
        var s_Group = new fb.GameShared.StaticModelGroupEntityData { InstanceId = new DataContainerId.Guid(s_Primary) };
        s_Group.PhysicsData.SetValue(s_Partition, s_Physics.InstanceId);
        s_Group.MemberDatas.Add(new() { InstanceCount = 2, PhysicsPartCountPerInstance = 3, PhysicsPartRange = new() { First = 4, Last = 9 } });
        s_Group.MemberDatas.Add(new() { InstanceCount = 1, PhysicsPartCountPerInstance = 1, PhysicsPartRange = new() { First = 10, Last = 10 } });
        var s_Type = new fb.GameShared.StaticModelEntityData { InstanceId = new DataContainerId.Index(3) };
        foreach (var s_Member in s_Group.MemberDatas)
            s_Member.MemberType.SetValue(s_Partition, s_Type.InstanceId);
        var s_Source = new Bf4 { Name = "level/group", PartitionGuid = s_Partition, PrimaryInstanceGuid = s_Primary };
        foreach (var s_Instance in new DataContainerBase[] { s_Group, s_Physics, s_Asset, s_Type })
            s_Source.InstanceMap.Add(s_Instance.InstanceId, s_Instance);

        var s_Conversion = Conversion();
        s_Conversion.PartScales = p_Asset => p_Asset == "level/group_physics"
            ? new System.Collections.Generic.Dictionary<int, float> { [4] = 1, [7] = 1.7f, [10] = 0.9999999f }
            : null;
        var s_Converted = s_Conversion.Convert(s_Source);
        s_Conversion.DeriveAcross([s_Converted]);

        var s_Members = ((fb.StaticModelGroupEntityData)s_Converted.PrimaryInstance).MemberDatas;
        Assert.Equal([1, 1.7f], s_Members[0].InstanceScale);
        Assert.Empty(s_Members[1].InstanceScale);
    }

    /// <summary>What a level's sequence fades in goes under the looks of the level's areas; what an area shows by logic, such as water, stays above.</summary>
    [Fact]
    public void RanksTheLookOfAWholeLevelUnderThoseOfItsAreas()
    {
        var s_World = new fb.SubWorldData { InstanceId = new DataContainerId.Guid(s_Primary) };
        var s_Sequence = new fb.SyncedSequenceEntityData { InstanceId = new DataContainerId.Guid(new GUID(Guid.NewGuid())) };
        var s_Area = new fb.AreaProximityEntityData { InstanceId = new DataContainerId.Guid(new GUID(Guid.NewGuid())) };
        var s_Haze = new fb.VisualEnvironmentReferenceObjectData { InstanceId = new DataContainerId.Guid(new GUID(Guid.NewGuid())), Priority = 10000005 };
        var s_Water = new fb.VisualEnvironmentReferenceObjectData { InstanceId = new DataContainerId.Guid(new GUID(Guid.NewGuid())), Priority = 10000000 };
        var s_Metro = new fb.VisualEnvironmentReferenceObjectData { InstanceId = new DataContainerId.Guid(new GUID(Guid.NewGuid())), Priority = 5000 };
        var s_Dust = new fb.VisualEnvironmentReferenceObjectData { InstanceId = new DataContainerId.Guid(new GUID(Guid.NewGuid())), Priority = 1000 };
        var s_Level = Own("level", s_Partition, s_World, s_Sequence, s_Area, s_Haze, s_Water, s_Metro, s_Dust);
        foreach (var (s_From, s_To) in new (DataContainerBase, DataContainerBase)[] { (s_Sequence, s_Haze), (s_Area, s_Water), (s_Area, s_Metro), (s_Sequence, s_Dust) })
        {
            var s_Connection = new fb.PropertyConnection { TargetFieldId = (int)RimeLib.Frostbite.Utils.HashQuick("Visibility") };
            s_Connection.Source.SetValue(new CtrRefBase(s_Partition, s_From.InstanceId));
            s_Connection.Target.SetValue(new CtrRefBase(s_Partition, s_To.InstanceId));
            s_World.PropertyConnections.Add(s_Connection);
        }

        new DerivedFields().DeriveAcross([s_Level], _ => null, _ => null, new ConversionReport());

        Assert.Equal([4999, 10000000, 5000, 1000], new[] { s_Haze, s_Water, s_Metro, s_Dust }.Select(p_E => p_E.Priority));
    }

    /// <summary>A board on a wall has one state in BF4; BF3's client only hears of it going with a second and a network id.</summary>
    [Fact]
    public void LetsAnObjectGoWithWhatBreaksNearIt()
    {
        var s_State = new fb.GameShared.HealthStateData { InstanceId = new DataContainerId.Index(1), Health = 100 };
        var s_Part = new fb.GameShared.PartComponentData { InstanceId = new DataContainerId.Index(2) };
        s_Part.HealthStates.Add(new());
        s_Part.HealthStates[0].SetValue(s_Partition, s_State.InstanceId);
        var s_Type = new fb.GameShared.StaticModelEntityData { InstanceId = new DataContainerId.Index(3) };
        s_Type.Components.Add(new());
        s_Type.Components[0].SetValue(s_Partition, s_Part.InstanceId);
        s_Type.NetworkInfo.PartNetworkIdRanges.Add(new() { First = uint.MaxValue, Last = uint.MaxValue });
        var s_Other = new fb.GameShared.StaticModelEntityData { InstanceId = new DataContainerId.Index(4) };
        var s_Group = new fb.GameShared.StaticModelGroupEntityData { InstanceId = new DataContainerId.Guid(s_Primary), NetworkIdCount = 6 };
        s_Group.MemberDatas.Add(new() { InstanceCount = 2, NetworkIdRange = new() { First = uint.MaxValue, Last = uint.MaxValue } });
        s_Group.MemberDatas.Add(new() { InstanceCount = 3, NetworkIdCountPerInstance = 2, NetworkIdRange = new() { First = 0, Last = 5 } });
        s_Group.MemberDatas[0].MemberType.SetValue(s_Partition, s_Type.InstanceId);
        s_Group.MemberDatas[1].MemberType.SetValue(s_Partition, s_Other.InstanceId);
        var s_Source = new Bf4 { Name = "Level/Group", PartitionGuid = s_Partition, PrimaryInstanceGuid = s_Primary };
        foreach (var s_Instance in new DataContainerBase[] { s_Group, s_Type, s_Other, s_Part, s_State })
            s_Source.InstanceMap.Add(s_Instance.InstanceId, s_Instance);

        var s_Conversion = Conversion();
        s_Conversion.LetsGo = p_Name => p_Name == "Level/Group";
        var s_Converted = s_Conversion.Convert(s_Source);
        s_Conversion.DeriveAcross([s_Converted]);

        Assert.Equal([1e9f, 0], s_Converted.Instances.OfType<fb.HealthStateData>().Select(p_S => p_S.Health).OrderDescending());
        Assert.Equal(2, s_Converted.Instances.OfType<fb.PartComponentData>().Single().HealthStates.Count);
        var s_Members = ((fb.StaticModelGroupEntityData)s_Converted.PrimaryInstance).MemberDatas;
        Assert.Equal([(1u, 0u, 1u), (2u, 2u, 7u)], s_Members.Select(p_M => (p_M.NetworkIdCountPerInstance, p_M.NetworkIdRange.First, p_M.NetworkIdRange.Last)));
        Assert.Equal(8u, ((fb.StaticModelGroupEntityData)s_Converted.PrimaryInstance).NetworkIdCount);
    }

    /// <summary>A sign hangs on a wall 4 wide and 3 high that breaks in a circle of 1.5 around its middle.</summary>
    [Theory]
    [InlineData(0, 1.5f, 0.2f, true)]
    [InlineData(0, 1.5f, 0.5f, false)] // in front of it, not on it
    [InlineData(0, 0.5f, 0.2f, false)] // stands on the floor
    [InlineData(1.4f, 1.5f, 0.2f, false)] // half of it stays
    public void FindsWhatHangsOnAWallThatBreaks(float p_X, float p_Y, float p_Z, bool p_Hangs)
    {
        static fb.LinearTransform At(float p_X, float p_Y, float p_Z) => new() { right = new() { x = 1 }, up = new() { y = 1 }, forward = new() { z = 1 }, trans = new() { x = p_X, y = p_Y, z = p_Z } };
        var s_Volume = new fb.DestructionVolumeData { BoundingBox = new() { min = new() { x = -2, z = -0.1f }, max = new() { x = 2, y = 3, z = 0.1f } } };
        s_Volume.Impacts.Add(new() { y = 1.5f, w = 1.5f });
        var s_Wall = Own("wall", Id(10), s_Volume, new fb.BreakablePartComponentData { DestroyNearbyStaticEntities = true });

        var s_Mesh = Own("sign_mesh", Id(20), new fb.RigidMeshAsset { Name = "sign_mesh" });
        var s_Model = new fb.StaticModelEntityData();
        s_Model.Mesh.SetValue(Id(20), s_Mesh.PrimaryInstance.InstanceId);
        var s_Part = new fb.PartComponentData();
        s_Part.HealthStates.Add(new());
        var s_Sign = Own("sign", Id(30), s_Model, s_Part);

        DatabasePartitionBase Placed(string p_Name, int p_Id, bool p_World, params (int Object, fb.LinearTransform At)[] p_Objects)
        {
            var s_References = p_Objects.Select(p_O => new fb.ReferenceObjectData { BlueprintTransform = p_O.At, Blueprint = new CtrRef<fb.Blueprint>(Id(p_O.Object), new DataContainerId.Guid(Id(p_O.Object + 1))) });
            return Own(p_Name, Id(p_Id), s_References.Prepend<DataContainerBase>(p_World ? new fb.WorldPartData() : new fb.PrefabBlueprint()).Cast<fb.DataContainer>().ToArray());
        }

        // The wall is somewhere in the world, not at its origin.
        var s_World = Placed("level/layer", 40, true, (10, At(100, 5, 0)), (30, At(100 + p_X, 5 + p_Y, p_Z)));
        System.Collections.Generic.IReadOnlyList<DatabasePartitionBase> Hanging(params DatabasePartitionBase[] p_More) => new DerivedFields().Hanging([s_Wall, s_Mesh, s_Sign, s_World, .. p_More], _ => null, _ => null,
            p_Mesh => p_Mesh == "sign_mesh" ? (new(-0.5f, -0.4f, -0.05f), new(0.5f, 0.4f, 0.05f)) : null);

        Assert.Equal(p_Hangs ? [s_Sign] : [], Hanging());
        // Another of it away from the wall, or in a prefab, wherever that is.
        Assert.Empty(Hanging(Placed("level/other", 50, true, (30, At(0, 1.5f, 0)))));
        Assert.Empty(Hanging(Placed("prefab", 60, false, (30, At(0, 1.5f, 0)))));
    }

    /// <summary>A lamp in a prefab turned a quarter, on its own in the world and with edges; and a mesh light only comes to by probes.</summary>
    [Fact]
    public void FindsWhereStaticLightFallsOnAMesh()
    {
        static fb.LinearTransform At(float p_X, bool p_Turned = false) => new()
        {
            right = p_Turned ? new() { z = -1 } : new() { x = 1 }, up = new() { y = 1 }, forward = p_Turned ? new() { x = 1 } : new() { z = 1 }, trans = new() { x = p_X },
        };
        DatabasePartitionBase Object(string p_Name, int p_Id, fb.EnlightenType p_Light, out DatabasePartitionBase p_Mesh, params fb.DataContainer[] p_More)
        {
            p_Mesh = Own(p_Name + "_mesh", Id(p_Id), new fb.RigidMeshAsset { Name = p_Name + "_mesh", EnlightenType = p_Light });
            var s_Model = new fb.StaticModelEntityData { Transform = At(0) };
            s_Model.Mesh.SetValue(Id(p_Id), p_Mesh.PrimaryInstance.InstanceId);
            var s_Blueprint = new fb.ObjectBlueprint { Name = p_Name };
            var s_Object = Own(p_Name, Id(p_Id + 1), [s_Blueprint, s_Model, .. p_More]);
            s_Blueprint.Object.SetValue(Id(p_Id + 1), s_Model.InstanceId);
            return s_Object;
        }
        DatabasePartitionBase Placing(int p_Id, fb.PrefabBlueprint p_Holder, params (DatabasePartitionBase Object, fb.LinearTransform At)[] p_Objects)
        {
            var s_References = p_Objects.Select(p_O => new fb.ReferenceObjectData
                { BlueprintTransform = p_O.At, Blueprint = new CtrRef<fb.Blueprint>(p_O.Object.PartitionGuid, p_O.Object.PrimaryInstance.InstanceId) }).ToList();
            var s_Partition3 = Own($"placing{p_Id}", Id(p_Id), s_References.Prepend<fb.DataContainer>(p_Holder).ToArray());
            s_References.ForEach(p_R => p_Holder.Objects.AddRef(new CtrRefBase(Id(p_Id), p_R.InstanceId)));
            return s_Partition3;
        }

        var s_Edges = new fb.EdgeModelComponentData();
        s_Edges.RigidMeshes.AddRef(new CtrRefBase(Id(10), new DataContainerId.Guid(Id(1))));
        var s_Lamp = Object("lamp", 10, fb.EnlightenType.EnlightenType_Static, out var s_LampMesh);
        var s_Broken = Object("broken", 20, fb.EnlightenType.EnlightenType_Static, out var s_BrokenMesh, s_Edges);
        var s_Barrel = Object("barrel", 30, fb.EnlightenType.EnlightenType_Dynamic, out var s_BarrelMesh);
        var s_Prefab = Placing(40, new fb.PrefabBlueprint(), (s_Lamp, At(2)));
        var s_World = Placing(50, new fb.SubWorldData(), (s_Prefab, At(100, true)), (s_Lamp, At(7)), (s_Broken, At(1)), (s_Barrel, At(1)));

        var s_Placed = new DerivedFields().LitPlacements([s_World, s_Prefab, s_Lamp, s_LampMesh, s_Broken, s_BrokenMesh, s_Barrel, s_BarrelMesh], _ => null, _ => null);
        Assert.All(s_Placed, p_P => Assert.Equal((Id(10), s_LampMesh.PrimaryInstance.InstanceId), (p_P.Partition, p_P.Mesh)));
        // Two along the prefab's own axis, which a quarter turn has point the other way along the world's third.
        Assert.Equal([new(100, 0, -2), new(7, 0, 0)], s_Placed.Select(p_P => p_P.Transform.Translation));
    }

    /// <summary>BF3 reads the type of a group's member without a check while it creates the level.</summary>
    [Fact]
    public void RefusesAGroupMemberWithoutItsType()
    {
        var s_Group = new fb.GameShared.StaticModelGroupEntityData { InstanceId = new DataContainerId.Guid(s_Primary) };
        s_Group.MemberDatas.Add(new() { InstanceCount = 2 });
        var s_Source = new Bf4 { Name = "level/group", PartitionGuid = s_Partition, PrimaryInstanceGuid = s_Primary };
        s_Source.InstanceMap.Add(s_Group.InstanceId, s_Group);

        var s_Conversion = Conversion();
        var s_Converted = s_Conversion.Convert(s_Source);
        Assert.Throws<System.IO.InvalidDataException>(() => s_Conversion.DeriveAcross([s_Converted]));
    }

    [Fact]
    public void IsTheTargetsInterface() =>
        Assert.IsType<DerivedFields>(EngineInterfaceRegistry.Create<IDerivedFields>(EngineType.Frostbite2_0));

    private static RimeLib.Serialization.Frostbite2_0.Ebx.DatabasePartition Own(string p_Name, GUID p_Guid, params fb.DataContainer[] p_Instances)
    {
        var s_Partition3 = new RimeLib.Serialization.Frostbite2_0.Ebx.DatabasePartition { Name = p_Name, PartitionGuid = p_Guid, PrimaryInstanceGuid = Id(1) };
        for (var i = 0; i < p_Instances.Length; ++i)
        {
            p_Instances[i].InstanceId = new DataContainerId.Guid(Id(i + 1));
            s_Partition3.InstanceMap.Add(Id(i + 1), p_Instances[i]);
        }
        return s_Partition3;
    }

    private static GUID Id(int p_Index) => new(Guid.Parse($"00000000-0000-0000-0000-{16 * p_Index:D12}"));

    /// <summary>BF4's effects play a light of their own; BF3's have an emitter with a particle that nobody sees for it.</summary>
    [Fact]
    public void MakesAnEffectsLightsIntoEmittersOfTheirOwn()
    {
        var s_Lamp = new fb.WorldRender.PointLightEntityData { InstanceId = new DataContainerId.Index(2), Color = new() { x = 6, y = 3, z = 2 }, Intensity = 5, Radius = 7 };
        fb.GameShared.LightEffectEntityData Effect(long p_Id, float p_Lifetime, bool p_Loops)
        {
            var s_Effect = new fb.GameShared.LightEffectEntityData { InstanceId = new DataContainerId.Index(p_Id), Lifetime = p_Lifetime, Looping = p_Loops, IntensityMin = 0.5f, IntensityMax = 1 };
            s_Effect.IntensityCurve = new() { x = 1, y = 2, z = 3, w = 4 };
            s_Effect.Light.SetValue(s_Partition, s_Lamp.InstanceId);
            return s_Effect;
        }

        fb.GameShared.LightEffectEntityData[] s_Effects = [Effect(3, 0.2f, false), Effect(4, 5, true), Effect(5, -1, false)];
        var s_Root = new fb.Entity.EffectEntityData { InstanceId = new DataContainerId.Index(1) };
        var s_Blueprint = new fb.Entity.EffectBlueprint { InstanceId = new DataContainerId.Guid(s_Primary) };
        s_Blueprint.Object.SetValue(s_Partition, s_Root.InstanceId);
        var s_Source = new Bf4 { Name = "fx/fire", PartitionGuid = s_Partition, PrimaryInstanceGuid = s_Primary };
        foreach (var s_Instance in new DataContainerBase[] { s_Blueprint, s_Root, s_Lamp }.Concat(s_Effects))
            s_Source.InstanceMap.Add(s_Instance.InstanceId, s_Instance);
        foreach (var s_Effect in s_Effects)
            s_Root.Components.AddRef(new CtrRefBase(s_Partition, s_Effect.InstanceId));

        var s_Conversion = PartitionConversion.Between(EngineType.Frostbite2013_2, EngineType.Frostbite2_0);
        var s_Converted = s_Conversion.Convert(s_Source);
        var s_Lights = EngineInterfaceRegistry.Create<IEffectLights>(EngineType.Frostbite2013_2).Of(s_Source);
        Assert.Equal(3, s_Lights.Count);
        foreach (var s_Light in s_Lights)
            s_Conversion.Light(s_Converted, s_Light);

        T Find<T>(CtrRefBase p_Ref) where T : class
        {
            Assert.Equal(s_Partition, p_Ref.PartitionGuid);
            return Assert.IsType<T>(s_Converted.Instances.Single(p_I => p_I.InstanceId.Equals(p_Ref.InstanceId)));
        }

        var s_Templates = Assert.IsType<fb.EffectEntityData>(s_Converted.Instances.Single(p_I => p_I is fb.EffectEntityData and not fb.EmitterEntityData)).Components
            .Select(p_C => Find<fb.EmitterTemplateData>(Find<fb.EmitterDocument>(Find<fb.EmitterEntityData>(p_C).Emitter).TemplateData)).ToList();
        Assert.Equal(3, s_Templates.Select(p_T => p_T.Name).Distinct().Count());
        Assert.All(s_Templates, p_T =>
        {
            Assert.True(p_T.ActAsPointLight);
            Assert.True(p_T.KillParticlesWithEmitter);
            Assert.Equal((30f, 15f, 10f, 7f), (p_T.PointLightColor.x, p_T.PointLightColor.y, p_T.PointLightColor.z, p_T.PointLightRadius));
            Assert.Equal((0.5f, 1f), (p_T.PointLightMinClamp, p_T.PointLightMaxClamp));
        });
        Assert.Equal([(0.2f, false, 1f, 4f), (5f, true, 1f, 4f), (1f, true, 0f, 4f)],
            s_Templates.Select(p_T => (p_T.Lifetime, p_T.RepeatParticleSpawning, p_T.PointLightIntensity.x, p_T.PointLightIntensity.w)));
        Assert.Equal([0.4f, 10000f, 10000f], s_Templates.Select(p_T => Find<fb.UpdateAgeData>(p_T.RootProcessor).Lifetime));
        Assert.All(s_Templates, p_T =>
        {
            var s_Chain = new System.Collections.Generic.List<fb.ProcessorData>();
            for (var s_Next = p_T.RootProcessor; !s_Next.IsNull(); s_Next = s_Chain[^1].NextProcessor)
                s_Chain.Add((fb.ProcessorData)s_Converted.Instances.Single(p_I => p_I.InstanceId.Equals(s_Next.InstanceId)));
            Assert.Equal(12, s_Chain.Count);
            Assert.All(s_Chain, p_P => Assert.True(p_P.Enable));
            Assert.Equal((0f, 0f), (s_Chain.OfType<fb.SpawnSpeedData>().Single().Speed, s_Chain.OfType<fb.SpawnSizeData>().Single().Size));
        });
    }

    /// <summary>BF3 has no entity for a box that only stops what runs into it, but objects with a mesh that is not drawn.</summary>
    [Fact]
    public void PlacesCollisionAsAnObjectThatIsNotDrawn()
    {
        var s_Part = new fb.WorldPartData();
        var s_World = Own("level/layer", Id(50), s_Part);
        var s_Hides = Own("a_mesh", Id(70), new fb.RigidMeshAsset { OccluderMeshEnable = true });
        var s_Mesh = Own("b_mesh", Id(80), new fb.RigidMeshAsset());
        Assert.Null(new DerivedFields().PlaceCollision(s_World, [s_World, s_Hides], "level/layer_boxes", Id(60)));

        var (s_Object, s_Resource) = new DerivedFields().PlaceCollision(s_World, [s_Mesh, s_Hides], "level/layer_boxes", Id(60))!.Value;
        T Find<T>(CtrRefBase p_Ref) where T : class
        {
            Assert.Equal(Id(60), p_Ref.PartitionGuid);
            return Assert.IsType<T>(s_Object.Instances.Single(p_I => p_I.InstanceId.Equals(p_Ref.InstanceId)));
        }

        var s_Blueprint = Assert.IsType<fb.ObjectBlueprint>(s_Object.PrimaryInstance);
        var s_Model = Find<fb.StaticModelEntityData>(s_Blueprint.Object);
        Assert.False(s_Model.Visible);
        Assert.Equal((Id(80), s_Mesh.PrimaryInstance.InstanceId), (s_Model.Mesh.PartitionGuid, s_Model.Mesh.InstanceId));
        var s_Physics = Find<fb.PhysicsEntityData>(s_Model.PhysicsData);
        Assert.Equal(s_Resource, Find<fb.HavokAsset>(Assert.Single(s_Physics.ScaledAssets)).Name);
        Assert.Equal([fb.RigidBodyType.RBTypeCollision, fb.RigidBodyType.RBTypeRaycast], s_Physics.RigidBodies.Select(p_B => Find<fb.RigidBodyData>(p_B).RigidBodyType));
        Assert.Single(Find<fb.PartComponentData>(Assert.Single(s_Model.Components)).HealthStates);

        var s_Placed = Assert.Single(s_World.Instances.OfType<fb.ReferenceObjectData>());
        Assert.Equal(s_Placed.InstanceId, Assert.Single(s_Part.Objects).InstanceId);
        Assert.Equal((Id(60), s_Blueprint.InstanceId), (s_Placed.Blueprint.PartitionGuid, s_Placed.Blueprint.InstanceId));
    }

    /// <summary>A server without network ids to give kicks whoever joins; BF4's levels do not say how many they need.</summary>
    [Fact]
    public void GivesALevelNetworkIds()
    {
        var s_Level = new fb.LevelData();
        new DerivedFields().Derive(Own("level", Id(50), s_Level), new ConversionReport());
        Assert.InRange(s_Level.MaxEntityBusNetworkCount, 4000u, 16383u - 512);
    }

    /// <summary>MP_Siege reads whether a match is competitive, a setting BF3 has not and crashes on.</summary>
    [Fact]
    public void LeavesOutSettingsTheGameLacks()
    {
        var s_Entity = new fb.SettingEntityData { BoolSettingName = "SyncedBFSettings.IsCompetitive", IntSettingName = "", FloatSettingName = "Nothing" };
        var s_Kept = new fb.SettingEntityData { BoolSettingName = "Server.VehicleSpawnAllowed" };
        new DerivedFields().Derive(Own("settings", Id(50), s_Entity, s_Kept), new ConversionReport());
        Assert.Equal("", s_Entity.BoolSettingName);
        Assert.Equal("", s_Entity.FloatSettingName);
        Assert.Equal("Server.VehicleSpawnAllowed", s_Kept.BoolSettingName);
    }

    /// <summary>BF3 fades a look by the distance to one area, so MP_Subbase's for ten rooms gets an object for each.</summary>
    [Fact]
    public void MeasuresTheDistanceToEachArea()
    {
        int Hash(string p_Name) => (int)RimeLib.Frostbite.Utils.HashQuick(p_Name);
        fb.SubWorldData s_World = new();
        fb.WorldPartData s_Part = new();
        fb.AreaProximityEntityData s_Near = new() { ProximityDistance = 2, AutoStart = true }, s_Single = new();
        fb.OBBData s_Hall = new(), s_Cellar = new(), s_Shed = new();
        fb.BoolEntityData s_Switch = new();
        fb.VisualEnvironmentReferenceObjectData s_Look = new();
        var s_Layer = Own("level/layer", Id(80), s_Part, s_Near, s_Single, s_Hall, s_Cellar, s_Shed, s_Switch, s_Look);
        var s_Level = Own("level", Id(90), s_World, new fb.WorldPartReferenceObjectData { Blueprint = new(Id(80), s_Part.InstanceId) });
        s_Part.Objects.AddRange(s_Layer.InstanceMap.Values.OfType<fb.GameObjectData>().Select(p_O => new CtrRef<fb.GameObjectData>(Id(80), p_O.InstanceId)));

        CtrRef<fb.DataContainer> To(DataContainerBase p_Object) => new(Id(80), p_Object.InstanceId);
        foreach (var (s_From, s_Area) in new[] { (s_Near, s_Hall), (s_Near, s_Cellar), (s_Near, s_Shed), (s_Single, s_Hall) })
            s_World.LinkConnections.Add(new fb.LinkConnection { Source = To(s_From), SourceFieldId = Hash("Geometry"), Target = To(s_Area) });
        s_World.PropertyConnections.Add(new fb.PropertyConnection { Source = To(s_Near), SourceFieldId = Hash("Out"), Target = To(s_Look), TargetFieldId = Hash("Visibility") });
        s_World.EventConnections.Add(new fb.EventConnection { Source = To(s_Switch), Target = To(s_Near), TargetEvent = new fb.EventSpec { Id = Hash("Disable") } });

        new DerivedFields().DeriveAcross([s_Level, s_Layer], _ => null, _ => null, new ConversionReport());

        var s_All = s_Layer.InstanceMap.Values.OfType<fb.AreaProximityEntityData>().Where(p_A => p_A != s_Single).ToList();
        var s_Largest = Assert.Single(s_Layer.InstanceMap.Values.OfType<fb.MathOpEntityData>());
        Assert.Equal(3, s_All.Count);
        Assert.All(s_All, p_A => Assert.Equal((2f, true), (p_A.ProximityDistance, p_A.AutoStart)));
        Assert.Equal([fb.MathOp.MathOp_Max, fb.MathOp.MathOp_Max], s_Largest.Operators);
        Assert.Equal((sbyte)fb.Realm.Realm_Client, s_Largest.IsPropertyConnectionTarget);

        // Each has one area, and is switched and read as the one object was.
        Assert.Equal(new[] { s_Hall, s_Cellar, s_Shed }.Select(p_A => p_A.InstanceId),
            s_All.Select(p_A => Assert.Single(s_World.LinkConnections, p_L => p_L.Source.InstanceId.Equals(p_A.InstanceId)).Target.InstanceId));
        Assert.Equal(s_All.Select(p_A => p_A.InstanceId), s_World.EventConnections.Select(p_C => p_C.Target.InstanceId));
        Assert.Equal(s_All.Select((p_A, p_I) => (p_A.InstanceId, Hash("Out"), Hash($"In{p_I}"))),
            s_World.PropertyConnections.Where(p_C => p_C.Target.InstanceId.Equals(s_Largest.InstanceId)).Select(p_C => (p_C.Source.InstanceId, p_C.SourceFieldId, p_C.TargetFieldId)));
        var s_Shown = Assert.Single(s_World.PropertyConnections, p_C => p_C.TargetFieldId == Hash("Visibility"));
        Assert.Equal((s_Largest.InstanceId, Hash("Out")), (s_Shown.Source.InstanceId, s_Shown.SourceFieldId));

        // The game creates only what the layer lists, and numbers it.
        var s_Numbers = s_Layer.InstanceMap.Values.OfType<fb.GameObjectData>().Select(p_O => p_O.IndexInBlueprint).ToList();
        Assert.Equal(s_Numbers.Count, s_Part.Objects.Count);
        Assert.Equal(s_Numbers.Count, s_Numbers.Distinct().Count());
        Assert.DoesNotContain(ushort.MaxValue, s_Numbers);
    }

    /// <summary>MP_Siege measures the distance to areas left out with their sound, and to ones a prefab gets from what places it.</summary>
    [Fact]
    public void FindsObjectsLinkedToNothing()
    {
        const int c_Geometry = 838548383;
        fb.LinkConnection Link(DatabasePartitionBase p_From, DataContainerBase p_Source, int p_Field, DatabasePartitionBase p_To, DataContainerBase p_Target, int p_Input = 0) => new()
        {
            Source = new CtrRef<fb.DataContainer>(p_From.PartitionGuid, p_Source.InstanceId), SourceFieldId = p_Field,
            Target = new CtrRef<fb.DataContainer>(p_To.PartitionGuid, p_Target.InstanceId), TargetFieldId = p_Input,
        };

        fb.AreaProximityEntityData s_Linked = new(), s_Alone = new(), s_Given = new();
        fb.OBBData s_Area = new();
        fb.InterfaceDescriptorData s_Interface = new();
        fb.LogicPrefabBlueprint s_Prefab = new();
        var s_Inner = Own("prefabs/inner", Id(60), s_Prefab, s_Interface, s_Given);
        s_Prefab.LinkConnections.Add(Link(s_Inner, s_Given, c_Geometry, s_Inner, s_Interface, 7));

        fb.LogicReferenceObjectData s_Placed = new() { Blueprint = new(s_Inner.PartitionGuid, s_Prefab.InstanceId) };
        fb.SubWorldData s_World = new();
        var s_Outer = Own("level", Id(70), s_World, s_Linked, s_Alone, s_Area, s_Placed);
        s_World.LinkConnections.Add(Link(s_Outer, s_Linked, c_Geometry, s_Outer, s_Area));

        Assert.Equal(new[] { UnlinkedObjects.Key(s_Inner.PartitionGuid, s_Given.InstanceId), UnlinkedObjects.Key(s_Outer.PartitionGuid, s_Alone.InstanceId) }.Order(),
            UnlinkedObjects.Find([s_Inner, s_Outer]).Keys.Order());
        s_World.LinkConnections.Add(Link(s_Outer, s_Placed, 7, s_Outer, s_Area));
        Assert.Equal(UnlinkedObjects.Key(s_Outer.PartitionGuid, s_Alone.InstanceId), Assert.Single(UnlinkedObjects.Find([s_Inner, s_Outer])).Key);

        foreach (var s_Object in new[] { s_Linked, s_Alone })
        {
            s_Object.AutoStart = true;
            s_World.EventConnections.Add(new fb.EventConnection
            {
                Source = new CtrRef<fb.DataContainer>(s_Outer.PartitionGuid, s_Placed.InstanceId), Target = new CtrRef<fb.DataContainer>(s_Outer.PartitionGuid, s_Object.InstanceId),
            });
        }

        foreach (var s_Object in new[] { s_Linked, s_Alone })
            s_World.PropertyConnections.Add(new fb.PropertyConnection { Source = new CtrRef<fb.DataContainer>(s_Outer.PartitionGuid, s_Object.InstanceId), SourceFieldId = 1 });

        UnlinkedObjects.Rest([s_Inner, s_Outer]);
        Assert.Equal([1, 193453899], s_World.PropertyConnections.Select(p_C => p_C.SourceFieldId));
        Assert.True(s_Linked.AutoStart);
        Assert.False(s_Alone.AutoStart);
        Assert.Equal(s_Linked.InstanceId, Assert.Single(s_World.EventConnections).Target.InstanceId);
    }

    /// <summary>The game walks the bones of MP_Siege's trees without end when it counts none.</summary>
    [Fact]
    public void GivesATreeItsBonePositions()
    {
        var s_Tree = new fb.VegetationTreeEntityData { Hierarchy = { -1, 0 } };
        s_Tree.BasePoseTransforms.Add(new fb.LinearTransform());
        s_Tree.BasePoseTransforms.Add(new fb.LinearTransform { trans = new fb.Vec3 { x = 1, y = 2, z = 3 } });
        new DerivedFields().Derive(Own("tree", Id(50), s_Tree), new ConversionReport());
        Assert.Equal([(0f, 0f, 0f), (1f, 2f, 3f)], s_Tree.BasePoseTranslations.Select(p_T => (p_T.x, p_T.y, p_T.z)));
    }

    /// <summary>The top of MP_Siege's ForestTree_L_03, whose crown BF3 threw 30 m away, and a tree as soft as BF3's own.</summary>
    [Theory]
    [InlineData(9.6f, 2.79f)]
    [InlineData(2, 2)]
    public void SoftensATreeThatWouldNotHoldStill(float p_Stiffness, float p_Expected)
    {
        var s_Tree = new fb.VegetationTreeEntityData { Hierarchy = { -1, 0, 1, 2 }, StemBoneCount = 3, StemStiffness = p_Stiffness, StemStiffnessSpread = 1, WindStem = p_Stiffness, BreakableJointThreshold = 0.25f };
        foreach (var s_Length in new[] { 0, 0.1f, 2.35f, 6.32f })
            s_Tree.BasePoseTransforms.Add(new fb.LinearTransform { trans = new fb.Vec3 { y = s_Length } });
        new DerivedFields().Derive(Own("tree", Id(50), s_Tree), new ConversionReport());
        Assert.Equal((p_Expected, p_Expected), (MathF.Round(s_Tree.StemStiffness, 2), MathF.Round(s_Tree.WindStem, 2)));
    }

    /// <summary>MP_Siege has such boxes in prefabs, whose objects BF3 numbers without a gap; what holds no objects gets none.</summary>
    [Fact]
    public void PlacesCollisionInAPrefab()
    {
        var s_Prefab = new fb.SpatialPrefabBlueprint();
        var s_Partition = Own("prefabs/storefronts", Id(50), s_Prefab);
        var s_Mesh = Own("b_mesh", Id(80), new fb.RigidMeshAsset());
        Assert.NotNull(new DerivedFields().PlaceCollision(s_Partition, [s_Mesh], "prefabs/boxes", Id(60)));
        var s_Placed = Assert.Single(s_Partition.Instances.OfType<fb.ReferenceObjectData>());
        Assert.Equal(s_Placed.InstanceId, Assert.Single(s_Prefab.Objects).InstanceId);
        Assert.Equal(0, s_Placed.IndexInBlueprint);
        Assert.Null(new DerivedFields().PlaceCollision(s_Mesh, [s_Mesh], "prefabs/boxes", Id(60)));
    }

    /// <summary>The ids MP_Prison connects its lamps (the event and the property), its bunk beds' parts and a pallet by.</summary>
    [Theory]
    [InlineData(41004, 10, 5, 0, "OnDestroyed")]
    [InlineData(41005, 10, 5, 0, "OnHealthState1")]
    [InlineData(-16736212, 10, 5, null, "OnDestroyed")]
    [InlineData(16778429, 302, 0, 1, "OnHealthState1")]
    [InlineData(9406, 302, 1, 0, "OnHealthState2")]
    [InlineData(-16768992, 7, 1, null, "OnDestroyed")]
    public void ReadsWhatAnIdOnAGroupIsOf(int p_Id, int p_Member, int p_Instance, int? p_Component, string p_Event) =>
        Assert.Equal(new GroupMember(p_Member, p_Instance, p_Component, (int)Frostbite.Utils.HashQuick(p_Event), p_Component == null ? (int)Frostbite.Utils.HashQuick("Enabled") : null), new RimeLib.Serialization.Frostbite2013_2.GroupMembers().Of(p_Id));

    /// <summary>
    /// BF3's groups fire no events: a lamp of two that switches a light off leaves the group with its neighbour, whose
    /// parts and network ids the next member moves up to. A member that only connects to another stays.
    /// </summary>
    [Fact]
    public void PlacesGroupMembersThatSwitchSomethingAsObjects()
    {
        const int c_Broken = 1160542806;
        var (s_Level, s_Lamps) = (Id(70), Id(80));
        CtrRef<fb.DataContainer> To(GUID p_Partition, DataContainerBase p_Instance) => new(p_Partition, p_Instance.InstanceId);

        var s_Lamp = new fb.ObjectBlueprint { Name = "Lamp" };
        var s_Type = new fb.StaticModelEntityData { NetworkInfo = new() { NetworkIdCount = 2 } };
        var s_Bulb = new fb.PartComponentData();
        var s_Interface = new fb.InterfaceDescriptorData();
        var s_LampPartition = Own("lamp", s_Lamps, s_Lamp, s_Type, s_Bulb, s_Interface);
        s_Lamp.Object.SetValue(s_Lamps, s_Type.InstanceId);
        s_Lamp.Descriptor.SetValue(s_Lamps, s_Interface.InstanceId);
        s_Type.Components.AddRef(new CtrRefBase(s_Lamps, s_Bulb.InstanceId));
        foreach (var s_Event in new[] { "OnHealthState1", "OnDestroyed" })
            s_Lamp.EventConnections.Add(new() { Source = To(s_Lamps, s_Bulb), Target = To(s_Lamps, s_Interface), SourceEvent = new() { Id = (int)Frostbite.Utils.HashQuick(s_Event) }, TargetEvent = new() { Id = c_Broken } });

        var s_World = new fb.SubWorldData();
        var s_Group = new fb.StaticModelGroupEntityData { NetworkIdCount = 10 };
        var s_Physics = new fb.PhysicsEntityData();
        var s_Asset = new fb.GroupHavokAsset { Name = "Level/Group_Physics" };
        var s_Light = new fb.ReferenceObjectData();
        var s_Partition3 = Own("level", s_Level, s_World, s_Group, s_Physics, s_Asset, s_Light);
        foreach (var s_Object in new fb.GameObjectData[] { s_Group, s_Light })
            s_World.Objects.AddRef(new CtrRefBase(s_Level, s_Object.InstanceId));
        s_Group.PhysicsData.SetValue(s_Level, s_Physics.InstanceId);
        s_Physics.Asset.SetValue(s_Level, s_Asset.InstanceId);
        foreach (var (s_First, s_Parts, s_Ids) in new[] { (0u, 2u, 0u), (4u, 3u, 4u), (10u, 1u, 8u) })
            s_Group.MemberDatas.Add(new()
            {
                InstanceCount = 2, PhysicsPartCountPerInstance = s_Parts, PhysicsPartRange = new() { First = s_First, Last = s_First + 2 * s_Parts - 1 },
                NetworkIdCountPerInstance = s_Ids == 8 ? 1u : 2u, NetworkIdRange = new() { First = s_Ids, Last = s_Ids + (s_Ids == 8 ? 1u : 3u) },
                MemberType = new CtrRef<fb.GamePhysicsEntityData>(s_Lamps, s_Type.InstanceId),
            });

        static int Of(int p_Member, int p_Instance, int p_Slot, uint p_Component = 0) => (int)(p_Component << 24 | (uint)p_Instance << 13 | (uint)(p_Member + 1) << 2 | (uint)p_Slot);
        void Connect(DataContainerBase p_From, int p_Event, DataContainerBase p_To, int p_Input) =>
            s_World.EventConnections.Add(new() { Source = To(s_Level, p_From), Target = To(s_Level, p_To), SourceEvent = new() { Id = p_Event }, TargetEvent = new() { Id = p_Input }, TargetType = fb.EventConnectionTargetType.EventConnectionTargetType_Client });
        Connect(s_Group, Of(1, 1, 1), s_Light, 1000);
        Connect(s_Group, Of(1, 1, 0), s_Light, 1000);
        Connect(s_Group, Of(1, 1, 0), s_Light, 1001);
        Connect(s_Group, Of(0, 0, 0), s_Group, Of(2, 0, 0, 0xFF));
        s_World.PropertyConnections.Add(new() { Source = To(s_Level, s_Light), Target = To(s_Level, s_Group), SourceFieldId = 1000, TargetFieldId = Of(1, 1, 0, 0xFF) });

        var s_Log = new System.Collections.Generic.List<string>();
        var s_Places = new[] { 0, 2, 4, 7, 10, 11 }.ToDictionary(p_P => p_P, p_P => new PartPlacement(new(0, 0, 1), new(0, 1, 0), new(-1, 0, 0), new(p_P, 5, 6), p_P < 4 ? 2 : 1));
        var s_Taken = new DerivedFields().PlaceMembers([s_LampPartition, s_Partition3], _ => null, new RimeLib.Serialization.Frostbite2013_2.GroupMembers().Of,
            p_Name => p_Name == s_Asset.Name ? s_Places : null, s_Log.Add);

        Assert.Equal([new PartSpan(4, 6)], s_Taken[s_Asset.Name]);
        Assert.Equal([(0u, 3u, 0u, 3u), (4u, 5u, 4u, 5u)], s_Group.MemberDatas.Select(p_M => (p_M.PhysicsPartRange.First, p_M.PhysicsPartRange.Last, p_M.NetworkIdRange.First, p_M.NetworkIdRange.Last)));
        Assert.Equal(6u, s_Group.NetworkIdCount);

        var s_Placed = s_World.Objects.Skip(2).Select(p_O => Assert.IsType<fb.ReferenceObjectData>(s_Partition3.Instances.Single(p_I => p_I.InstanceId.Equals(p_O.InstanceId)))).ToList();
        Assert.Equal([4f, 7f], s_Placed.Select(p_P => p_P.BlueprintTransform.trans.x));
        Assert.All(s_Placed, p_P => Assert.Equal((s_Lamp.InstanceId, 1f, true), (p_P.Blueprint.InstanceId, p_P.BlueprintTransform.right.z, p_P.CastSunShadowEnable)));
        Assert.Equal([0, 1, 2, 3], new fb.GameObjectData[] { s_Group, s_Light, s_Placed[0], s_Placed[1] }.Select(p_O => (int)p_O.IndexInBlueprint));

        // What the second lamp's two events were to each input is one; the connection within the group is as it was.
        Assert.Equal([(s_Group.InstanceId, Of(0, 0, 0), Of(2, 0, 0, 0xFF)), (s_Placed[1].InstanceId, c_Broken, 1000), (s_Placed[1].InstanceId, c_Broken, 1001)],
            s_World.EventConnections.Select(p_C => (p_C.Source.InstanceId, p_C.SourceEvent.Id, p_C.TargetEvent.Id)));
        // The lamp that is switched stays switched.
        var s_Switch = Assert.Single(s_World.PropertyConnections);
        Assert.Equal((s_Light.InstanceId, 1000, s_Placed[1].InstanceId, (int)Frostbite.Utils.HashQuick("Enabled")), (s_Switch.Source.InstanceId, s_Switch.SourceFieldId, s_Switch.Target.InstanceId, s_Switch.TargetFieldId));
        Assert.Equal([3, 2], s_Placed.Select(p_P => (int)p_P.IsPropertyConnectionTarget));
        Assert.Equal(2, s_Log.Count);

        // A group whose lamps do not give the event out, or have no place known, is left as it is.
        Connect(s_Group, Of(1, 0, 2), s_Light, 1000);
        Assert.Empty(new DerivedFields().PlaceMembers([s_LampPartition, s_Partition3], _ => null, new RimeLib.Serialization.Frostbite2013_2.GroupMembers().Of,
            _ => new[] { 0, 2, 4, 5 }.ToDictionary(p_P => p_P, p_P => s_Places[4]), s_Log.Add));
        Assert.Empty(new DerivedFields().PlaceMembers([s_LampPartition, s_Partition3], _ => null, new RimeLib.Serialization.Frostbite2013_2.GroupMembers().Of, _ => null, s_Log.Add));
        Assert.Equal((2, 4), (s_Group.MemberDatas.Count, s_World.Objects.Count));

        // Events into a member are told, and stay.
        Connect(s_Light, 1000, s_Group, Of(0, 0, 0, 0xFF));
        s_Log.Clear();
        new DerivedFields().PlaceMembers([s_LampPartition, s_Partition3], _ => null, new RimeLib.Serialization.Frostbite2013_2.GroupMembers().Of, _ => null, s_Log.Add);
        Assert.Contains(s_Log, p_L => p_L.Contains("1 event(s) from outside"));
        Assert.Contains(s_World.EventConnections, p_C => p_C.Source.InstanceId.Equals(s_Light.InstanceId));

        // A group whose every member is switched goes.
        s_Group.MemberDatas.RemoveAt(0);
        s_World.EventConnections.Clear();
        s_World.PropertyConnections.Add(new() { Source = To(s_Level, s_Light), Target = To(s_Level, s_Group), SourceFieldId = 1000, TargetFieldId = Of(0, 1, 0, 0xFF) });
        Assert.Empty(new DerivedFields().PlaceMembers([s_LampPartition, s_Partition3], _ => null, new RimeLib.Serialization.Frostbite2013_2.GroupMembers().Of,
            _ => new[] { 4, 5 }.ToDictionary(p_P => p_P, p_P => s_Places[4]), s_Log.Add));
        Assert.DoesNotContain(s_World.Objects, p_O => p_O.InstanceId.Equals(s_Group.InstanceId));
        Assert.Equal(2, s_World.PropertyConnections.Count);
        Assert.Equal(5, s_World.Objects.Count);
    }

    /// <summary>
    /// BF4 gives a dynamic model its part as a component, a hung lamp a light in it too; BF3 holds the part in Part, and
    /// the light becomes the model's own component, which a newer VU deletes with it.
    /// </summary>
    [Fact]
    public void HoldsADynamicModelsPartInPartAndKeepsOnlyItsLight()
    {
        var s_Guid = new GUID(Guid.Parse("00000000-0000-0000-0000-000000004000"));
        var s_Light = new fb.GameShared.LightComponentData { InstanceId = new DataContainerId.Index(4) };
        var s_Part = new fb.GameShared.PartComponentData { InstanceId = new DataContainerId.Index(3) };
        s_Part.Components.Add(new CtrRef<fb.Entity.GameObjectData>(s_Guid, s_Light.InstanceId));
        var s_Model = new fb.GameShared.DynamicModelEntityData { InstanceId = new DataContainerId.Index(2) };
        s_Model.Components.Add(new CtrRef<fb.Entity.GameObjectData>(s_Guid, s_Part.InstanceId));
        var s_Blueprint = new fb.Entity.ObjectBlueprint { InstanceId = new DataContainerId.Guid(s_Guid) };
        s_Blueprint.Object.SetValue(s_Guid, s_Model.InstanceId);
        var s_Source = new Bf4 { Name = "objects/lamp", PartitionGuid = s_Guid, PrimaryInstanceGuid = s_Guid };
        foreach (var s_Instance in new DataContainerBase[] { s_Blueprint, s_Model, s_Part, s_Light })
            s_Source.InstanceMap.Add(s_Instance.InstanceId, s_Instance);

        var s_Conversion = Conversion();
        var s_Converted = s_Conversion.Convert(s_Source);

        var s_Held = s_Converted.Instances.OfType<fb.DynamicModelEntityData>().Single();
        var s_HeldLight = Assert.IsType<fb.LightComponentData>(s_Converted.Instances.Single(p_I => p_I.InstanceId.Equals(Assert.Single(s_Held.Components).InstanceId)));
        Assert.Equal(1, s_Held.RuntimeComponentCount);
        Assert.Equal(1, s_HeldLight.IndexInBlueprint);
        var s_HeldPart = Assert.IsType<fb.PartComponentData>(s_Converted.Instances.Single(p_I => p_I.InstanceId.Equals(s_Held.Part.InstanceId)));
        Assert.Empty(s_HeldPart.Components);
        Assert.Equal(ushort.MaxValue, s_HeldPart.IndexInBlueprint);
        Assert.DoesNotContain(s_Conversion.Report.Underived.Keys, p_K => p_K.Contains("LightComponentData"));
    }

    /// <summary>BF4 places a lamp and links a hinge to it; BF3 places the lamp, and its physics resource holds the hinge.</summary>
    [Fact]
    public void TakesAHingeOutOfAPrefabIntoTheSpaceOfItsObject()
    {
        var s_Lamp = new GUID(Guid.Parse("00000000-0000-0000-0000-000000001000"));
        var s_Prefab = new GUID(Guid.Parse("00000000-0000-0000-0000-000000002000"));
        var s_LampPhysics = new GUID(Guid.Parse("00000000-0000-0000-0000-000000003000"));
        var s_Asset = new fb.Physics.HavokAsset { InstanceId = new DataContainerId.Guid(s_LampPhysics), Name = "Lights/Lamp_Physics" };
        var s_AssetPartition = new Bf4 { Name = "lights/lamp_physics", PartitionGuid = s_LampPhysics, PrimaryInstanceGuid = s_LampPhysics };
        s_AssetPartition.InstanceMap.Add(s_Asset.InstanceId, s_Asset);
        var s_Physics = new fb.Physics.PhysicsEntityData { InstanceId = new DataContainerId.Index(2) };
        s_Physics.Asset.SetValue(s_LampPhysics, s_Asset.InstanceId);
        var s_Model = new fb.GameShared.DynamicModelEntityData { InstanceId = new DataContainerId.Index(3) };
        s_Model.PhysicsData.SetValue(s_Lamp, s_Physics.InstanceId);
        var s_Blueprint = new fb.Entity.ObjectBlueprint { InstanceId = new DataContainerId.Guid(s_Lamp) };
        s_Blueprint.Object.SetValue(s_Lamp, s_Model.InstanceId);
        var s_Object = new Bf4 { Name = "lights/lamp", PartitionGuid = s_Lamp, PrimaryInstanceGuid = s_Lamp };
        foreach (var s_Instance in new DataContainerBase[] { s_Blueprint, s_Physics, s_Model })
            s_Object.InstanceMap.Add(s_Instance.InstanceId, s_Instance);

        // The lamp is turned a quarter about the vertical: its right is the prefab's forward.
        var s_Placed = new fb.Entity.ReferenceObjectData();
        s_Placed.Blueprint.SetValue(s_Lamp, s_Blueprint.InstanceId);
        s_Placed.BlueprintTransform = new() { right = new() { z = 1 }, up = new() { y = 1 }, forward = new() { x = -1 }, trans = new() { x = 5, y = 1 } };
        var s_Hinge = new fb.Physics.PhysicsHingeConstraintData { HasLimits = true, MinAngle = -35, MaxAngle = 35 };
        s_Hinge.Transform = new() { right = new() { z = 1 }, up = new() { y = 1 }, forward = new() { x = -1 }, trans = new() { x = 5, y = 3, z = 0.5f } };
        var s_Holder = new fb.Entity.PrefabBlueprint();
        // The hinge comes first, as in Locker's hung lamps, so taking it leaves a gap before the lamp.
        var s_Source = Prefab(s_Prefab, s_Holder, s_Hinge, s_Placed);
        var s_Link = new fb.Core.LinkConnection();
        s_Link.Source.SetValue(s_Prefab, s_Hinge.InstanceId);
        s_Link.Target.SetValue(s_Prefab, s_Placed.InstanceId);
        s_Holder.LinkConnections.Add(s_Link);

        var s_Conversion = Conversion();
        DatabasePartitionBase[] s_Converted = [s_Conversion.Convert(s_Source), s_Conversion.Convert(s_Object), s_Conversion.Convert(s_AssetPartition)];
        s_Conversion.DeriveAcross(s_Converted);
        var s_Taken = Assert.Single(s_Conversion.TakeHinges(s_Converted));

        Assert.Equal("Lights/Lamp_Physics", s_Taken.Asset);
        Assert.Equal(new System.Numerics.Vector3(0.5f, 2, 0), s_Taken.Pivot);
        Assert.Equal(System.Numerics.Vector3.UnitX, s_Taken.Axis);
        Assert.Equal((-35, 35), s_Taken.Limits);
        Assert.Equal(0, Assert.IsType<fb.ReferenceObjectData>(s_Converted[0].Instances.Single(p_I => p_I is fb.GameObjectData)).IndexInBlueprint);
        Assert.Single(((fb.PrefabBlueprint)s_Converted[0].PrimaryInstance).Objects);
        Assert.DoesNotContain(s_Conversion.Report.Underived.Keys, p_K => p_K.StartsWith("PhysicsHinge"));

        // Another lamp's hinge comes out of another placement, so not to the last digit the same.
        Assert.True(s_Taken.HangsAs(s_Taken with { Pivot = s_Taken.Pivot + new System.Numerics.Vector3(1e-6f, 0, 0) }));
        Assert.False(s_Taken.HangsAs(s_Taken with { Pivot = s_Taken.Pivot + System.Numerics.Vector3.UnitY }));
        Assert.False(s_Taken.HangsAs(s_Taken with { Limits = null }));
    }

    /// <summary>A debris cluster's physics gives out its parts by their place in a list, in a resource that is no other object's.</summary>
    [Fact]
    public void ListsTheAssetsOfADebrisClusterAsPartLists()
    {
        static Bf4 Object(int p_Id, DataContainerBase p_Object, CtrRefBase p_Physics, fb.Physics.HavokAsset p_Asset)
        {
            var s_Id = new GUID(Guid.Parse($"00000000-0000-0000-0000-{p_Id:D12}"));
            var s_Physics = new fb.Physics.PhysicsEntityData { InstanceId = new DataContainerId.Index(2), MovableParts = true };
            s_Physics.Asset.SetValue(((DataContainerId.Guid)p_Asset.InstanceId).Id, p_Asset.InstanceId);
            p_Object.InstanceId = new DataContainerId.Guid(s_Id);
            p_Physics.SetValue(s_Id, s_Physics.InstanceId);
            var s_Partition4 = new Bf4 { Name = $"props/object_{p_Id}", PartitionGuid = s_Id, PrimaryInstanceGuid = s_Id };
            s_Partition4.InstanceMap.Add(p_Object.InstanceId, p_Object);
            s_Partition4.InstanceMap.Add(s_Physics.InstanceId, s_Physics);
            return s_Partition4;
        }

        static (Bf4 Partition, fb.Physics.HavokAsset Asset) Asset(int p_Id)
        {
            var s_Id = new GUID(Guid.Parse($"00000000-0000-0000-0000-{p_Id:D12}"));
            var s_Asset = new fb.Physics.HavokAsset { InstanceId = new DataContainerId.Guid(s_Id), Name = $"Props/Asset_{p_Id}" };
            var s_Partition4 = new Bf4 { Name = s_Asset.Name.ToLowerInvariant(), PartitionGuid = s_Id, PrimaryInstanceGuid = s_Id };
            s_Partition4.InstanceMap.Add(s_Asset.InstanceId, s_Asset);
            return (s_Partition4, s_Asset);
        }

        var (s_ClusterAsset, s_ModelAsset) = (Asset(1000), Asset(2000));
        var s_Cluster = new fb.Debris.DebrisClusterData { RuntimeClusterLifetime = 120 };
        var s_Model = new fb.GameShared.DynamicModelEntityData();
        var s_ClusterPartition = Object(3000, s_Cluster, s_Cluster.PhysicsData, s_ClusterAsset.Asset);
        var s_ModelPartition = Object(4000, s_Model, s_Model.PhysicsData, s_ModelAsset.Asset);

        var s_Conversion = PartitionConversion.Between(EngineType.Frostbite2013_2, EngineType.Frostbite2_0);
        var s_Converted = new[] { s_ClusterPartition, s_ModelPartition, s_ClusterAsset.Partition, s_ModelAsset.Partition }.Select(p_P => s_Conversion.Convert(p_P)).ToList();

        Assert.Equal(["Props/Asset_1000"], s_Conversion.PartListAssets(s_Converted));
        Assert.Equal(120, ((fb.DebrisClusterData)s_Converted[0].PrimaryInstance).ClusterLifetime);
        var s_Physics = s_Converted.Take(2).Select(p_P => p_P.Instances.OfType<fb.PhysicsEntityData>().Single()).ToList();
        Assert.Equal([(true, false), (false, true)], s_Physics.Select(p_P => (p_P.EncapsulatePartsInLists, p_P.MovableParts)));

        s_Physics[1].ScaledAssets[0].SetValue(s_Physics[0].ScaledAssets[0].PartitionGuid, s_Physics[0].ScaledAssets[0].InstanceId);
        Assert.Throws<System.IO.InvalidDataException>(() => s_Conversion.PartListAssets(s_Converted));
    }

    /// <summary>What Frostbite 2 lacks of a level's logic: a sequence that waits for its start, the event to the last health state.</summary>
    [Fact]
    public void MakesUpForTheLogicTheGameLacks()
    {
        static int Hash(string p_Name) => (int)RimeLib.Frostbite.Utils.HashQuick(p_Name);
        var (s_Prefab, s_Post) = (new fb.LogicPrefabBlueprint(), new fb.ReferenceObjectData());
        var (s_Doors, s_AtOnce) = (new fb.SyncedSequenceEntityData { SequenceLength = 2000 }, new fb.SyncedSequenceEntityData { SequenceLength = 2000 });
        s_AtOnce.Events.Add(new fb.SequenceEventData { Time = 0 });
        var s_Partition = Own("levels/logic", Id(90), [s_Prefab, s_Doors, s_AtOnce, s_Post]);
        CtrRef<fb.DataContainer> To(fb.DataContainer p_Instance) => new(Id(90), p_Instance.InstanceId);
        s_Prefab.EventConnections.Add(new fb.EventConnection { Source = To(s_Doors), Target = To(s_Post), SourceEvent = new fb.EventSpec { Id = Hash("OnStarted") }, TargetEvent = new fb.EventSpec { Id = Hash("MoveToLastHealthState") } });

        new DerivedFields().Derive(s_Partition, new ConversionReport());

        Assert.Equal((-500, 0), (s_Doors.SequenceStartTime, s_AtOnce.SequenceStartTime));
        Assert.Single(s_Prefab.EventConnections, p_E => p_E.TargetEvent.Id == Hash("MoveToNextHealthState"));
        Assert.DoesNotContain(s_Prefab.EventConnections, p_E => p_E.TargetEvent.Id == Hash("MoveToLastHealthState"));
    }

    /// <summary>What a prefab gives out just as it takes it in is taken from where the prefab takes it.</summary>
    [Fact]
    public void TakesWhatPassesThroughAPrefabFromItsSource()
    {
        var (s_Door, s_Interface) = (new fb.PrefabBlueprint(), new fb.InterfaceDescriptorData());
        var s_Inner = Own("props/door", Id(92), [s_Door, s_Interface]);
        s_Door.Descriptor.SetValue(Id(92), s_Interface.InstanceId);
        s_Door.PropertyConnections.Add(new fb.PropertyConnection { Source = new(Id(92), s_Interface.InstanceId), Target = new(Id(92), s_Interface.InstanceId), SourceFieldId = 5, TargetFieldId = 1001 });

        var (s_World, s_Switch, s_Placed, s_Frame) = (new fb.PrefabBlueprint(), new fb.BoolEntityData(), new fb.ReferenceObjectData(), new fb.ReferenceObjectData());
        var s_Outer = Own("levels/floor", Id(93), [s_World, s_Switch, s_Placed, s_Frame]);
        s_Placed.Blueprint.SetValue(Id(92), s_Door.InstanceId);
        CtrRef<fb.DataContainer> To(fb.DataContainer p_Instance) => new(Id(93), p_Instance.InstanceId);
        s_World.PropertyConnections.Add(new fb.PropertyConnection { Source = To(s_Switch), Target = To(s_Placed), SourceFieldId = 7, TargetFieldId = 5 });
        s_World.PropertyConnections.Add(new fb.PropertyConnection { Source = To(s_Placed), Target = To(s_Frame), SourceFieldId = 1001, TargetFieldId = 5 });

        new DerivedFields().DeriveAcross([s_Inner, s_Outer], _ => null, _ => null, new ConversionReport());

        Assert.Equal((s_Switch.InstanceId, 7), (s_World.PropertyConnections[1].Source.InstanceId, s_World.PropertyConnections[1].SourceFieldId));
    }

    /// <summary>The server says where a door is that synced sequences move, and a number counts who is in the trigger that opens it.</summary>
    [Fact]
    public void OpensAnAutomaticDoorForEveryone()
    {
        static int Hash(string p_Name) => (int)RimeLib.Frostbite.Utils.HashQuick(p_Name);
        var (s_Prefab, s_Open, s_Selector, s_Door, s_Sound) = (new fb.PrefabBlueprint(), new fb.SyncedSequenceEntityData(), new fb.TransformSelectorEntityData(), new fb.ReferenceObjectData(), new fb.SoundEntityData());
        var (s_Trigger, s_Players, s_Still) = (new fb.GeometryTriggerEntityData(), new fb.SyncedIntEntityData(), new fb.TransformSelectorEntityData());
        var s_Partition = Own("props/door", Id(94), [s_Prefab, s_Open, s_Selector, s_Door, s_Sound, s_Trigger, s_Players, s_Still]);
        CtrRef<fb.DataContainer> To(fb.DataContainer p_Instance) => new(Id(94), p_Instance.InstanceId);
        void Connect(fb.DataContainer p_Source, string p_From, fb.DataContainer p_Target, string p_To) =>
            s_Prefab.PropertyConnections.Add(new fb.PropertyConnection { Source = To(p_Source), Target = To(p_Target), SourceFieldId = Hash(p_From), TargetFieldId = Hash(p_To) });
        Connect(s_Open, "Open", s_Selector, "In1");
        Connect(s_Selector, "Out", s_Door, "BlueprintTransform");
        Connect(s_Selector, "Out", s_Sound, "Transform");
        Connect(s_Trigger, "NumPlayersInside", s_Players, "In");
        Connect(s_Still, "Out", s_Door, "Transform");

        new DerivedFields().Derive(s_Partition, new ConversionReport());

        var (s_Synced, s_Count) = (Assert.Single(s_Partition.Instances.OfType<fb.SyncedTransformEntityData>()), Assert.Single(s_Partition.Instances.OfType<fb.IntEntityData>()));
        Assert.True(s_Synced.Interpolate);
        Assert.Equal(1, s_Count.IncDecValue);
        Assert.Equal(new[]
        {
            (s_Open.InstanceId, Hash("Open"), s_Selector.InstanceId, Hash("In1")),
            (s_Synced.InstanceId, Hash("Out"), s_Door.InstanceId, Hash("BlueprintTransform")),
            (s_Selector.InstanceId, Hash("Out"), s_Sound.InstanceId, Hash("Transform")),
            (s_Count.InstanceId, Hash("Value"), s_Players.InstanceId, Hash("In")),
            (s_Still.InstanceId, Hash("Out"), s_Door.InstanceId, Hash("Transform")),
            (s_Selector.InstanceId, Hash("Out"), s_Synced.InstanceId, Hash("In")),
        }, s_Prefab.PropertyConnections.Select(p_C => (p_C.Source.InstanceId, p_C.SourceFieldId, p_C.Target.InstanceId, p_C.TargetFieldId)));
        Assert.Equal(new[] { (Hash("OnEnter"), Hash("Increment")), (Hash("OnLeave"), Hash("Decrement")) }, s_Prefab.EventConnections.Select(p_E => (p_E.SourceEvent.Id, p_E.TargetEvent.Id)));
        Assert.All(s_Prefab.EventConnections, p_E => Assert.Equal((s_Trigger.InstanceId, s_Count.InstanceId), (p_E.Source.InstanceId, p_E.Target.InstanceId)));
        // A client creates what the server sends it of the objects its registry names, and crashes at any other.
        var s_Registry = new fb.RegistryContainer();
        new RegistryContainerBuilder().Add(s_Registry, s_Partition);
        Assert.Equal(new[] { s_Open.InstanceId, s_Players.InstanceId, s_Synced.InstanceId }.ToHashSet(), s_Registry.EntityRegistry.Select(p_R => p_R.InstanceId).ToHashSet());
        Assert.Single(new RegistryRules().GetEntries(s_Partition.Instances.ToList(), _ => null), p_E => p_E.Kind == "RegistryContainer.EntityRegistry" && p_E.Entry.InstanceId.Equals(s_Synced.InstanceId));
        Assert.All(new fb.GameObjectData[] { s_Synced, s_Count }, p_O => Assert.NotEqual(ushort.MaxValue, p_O.IndexInBlueprint));
    }

    /// <summary>An object with an interface is switched through it, on by default.</summary>
    [Fact]
    public void PassesTheSwitchThroughAnInterface()
    {
        var (s_Blueprint, s_Model, s_Interface) = (new fb.ObjectBlueprint(), new fb.StaticModelEntityData { Enabled = true }, new fb.InterfaceDescriptorData());
        var s_Partition = Own("frame", Id(91), s_Blueprint, s_Model, s_Interface);
        s_Blueprint.Object.SetValue(Id(91), s_Model.InstanceId);
        s_Blueprint.Descriptor.SetValue(Id(91), s_Interface.InstanceId);

        new DerivedFields().Derive(s_Partition, new ConversionReport());

        var s_Enabled = (int)RimeLib.Frostbite.Utils.HashQuick("Enabled");
        Assert.Equal((s_Enabled, "Boolean True"), Assert.Single(s_Interface.Fields) is var s_Field ? (s_Field.Id, s_Field.Value) : default);
        var s_Passed = Assert.Single(s_Blueprint.PropertyConnections);
        Assert.Equal((s_Interface.InstanceId, s_Enabled, s_Model.InstanceId, s_Enabled), (s_Passed.Source.InstanceId, s_Passed.SourceFieldId, s_Passed.Target.InstanceId, s_Passed.TargetFieldId));
    }

    /// <summary>A ladder is told from other models by its component.</summary>
    [Fact]
    public void FindsThePhysicsOfLadders()
    {
        DatabasePartitionBase Model(int p_Id, fb.DataContainer p_Component)
        {
            var (s_Entity, s_Physics, s_Asset) = (new fb.StaticModelEntityData(), new fb.PhysicsEntityData(), new fb.HavokAsset { Name = $"Props/Asset_{p_Id}" });
            var s_Partition = Own($"props/object_{p_Id}", Id(p_Id), s_Entity, s_Physics, s_Asset, p_Component);
            s_Entity.PhysicsData.SetValue(Id(p_Id), s_Physics.InstanceId);
            s_Entity.Components.AddRef(new CtrRefBase(Id(p_Id), p_Component.InstanceId));
            s_Physics.ScaledAssets.AddRef(new CtrRefBase(Id(p_Id), s_Asset.InstanceId));
            return s_Partition;
        }

        Assert.Equal(["Props/Asset_70"], new DerivedFields().LadderAssets([Model(70, new fb.LadderComponentData()), Model(80, new fb.PartComponentData())], _ => null));
    }

    /// <summary>A static model placed at a scale takes a physics asset made at it; one inside a scaled prefab, one at both scales.</summary>
    [Fact]
    public void GivesAStaticModelAPhysicsAssetForEachScaleItIsPlacedAt()
    {
        var s_Box = new GUID(Guid.Parse("00000000-0000-0000-0000-000000001000"));
        var s_Inner = new GUID(Guid.Parse("00000000-0000-0000-0000-000000002000"));
        var s_Outer = new GUID(Guid.Parse("00000000-0000-0000-0000-000000003000"));
        var s_Asset = new fb.Physics.HavokAsset { InstanceId = new DataContainerId.Index(1), Name = "Props/Box_Physics" };
        var s_Physics = new fb.Physics.PhysicsEntityData { InstanceId = new DataContainerId.Index(2) };
        s_Physics.Asset.SetValue(s_Box, s_Asset.InstanceId);
        var s_Model = new fb.GameShared.StaticModelEntityData { InstanceId = new DataContainerId.Index(3) };
        s_Model.PhysicsData.SetValue(s_Box, s_Physics.InstanceId);
        var s_Blueprint = new fb.Entity.ObjectBlueprint { InstanceId = new DataContainerId.Guid(s_Box) };
        s_Blueprint.Object.SetValue(s_Box, s_Model.InstanceId);
        var s_Object = new Bf4 { Name = "props/box", PartitionGuid = s_Box, PrimaryInstanceGuid = s_Box };
        foreach (var s_Instance in new DataContainerBase[] { s_Blueprint, s_Asset, s_Physics, s_Model })
            s_Object.InstanceMap.Add(s_Instance.InstanceId, s_Instance);

        static fb.Entity.ReferenceObjectData Place(GUID p_Blueprint, float p_Scale)
        {
            var s_Placed = new fb.Entity.ReferenceObjectData { BlueprintTransform = new() { right = new() { z = p_Scale }, up = new() { y = p_Scale }, forward = new() { x = -p_Scale } } };
            s_Placed.Blueprint.SetValue(p_Blueprint, new DataContainerId.Guid(p_Blueprint));
            return s_Placed;
        }

        System.Collections.Generic.List<DatabasePartitionBase> Converted(PartitionConversion p_Conversion) => new[]
        {
            s_Object, Prefab(s_Inner, new fb.Entity.PrefabBlueprint(), Place(s_Box, 0.1f), Place(s_Box, 0.1f), Place(s_Box, 1)),
            Prefab(s_Outer, new fb.Entity.PrefabBlueprint(), Place(s_Inner, 1), Place(s_Inner, 2)),
        }.Select(p_Conversion.Convert).ToList();

        var s_Conversion = Conversion();
        var s_Converted = Converted(s_Conversion);
        Assert.Equal([("Props/Box_Physics", "Props/Box_Physics_Scale0.1", 0.1f), ("Props/Box_Physics", "Props/Box_Physics_Scale0.2", 0.2f), ("Props/Box_Physics", "Props/Box_Physics_Scale2", 2f)],
            s_Conversion.ScaleAssets(s_Converted, null, _ => true).Select(p_S => (p_S.Asset, p_S.Name, p_S.Scale)));
        var s_Assets = s_Converted[0].Instances.OfType<fb.PhysicsEntityData>().Single().ScaledAssets.Select(p_A => (fb.HavokAsset)s_Converted[0].FindInstance(p_A.InstanceId)!).ToList();
        Assert.Equal([1f, 0.1f, 0.2f, 2f], s_Assets.Select(p_A => p_A.Scale));

        // One whose resource cannot be made at a scale keeps the one it has, and is reported.
        s_Conversion = Conversion();
        s_Converted = Converted(s_Conversion);
        Assert.Empty(s_Conversion.ScaleAssets(s_Converted, null, _ => false));
        Assert.Equal(3, s_Conversion.Report.Underived.Keys.Count(p_K => p_K.StartsWith("HavokAsset.Scale")));
    }
}
