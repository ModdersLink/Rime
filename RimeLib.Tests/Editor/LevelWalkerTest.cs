using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Threading;
using Newtonsoft.Json;
using RimeLib.Editor.Levels;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;
using Xunit;
using Vector3 = System.Numerics.Vector3;
using Vector4 = System.Numerics.Vector4;

namespace RimeLib.Tests.Editor
{
    public sealed class LevelWalkerTest
    {
        internal sealed class Partition : DatabasePartitionBase
        {
            public readonly List<DataContainerBase> Items = [];
            public override IEnumerable<DataContainerBase> Instances => Items;
            public override DataContainerBase PrimaryInstance => Items[0];
            public override string ToJsonString(Formatting p_Formatting = Formatting.None) => "";
            public override void ToJsonStream(TextWriter p_Writer, Formatting p_Formatting = Formatting.None) { }

            public T Add<T>(T p_Instance) where T : DataContainerBase
            {
                p_Instance.InstanceId = new DataContainerId.Index(Items.Count);
                p_Instance.Partition = this;
                Items.Add(p_Instance);
                return p_Instance;
            }

            public CtrRef<T> Ref<T>(T p_Instance) where T : DataContainerBase => new(p_Instance.Partition!.PartitionGuid, p_Instance.InstanceId);
        }

        internal sealed class Source : ILevelSource
        {
            public readonly List<Partition> Partitions = [];
            public readonly List<string> Mounted = [];
            public List<(Vector4, Vector3)>? Physics;

            public Partition New(string p_Name)
            {
                var s_Partition = new Partition { Name = p_Name, PartitionGuid = Guid.NewGuid() };
                Partitions.Add(s_Partition);
                return s_Partition;
            }

            public DatabasePartitionBase? PartitionByGuid(GUID p_Partition) => Partitions.FirstOrDefault(p_P => p_P.PartitionGuid == p_Partition);
            public DatabasePartitionBase? PartitionByName(string p_Name) => Partitions.FirstOrDefault(p_P => p_P.Name == p_Name);

            public bool MountBundle(string p_Bundle, CancellationToken p_Cancel)
            {
                Mounted.Add(p_Bundle);
                return true;
            }

            public IReadOnlyList<(Vector4 Rotation, Vector3 Position)>? PhysicsTransforms(string p_Resource, out string? p_Problem)
            {
                p_Problem = Physics is null ? "none" : null;
                return Physics;
            }
        }

        internal static fb.LinearTransform Translation(float p_X, float p_Y, float p_Z) => new() { trans = new fb.Vec3 { x = p_X, y = p_Y, z = p_Z } };

        // A partition holding an ObjectBlueprint whose StaticModelEntityData shows the mesh "Props/Crate".
        internal static fb.ObjectBlueprint Crate(Source p_Source)
        {
            var s_Partition = p_Source.New("props/crate_bp");
            var s_Blueprint = s_Partition.Add(new fb.ObjectBlueprint { Name = "props/crate_bp" });
            var s_Mesh = s_Partition.Add(new fb.MeshAsset { Name = "Props/Crate" });
            var s_Entity = s_Partition.Add(new fb.StaticModelEntityData());
            s_Entity.Mesh = s_Partition.Ref(s_Mesh);
            s_Blueprint.Object = s_Partition.Ref<fb.DataContainerBaseRef>(s_Entity);
            return s_Blueprint;
        }

        internal static (Source, Partition, fb.LevelData) Level()
        {
            var s_Source = new Source();
            var s_Partition = s_Source.New("levels/test/test");
            var s_Level = s_Partition.Add(new fb.LevelData { Name = "levels/test/test" });
            return (s_Source, s_Partition, s_Level);
        }

