using RimeLib.Modding;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using RimeLib.Editor.Edits;
using RimeLib.Serialization;
using RimeLib.Serialization.Attributes;
using Xunit;

namespace RimeLib.Tests.Editor
{
    using Edit;

    public sealed class UndoHistoryTest
    {
        private sealed class Partition : DatabasePartitionBase
        {
            public readonly Dictionary<DataContainerId, DataContainerBase> Map = new();
            public override IEnumerable<DataContainerBase> Instances => Map.Values;
            public override DataContainerBase PrimaryInstance => Map.Values.First();
            public override string ToJsonString(Formatting p_Formatting = Formatting.None) => "";
            public override void ToJsonStream(TextWriter p_Writer, Formatting p_Formatting = Formatting.None) { }
            public override bool AddInstance(DataContainerBase p_Instance) => Map.TryAdd(p_Instance.InstanceId, p_Instance);
            public override bool RemoveInstance(DataContainerId p_Id) => Map.Remove(p_Id);

            public T Add<T>(T p_Instance) where T : DataContainerBase
            {
                p_Instance.InstanceId = new DataContainerId.Index(Map.Count);
                p_Instance.Partition = this;
                Map.Add(p_Instance.InstanceId, p_Instance);
                return p_Instance;
            }
        }

        private static readonly AssetKey s_A = AssetKey.Partition("levels/a");
        private static readonly AssetKey s_B = AssetKey.Partition("levels/b");

        private static (UndoHistory History, Thing A, Thing B) Create()
        {
            var s_PartitionA = new Partition { Name = "levels/a" };
            var s_PartitionB = new Partition { Name = "levels/b" };
            return (new UndoHistory(), s_PartitionA.Add(new Thing { Name = "a" }), s_PartitionB.Add(new Thing { Name = "b" }));
        }

        [Fact]
        public void Set_UndoRedo_AcrossAssets_InTimeOrder()
        {
            var (s_History, s_A1, s_B1) = Create();

            s_History.Execute(new SetValueCommand(s_A, s_A1, "Name", "a2"));
            s_History.Execute(new SetValueCommand(s_B, s_B1, "Transform.trans.y", 5f));

            Assert.Equal("Set y", s_History.UndoDescription);
            s_History.Undo();
            Assert.Equal(0f, s_B1.Transform.trans.y);
            Assert.Equal("a2", s_A1.Name);
            s_History.Undo();
            Assert.Equal("a", s_A1.Name);
            Assert.False(s_History.CanUndo);

            s_History.Redo();
            s_History.Redo();
            Assert.Equal("a2", s_A1.Name);
            Assert.Equal(5f, s_B1.Transform.trans.y);
        }

        [Fact]
        public void Tracker_ReportsExactlyTheChangedAssets_AndUndoToSavedIsSaved()
        {
            var (s_History, s_A1, s_B1) = Create();
            var s_Tracker = s_History.Tracker;

            s_History.Execute(new SetValueCommand(s_A, s_A1, "Name", "a2"));
            Assert.Equal([s_A], s_Tracker.UnsavedAssets);

            s_Tracker.MarkAllSaved();
            Assert.Empty(s_Tracker.UnsavedAssets);

            s_History.Undo();
            Assert.Equal([s_A], s_Tracker.UnsavedAssets);
            s_History.Redo();
            Assert.Empty(s_Tracker.UnsavedAssets);

            // Undo, then a different edit: not the saved state, even with the same number of edits.
            s_History.Undo();
            s_History.Execute(new SetValueCommand(s_A, s_A1, "Name", "a3"));
            Assert.Equal([s_A], s_Tracker.UnsavedAssets);

            s_History.Execute(new SetValueCommand(s_B, s_B1, "Name", "b2"));
            Assert.Equal([s_A, s_B], s_Tracker.UnsavedAssets);
            Assert.False(s_History.CanRedo);
        }

        [Fact]
        public void Values_AreCopied_SoLaterChangesDontLeakIntoTheHistory()
        {
            var (s_History, s_A1, _) = Create();
            var s_Transform = new LinearTransform { trans = new Vec3 { x = 1 } };

            s_History.Execute(new SetValueCommand(s_A, s_A1, "Transform", s_Transform));
            s_Transform.trans.x = 99;
            s_A1.Transform.trans.x = 50;   // an edit outside the history (not allowed, but must not corrupt undo)

            s_History.Undo();
            s_History.Redo();
            Assert.Equal(1f, s_A1.Transform.trans.x);
        }

        [Fact]
        public void Merge_OnlyWithSameKeyAndField_UntilSealed()
        {
            var (s_History, s_A1, _) = Create();
            var s_Key = new object();

            s_History.Execute(new SetValueCommand(s_A, s_A1, "Name", "x") { MergeKey = s_Key });
            s_History.Execute(new SetValueCommand(s_A, s_A1, "Name", "xy") { MergeKey = s_Key });
            Assert.Single(s_History.Done);

            s_History.Seal();
            s_History.Execute(new SetValueCommand(s_A, s_A1, "Name", "xyz") { MergeKey = s_Key });
            Assert.Equal(2, s_History.Done.Count);

            s_History.Undo();
            Assert.Equal("xy", s_A1.Name);
            s_History.Undo();
            Assert.Equal("a", s_A1.Name);
        }

