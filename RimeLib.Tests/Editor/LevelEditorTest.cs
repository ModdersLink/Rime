using System;
using System.Linq;
using System.Numerics;
using RimeLib.Editor.Edits;
using RimeLib.Editor.Levels;
using RimeLib.Serialization;
using Xunit;
using static RimeLib.Tests.Editor.LevelWalkerTest;
using Vector3 = System.Numerics.Vector3;
using Vector4 = System.Numerics.Vector4;

namespace RimeLib.Tests.Editor;

public sealed class LevelEditorTest
{
    private const float c_Tolerance = 1e-4f;

    /// <summary>
    /// Level → world part at (100,0,0) → the prefab placed twice (A at (0,10,0), B at (0,20,0), or A rotated
    /// 90° about Y) → two crates in the prefab, at (0,0,1) and (0,0,2).
    /// </summary>
    private static (LevelEditor Editor, fb.ReferenceObjectData A, fb.ReferenceObjectData Crate1) Create(bool p_RotateA = false)
    {
        var (s_Source, s_Partition, s_Level) = Level();
        var s_Crate = Crate(s_Source);

        var s_Prefabs = s_Source.New("levels/test/prefab");
        var s_Prefab = s_Prefabs.Add(new fb.PrefabBlueprint { Name = "levels/test/prefab" });
        fb.ReferenceObjectData? s_First = null;
        foreach (var s_Z in new[] { 1f, 2f })
        {
            var s_Ref = s_Prefabs.Add(new fb.ReferenceObjectData { BlueprintTransform = Translation(0, 0, s_Z) });
            s_Ref.Blueprint = new CtrRef<fb.DataContainerBaseRef>(s_Crate.Partition!.PartitionGuid, s_Crate.InstanceId);
            s_Prefab.Objects.Add(s_Prefabs.Ref<fb.DataContainerBaseRef>(s_Ref));
            s_First ??= s_Ref;
        }

        var s_WorldPart = s_Partition.Add(new fb.WorldPartData { Name = "levels/test/static" });
        fb.ReferenceObjectData? s_A = null;
        foreach (var s_Y in new[] { 10f, 20f })
        {
            var s_Ref = s_Partition.Add(new fb.ReferenceObjectData { BlueprintTransform = Translation(0, s_Y, 0) });
            if (s_A is null && p_RotateA)
            {
                s_Ref.BlueprintTransform.right = new fb.Vec3 { z = -1 };
                s_Ref.BlueprintTransform.forward = new fb.Vec3 { x = 1 };
            }
            s_Ref.Blueprint = new CtrRef<fb.DataContainerBaseRef>(s_Prefabs.PartitionGuid, s_Prefab.InstanceId);
            s_WorldPart.Objects.Add(s_Partition.Ref<fb.DataContainerBaseRef>(s_Ref));
            s_A ??= s_Ref;
        }

        var s_PartRef = s_Partition.Add(new fb.WorldPartReferenceObjectData { BlueprintTransform = Translation(100, 0, 0) });
        s_PartRef.Blueprint = s_Partition.Ref<fb.DataContainerBaseRef>(s_WorldPart);
        s_Level.Objects.Add(s_Partition.Ref<fb.DataContainerBaseRef>(s_PartRef));

        var s_Layout = LevelWalker.Walk(s_Source, "levels/test/test");
        var s_Editor = new LevelEditor(s_Layout, new UndoHistory(), s_Source.PartitionByName, s_Source.PartitionByName);
        return (s_Editor, s_A!, s_First!);
    }

    private static void Near(Vector3 p_Expected, Vector3 p_Actual) =>
        Assert.True(Vector3.Distance(p_Expected, p_Actual) < c_Tolerance, $"Expected {p_Expected}, got {p_Actual}");

    private static (LevelPlacement, Matrix4x4, Matrix4x4) By(LevelEditor p_Editor, LevelPlacement p_Placement, Vector3 p_Offset)
    {
        var s_Before = p_Editor.WorldOf(p_Placement);
        return (p_Placement, s_Before, s_Before * Matrix4x4.CreateTranslation(p_Offset));
    }

    [Fact]
    public void Walk_RecordsLinksBelowTheWorldPart()
    {
        var (s_Editor, s_A, s_Crate1) = Create();
        var s_Placement = s_Editor.Layout.Placements[0];

        Assert.Equal(2, s_Placement.Links.Count);
        Assert.Equal(s_A.InstanceId, s_Placement.Links[0].Source.Instance);
        Assert.Equal(s_Crate1.InstanceId, s_Placement.Links[1].Source.Instance);
        Near(new Vector3(100, 0, 0), s_Placement.Root.Translation);
        Near(s_Placement.World.Translation, s_Editor.WorldOf(s_Placement).Translation);
    }