        [Fact]
        public void Walk_ComposesReferencesThroughWorldPartsAndPrefabs()
        {
            var (s_Source, s_Partition, s_Level) = Level();
            var s_Crate = Crate(s_Source);

            // Level → world part (at 100,0,0) → prefab reference (at 0,10,0) → crate reference (at 0,0,1).
            var s_Prefabs = s_Source.New("levels/test/prefab");
            var s_Prefab = s_Prefabs.Add(new fb.PrefabBlueprint { Name = "levels/test/prefab" });
            var s_CrateRef = s_Prefabs.Add(new fb.ReferenceObjectData { BlueprintTransform = Translation(0, 0, 1) });
            s_CrateRef.Blueprint = new CtrRef<fb.DataContainerBaseRef>(s_Crate.Partition!.PartitionGuid, s_Crate.InstanceId);
            s_Prefab.Objects.Add(s_Prefabs.Ref<fb.DataContainerBaseRef>(s_CrateRef));

            var s_WorldPart = s_Partition.Add(new fb.WorldPartData { Name = "levels/test/static" });
            var s_PrefabRef = s_Partition.Add(new fb.ReferenceObjectData { BlueprintTransform = Translation(0, 10, 0) });
            s_PrefabRef.Blueprint = new CtrRef<fb.DataContainerBaseRef>(s_Prefabs.PartitionGuid, s_Prefab.InstanceId);
            s_WorldPart.Objects.Add(s_Partition.Ref<fb.DataContainerBaseRef>(s_PrefabRef));

            var s_PartRef = s_Partition.Add(new fb.WorldPartReferenceObjectData { BlueprintTransform = Translation(100, 0, 0) });
            s_PartRef.Blueprint = s_Partition.Ref<fb.DataContainerBaseRef>(s_WorldPart);
            s_Level.Objects.Add(s_Partition.Ref<fb.DataContainerBaseRef>(s_PartRef));

            var s_Layout = LevelWalker.Walk(s_Source, "levels/test/test");

            var s_Placement = Assert.Single(s_Layout.Placements);
            Assert.Equal("props/crate", s_Placement.Mesh);
            Assert.Equal(new Vector3(100, 10, 1), s_Placement.World.Translation);
            Assert.Equal(new Vector3(100, 10, 0), s_Placement.Parent.Translation);
            Assert.Equal("static", s_Placement.WorldPart);
            Assert.Equal("prefab › crate_bp", s_Placement.Path);
            var s_FieldSource = Assert.IsType<FieldPlacementSource>(s_Placement.Source);
            Assert.Equal("levels/test/prefab", s_FieldSource.Partition);
            Assert.Equal(s_CrateRef.InstanceId, s_FieldSource.Instance);
            Assert.Equal("BlueprintTransform", s_FieldSource.Field);
        }

        [Fact]
        public void Walk_ComposesLocalTimesParent()
        {
            var (s_Source, s_Partition, s_Level) = Level();
            var s_Crate = Crate(s_Source);

            // A prefab rotated 90° about Y at (10,0,0) holding a crate at local (0,0,1): world (11,0,0).
            var s_Prefabs = s_Source.New("levels/test/prefab");
            var s_Prefab = s_Prefabs.Add(new fb.PrefabBlueprint { Name = "levels/test/prefab" });
            var s_CrateRef = s_Prefabs.Add(new fb.ReferenceObjectData { BlueprintTransform = Translation(0, 0, 1) });
            s_CrateRef.Blueprint = new CtrRef<fb.DataContainerBaseRef>(s_Crate.Partition!.PartitionGuid, s_Crate.InstanceId);
            s_Prefab.Objects.Add(s_Prefabs.Ref<fb.DataContainerBaseRef>(s_CrateRef));

            var s_Rotated = new fb.LinearTransform
            {
                right = new fb.Vec3 { z = -1 },
                up = new fb.Vec3 { y = 1 },
                forward = new fb.Vec3 { x = 1 },
                trans = new fb.Vec3 { x = 10 },
            };
            var s_PrefabRef = s_Partition.Add(new fb.ReferenceObjectData { BlueprintTransform = s_Rotated });
            s_PrefabRef.Blueprint = new CtrRef<fb.DataContainerBaseRef>(s_Prefabs.PartitionGuid, s_Prefab.InstanceId);
            s_Level.Objects.Add(s_Partition.Ref<fb.DataContainerBaseRef>(s_PrefabRef));

            var s_Placement = Assert.Single(LevelWalker.Walk(s_Source, "levels/test/test").Placements);
            Assert.Equal(new Vector3(11, 0, 0), s_Placement.World.Translation);
        }

        [Fact]
        public void Walk_SkipsExcludedAndUnmounted_AndSaysSo()
        {
            var (s_Source, s_Partition, s_Level) = Level();
            var s_Crate = Crate(s_Source);

            var s_Excluded = s_Partition.Add(new fb.ReferenceObjectData { Excluded = true });
            s_Excluded.Blueprint = new CtrRef<fb.DataContainerBaseRef>(s_Crate.Partition!.PartitionGuid, s_Crate.InstanceId);
            var s_Missing = s_Partition.Add(new fb.ReferenceObjectData());
            s_Missing.Blueprint = new CtrRef<fb.DataContainerBaseRef>(Guid.NewGuid(), new DataContainerId.Index(0));
            s_Level.Objects.Add(s_Partition.Ref<fb.DataContainerBaseRef>(s_Excluded));
            s_Level.Objects.Add(s_Partition.Ref<fb.DataContainerBaseRef>(s_Missing));

            var s_Layout = LevelWalker.Walk(s_Source, "levels/test/test");

            Assert.Empty(s_Layout.Placements);
            Assert.Contains(s_Layout.Warnings, p_W => p_W.Contains("excluded"));
            Assert.Contains(s_Layout.Warnings, p_W => p_W.Contains("aren't mounted"));
        }