        [Fact]
        public void Transaction_IsOneStep_AndNestedCommitsJoinTheOuter()
        {
            var (s_History, s_A1, s_B1) = Create();

            using (var s_Outer = s_History.BeginTransaction("Move 2 objects"))
            {
                s_History.Execute(new SetValueCommand(s_A, s_A1, "Transform.trans.x", 1f));
                using (var s_Inner = s_History.BeginTransaction("inner"))
                {
                    s_History.Execute(new SetValueCommand(s_B, s_B1, "Transform.trans.x", 2f));
                    s_Inner.Commit();
                }
                Assert.False(s_History.CanUndo);
                s_Outer.Commit();
            }

            Assert.Single(s_History.Done);
            Assert.Equal("Move 2 objects", s_History.UndoDescription);
            Assert.Equal([s_A, s_B], s_History.Done[0].Assets);

            s_History.Undo();
            Assert.Equal((0f, 0f), (s_A1.Transform.trans.x, s_B1.Transform.trans.x));
            Assert.Empty(s_History.Tracker.UnsavedAssets);
        }

        [Fact]
        public void Transaction_NotCommitted_IsRolledBack()
        {
            var (s_History, s_A1, _) = Create();
            var s_Changes = new List<ObjectChange>();
            s_History.ObjectChanged += (_, p_C) => s_Changes.Add(p_C);

            using (s_History.BeginTransaction("Fails"))
                s_History.Execute(new SetValueCommand(s_A, s_A1, "Name", "changed"));

            Assert.Equal("a", s_A1.Name);
            Assert.Empty(s_History.Done);
            Assert.Empty(s_History.Tracker.UnsavedAssets);
            Assert.Equal(2, s_Changes.Count); // done, then rolled back: views refresh both times
        }

        [Fact]
        public void Arrays_InsertRemoveMove_Undo()
        {
            var (s_History, s_A1, _) = Create();
            s_A1.Values.AddRange([1, 2, 3]);

            s_History.Execute(new ArrayInsertCommand(s_A, s_A1, "Values", 1, 9));
            Assert.Equal([1, 9, 2, 3], s_A1.Values);
            s_History.Execute(new ArrayRemoveCommand(s_A, s_A1, "Values", 0));
            Assert.Equal([9, 2, 3], s_A1.Values);
            s_History.Execute(new ArrayMoveCommand(s_A, s_A1, "Values", 0, 2));
            Assert.Equal([2, 3, 9], s_A1.Values);

            s_History.Undo();
            s_History.Undo();
            s_History.Undo();
            Assert.Equal([1, 2, 3], s_A1.Values);
        }

        [Fact]
        public void Instances_AddRemove_Undo()
        {
            var (s_History, s_A1, _) = Create();
            var s_Partition = (Partition)s_A1.Partition!;
            var s_New = new Thing { Name = "new", InstanceId = new DataContainerId.Guid(new RimeLib.Frostbite.Core.GUID(Guid.NewGuid())) };

            s_History.Execute(new AddInstanceCommand(s_A, s_Partition, s_New));
            Assert.Equal(2, s_Partition.Map.Count);
            s_History.Undo();
            Assert.Single(s_Partition.Map);

            Assert.Throws<InvalidOperationException>(() => new RemoveInstanceCommand(s_A, s_Partition, s_A1));
        }

        /// <summary>R3: an added instance needs a GUID id; an index one mod picks could be picked by another.</summary>
        [Fact]
        public void AddInstance_WithAnIndexId_IsRefused()
        {
            var (_, s_A1, _) = Create();
            var s_New = new Thing { Name = "new", InstanceId = new DataContainerId.Index(10) };

            Assert.Throws<ArgumentException>(() => new AddInstanceCommand(s_A, (Partition)s_A1.Partition!, s_New));
        }

        [Fact]
        public void BadValues_AreRefused_BeforeAnythingChanges()
        {
            var (s_History, s_A1, _) = Create();
            Assert.Throws<ArgumentException>(() => new SetValueCommand(s_A, s_A1, "Name", 5));
            Assert.Throws<MissingMemberException>(() => new SetValueCommand(s_A, s_A1, "Nope", 5));
            Assert.Throws<ArgumentException>(() => new SetValueCommand(s_A, s_A1, "Transform.trans.x", null));
            Assert.Empty(s_History.Done);
        }

        [Theory]
        [InlineData("a.b", "a.b.c", true)]
        [InlineData("a.b", "a.b[2]", true)]
        [InlineData("a.b", "a.bc", false)]
        [InlineData("a.b", "a.c", false)]
        [InlineData("Transform", "transform.trans", true)]
        public void Overlaps(string p_A, string p_B, bool p_Expected) => Assert.Equal(p_Expected, FieldPath.Overlaps(p_A, p_B));

        [Fact]
        public void FieldPath_ResolvesIndices()
        {
            var (_, s_A1, _) = Create();
            s_A1.Transforms.Add(new LinearTransform { trans = new Vec3 { z = 7 } });
            Assert.Equal(7f, FieldPath.Parse("Transforms[0].trans.z").Get(s_A1));
            Assert.Throws<ArgumentOutOfRangeException>(() => FieldPath.Parse("Transforms[3].trans").Get(s_A1));
        }
    }
}

namespace RimeLib.Tests.Editor.Edit
{
    public class Vec3 : EbxSerializable
    {
        [ContainerField(0)] public float x { get; set; }
        [ContainerField(4)] public float y { get; set; }
        [ContainerField(8)] public float z { get; set; }
    }

    public class LinearTransform : EbxSerializable
    {
        [ContainerField(0)] public Vec3 right { get; set; } = new() { x = 1 };
        [ContainerField(16)] public Vec3 up { get; set; } = new() { y = 1 };
        [ContainerField(32)] public Vec3 forward { get; set; } = new() { z = 1 };
        [ContainerField(48)] public Vec3 trans { get; set; } = new();
    }

    public class Thing : DataContainerBase
    {
        [ContainerField(0)] public string Name { get; set; } = "";
        [ContainerField(8)] public LinearTransform Transform { get; set; } = new();
        [ContainerField(72)] public List<int> Values { get; set; } = new();
        [ContainerField(80)] public List<LinearTransform> Transforms { get; set; } = new();
    }
}