    [Fact]
    public void Move_WritesTheOutermostReference_SoThePrefabInstanceMovesAsAWhole()
    {
        var (s_Editor, s_A, _) = Create();
        var s_Placements = s_Editor.Layout.Placements;
        var s_Group = s_Editor.GroupOf(s_Placements[0], false);
        Assert.Equal(2, s_Group.Count);

        var s_Result = s_Editor.Move([By(s_Editor, s_Placements[0], new Vector3(5, 0, 0))], false);

        Assert.Equal(1, s_Result.Written);
        Near(new Vector3(5, 10, 0), new Vector3(s_A.BlueprintTransform.trans.x, s_A.BlueprintTransform.trans.y, s_A.BlueprintTransform.trans.z));
        Near(new Vector3(105, 10, 1), s_Editor.WorldOf(s_Placements[0]).Translation);
        Near(new Vector3(105, 10, 2), s_Editor.WorldOf(s_Placements[1]).Translation);
        Near(new Vector3(100, 20, 1), s_Editor.WorldOf(s_Placements[2]).Translation); // the other instance stays

        s_Editor.History.Undo();
        Near(new Vector3(100, 10, 1), s_Editor.WorldOf(s_Placements[0]).Translation);
        Assert.Empty(s_Editor.History.Tracker.UnsavedAssets);
    }

    [Fact]
    public void MoveInsidePrefab_MovesThatObjectInEveryInstance()
    {
        var (s_Editor, _, s_Crate1) = Create();
        var s_Placements = s_Editor.Layout.Placements;

        Assert.Equal(2, s_Editor.GroupOf(s_Placements[0], true).Count); // crate 1 in instances A and B

        var s_History = s_Editor.History;
        var s_Changes = new System.Collections.Generic.List<ObjectChange>();
        s_History.ObjectChanged += (_, p_C) => s_Changes.Add(p_C);
        s_Editor.Move([By(s_Editor, s_Placements[0], new Vector3(0, 0, 3))], true);

        Near(new Vector3(0, 0, 4), new Vector3(s_Crate1.BlueprintTransform.trans.x, s_Crate1.BlueprintTransform.trans.y, s_Crate1.BlueprintTransform.trans.z));
        Near(new Vector3(100, 10, 4), s_Editor.WorldOf(s_Placements[0]).Translation);
        Near(new Vector3(100, 20, 4), s_Editor.WorldOf(s_Placements[2]).Translation);
        Near(new Vector3(100, 10, 2), s_Editor.WorldOf(s_Placements[1]).Translation);

        var s_Affected = s_Editor.Affected(Assert.Single(s_Changes));
        Assert.Equal([s_Placements[0], s_Placements[2]], s_Affected);
        Assert.Equal([AssetKey.Partition("levels/test/prefab")], s_History.Tracker.UnsavedAssets);
    }

    [Fact]
    public void MoveInsideARotatedPrefab_FollowsTheWorldMove()
    {
        var (s_Editor, _, s_Crate1) = Create(p_RotateA: true);
        var s_Placement = s_Editor.Layout.Placements[0];
        var s_Before = s_Editor.WorldOf(s_Placement).Translation;

        s_Editor.Move([By(s_Editor, s_Placement, new Vector3(1, 0, 0))], true);

        Near(s_Before + new Vector3(1, 0, 0), s_Editor.WorldOf(s_Placement).Translation);
        // The prefab's forward row is world +X, so a world +X move is local +Z: the crate goes from z 1 to 2.
        Near(new Vector3(0, 0, 2), new Vector3(s_Crate1.BlueprintTransform.trans.x, s_Crate1.BlueprintTransform.trans.y, s_Crate1.BlueprintTransform.trans.z));
    }

    [Fact]
    public void MovingTwoObjectsOfOnePrefabInstance_WritesItOnce()
    {
        var (s_Editor, _, _) = Create();
        var s_Placements = s_Editor.Layout.Placements;

        var s_Result = s_Editor.Move([By(s_Editor, s_Placements[0], Vector3.UnitX), By(s_Editor, s_Placements[1], Vector3.UnitX), By(s_Editor, s_Placements[2], Vector3.UnitX)], false);

        Assert.Equal(2, s_Result.Written);
        Assert.Single(s_Editor.History.Done);
        Assert.Equal("Move 2 objects", s_Editor.History.UndoDescription);
        Near(new Vector3(101, 10, 2), s_Editor.WorldOf(s_Placements[1]).Translation);
    }

    [Fact]
    public void PhysicsPlacements_AreRefused()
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

        var s_Editor = new LevelEditor(LevelWalker.Walk(s_Source, "levels/test/test"), new UndoHistory(), s_Source.PartitionByName, s_Source.PartitionByName);
        var s_Placements = s_Editor.Layout.Placements;

        var s_Result = s_Editor.Move([By(s_Editor, s_Placements[0], Vector3.UnitY), By(s_Editor, s_Placements[1], Vector3.UnitY)], false);

        Assert.Equal(1, s_Result.Written);
        Assert.Contains("physics", Assert.Single(s_Result.Refused));
        Near(new Vector3(1, 3, 3), s_Editor.WorldOf(s_Placements[0]).Translation);
        Near(new Vector3(7, 8, 9), s_Editor.WorldOf(s_Placements[1]).Translation);
    }
}