        [Fact]
        public void Walk_StaticModelGroup_UsesEbxThenPhysicsTransforms()
        {
            var (s_Source, s_Partition, s_Level) = Level();
            var s_Crate = Crate(s_Source);
            var s_Entity = s_Crate.Partition!.Instances.OfType<fb.StaticModelEntityData>().Single();

            var s_Group = s_Partition.Add(new fb.StaticModelGroupEntityData());
            var s_PhysicsAsset = s_Partition.Add(new fb.MeshAsset { Name = "levels/test/physics" });
            var s_PhysicsData = s_Partition.Add(new fb.PhysicsEntityData());
            s_PhysicsData.Asset = s_Partition.Ref<fb.DataContainerBaseRef>(s_PhysicsAsset);
            s_Group.PhysicsData = s_Partition.Ref<fb.DataContainerBaseRef>(s_PhysicsData);
            s_Group.MemberDatas.Add(new fb.StaticModelGroupMemberData
            {
                InstanceCount = 2,
                InstanceTransforms = [Translation(1, 2, 3)],
                MemberType = new CtrRef<fb.DataContainerBaseRef>(s_Crate.Partition.PartitionGuid, s_Entity.InstanceId),
            });
            s_Level.Objects.Add(s_Partition.Ref<fb.DataContainerBaseRef>(s_Group));
            s_Source.Physics = [(new Vector4(0, 0, 0, 1), new Vector3(7, 8, 9))];

            var s_Placements = LevelWalker.Walk(s_Source, "levels/test/test").Placements;

            Assert.Equal(2, s_Placements.Count);
            Assert.Equal(new Vector3(1, 2, 3), s_Placements[0].World.Translation);
            Assert.False(((StaticModelGroupSource)s_Placements[0].Source).FromPhysics);
            Assert.Equal(new Vector3(7, 8, 9), s_Placements[1].World.Translation);
            Assert.Equal(new StaticModelGroupSource("levels/test/test", s_Group.InstanceId, 0, 1, true), s_Placements[1].Source);
        }

        [Fact]
        public void Walk_SubWorlds_MountedWithTheirInclusion()
        {
            var (s_Source, s_Partition, s_Level) = Level();
            var s_Crate = Crate(s_Source);

            var s_Criterion = s_Partition.Add(new fb.SubWorldInclusionCriterion { Name = "GameMode", Options = ["ConquestLarge0", "RushLarge0"] });
            var s_Setting = s_Partition.Add(new fb.SubWorldInclusionSetting { EnabledOptions = ["ConquestLarge0"] });
            s_Setting.Criterion = s_Partition.Ref<fb.DataContainerBaseRef>(s_Criterion);
            var s_Settings = s_Partition.Add(new fb.SubWorldInclusionSettings());
            s_Settings.Settings.Add(s_Partition.Ref<fb.DataContainerBaseRef>(s_Setting));
            var s_SubRef = s_Partition.Add(new fb.SubWorldReferenceObjectData { BundleName = "levels/test/conquest" });
            s_SubRef.InclusionSettings = s_Partition.Ref<fb.DataContainerBaseRef>(s_Settings);
            s_Level.Objects.Add(s_Partition.Ref<fb.DataContainerBaseRef>(s_SubRef));

            var s_SubPartition = s_Source.New("levels/test/conquest");
            var s_SubWorld = s_SubPartition.Add(new fb.SubWorldData { Name = "levels/test/conquest" });
            var s_CrateRef = s_SubPartition.Add(new fb.ReferenceObjectData { BlueprintTransform = Translation(5, 0, 0) });
            s_CrateRef.Blueprint = new CtrRef<fb.DataContainerBaseRef>(s_Crate.Partition!.PartitionGuid, s_Crate.InstanceId);
            s_SubWorld.Objects.Add(s_SubPartition.Ref<fb.DataContainerBaseRef>(s_CrateRef));

            var s_Layout = LevelWalker.Walk(s_Source, "levels/test/test");

            Assert.Equal(["levels/test/conquest"], s_Source.Mounted);
            Assert.Equal(2, s_Layout.SubWorlds.Count);
            var s_Placement = Assert.Single(s_Layout.Placements);
            Assert.Equal(1, s_Placement.SubWorld);
            Assert.Equal(["ConquestLarge0", "RushLarge0"], s_Layout.Criteria["GameMode"]);

            var s_Sub = s_Layout.SubWorlds[1];
            Assert.True(s_Layout.IsIncluded(s_Sub, new Dictionary<string, string?> { ["GameMode"] = "ConquestLarge0" }));
            Assert.False(s_Layout.IsIncluded(s_Sub, new Dictionary<string, string?> { ["GameMode"] = "RushLarge0" }));
            Assert.True(s_Layout.IsIncluded(s_Sub, new Dictionary<string, string?> { ["GameMode"] = null }));
            Assert.True(s_Layout.IsIncluded(s_Layout.SubWorlds[0], new Dictionary<string, string?> { ["GameMode"] = "RushLarge0" }));
        }

        [Fact]
        public void Walk_NotALevel_Throws()
        {
            var s_Source = new Source();
            s_Source.New("props/crate_bp").Add(new fb.ObjectBlueprint());
            Assert.Throws<InvalidOperationException>(() => LevelWalker.Walk(s_Source, "props/crate_bp"));
        }

        [Fact]
        public void LevelPartition_NamesTheWrongType()
        {
            var s_Source = new Source();
            s_Source.New("props/crate_bp").Add(new fb.ObjectBlueprint());
            var s_Ex = Assert.Throws<InvalidOperationException>(() => LevelWalker.LevelPartition(s_Source, "props/crate_bp"));
            Assert.Contains("ObjectBlueprint", s_Ex.Message);
            Assert.Throws<InvalidOperationException>(() => LevelWalker.LevelPartition(s_Source, "missing"));
        }
    }
}

// Stand-ins for an engine's generated types: the walker only goes by type and field names.
namespace RimeLib.Tests.Editor.fb
{
    public sealed class Vec3 : EbxSerializable
    {
        [RimeLib.Serialization.Attributes.ContainerField(0)] public float x { get; set; }
        [RimeLib.Serialization.Attributes.ContainerField(4)] public float y { get; set; }
        [RimeLib.Serialization.Attributes.ContainerField(8)] public float z { get; set; }
    }

    public sealed class LinearTransform : EbxSerializable
    {
        [RimeLib.Serialization.Attributes.ContainerField(0)] public Vec3 right { get; set; } = new() { x = 1 };
        [RimeLib.Serialization.Attributes.ContainerField(16)] public Vec3 up { get; set; } = new() { y = 1 };
        [RimeLib.Serialization.Attributes.ContainerField(32)] public Vec3 forward { get; set; } = new() { z = 1 };
        [RimeLib.Serialization.Attributes.ContainerField(48)] public Vec3 trans { get; set; } = new();
    }

    /// <summary>Any instance, for references whose target type doesn't matter here.</summary>
    public class DataContainerBaseRef : DataContainerBase;

    public class Asset : DataContainerBaseRef
    {
        public string Name { get; set; } = "";
    }

    public class MeshAsset : Asset;

    public class PrefabBlueprint : Asset
    {
        public RefArray<DataContainerBaseRef> Objects { get; set; } = new();
    }

    public class SubWorldData : PrefabBlueprint;

    public class LevelData : SubWorldData;

    public class WorldPartData : PrefabBlueprint;

    public class ObjectBlueprint : Asset
    {
        public CtrRef<DataContainerBaseRef> Object { get; set; } = new();
    }

    public class StaticModelEntityData : DataContainerBaseRef
    {
        public CtrRef<MeshAsset> Mesh { get; set; } = new();
    }

    public class ReferenceObjectData : DataContainerBaseRef
    {
        public LinearTransform BlueprintTransform { get; set; } = new();
        public CtrRef<DataContainerBaseRef> Blueprint { get; set; } = new();
        public bool Excluded { get; set; }
    }

    public class WorldPartReferenceObjectData : ReferenceObjectData;

    public class SubWorldReferenceObjectData : ReferenceObjectData
    {
        public string BundleName { get; set; } = "";
        public CtrRef<DataContainerBaseRef> InclusionSettings { get; set; } = new();
        public bool AutoLoad { get; set; } = true;
    }

    public class SubWorldInclusionSettings : DataContainerBaseRef
    {
        public RefArray<DataContainerBaseRef> Settings { get; set; } = new();
    }

    public class SubWorldInclusionSetting : DataContainerBaseRef
    {
        public CtrRef<DataContainerBaseRef> Criterion { get; set; } = new();
        public List<string> EnabledOptions { get; set; } = [];
    }

    public class SubWorldInclusionCriterion : DataContainerBaseRef
    {
        public string Name { get; set; } = "";
        public List<string> Options { get; set; } = [];
    }

    public class PhysicsEntityData : DataContainerBaseRef
    {
        public CtrRef<DataContainerBaseRef> Asset { get; set; } = new();
    }

    public class StaticModelGroupMemberData
    {
        public List<LinearTransform> InstanceTransforms { get; set; } = [];
        public List<float> InstanceScale { get; set; } = [];
        public CtrRef<DataContainerBaseRef> MemberType { get; set; } = new();
        public CtrRef<DataContainerBaseRef> MeshEntityType { get; set; } = new();
        public uint InstanceCount { get; set; }
    }

    public class StaticModelGroupEntityData : DataContainerBaseRef
    {
        public List<StaticModelGroupMemberData> MemberDatas { get; set; } = [];
        public CtrRef<DataContainerBaseRef> PhysicsData { get; set; } = new();
    }
}
