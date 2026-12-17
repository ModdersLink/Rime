extern alias Venice;
using System;
using System.Linq;
using Venice::fb;
using RimeLib.Editor.Documents;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;
using Xunit;
using TypeLibrary2_0 = RimeLib.Serialization.Frostbite2_0.EbxTypeLibrary;

namespace RimeLib.Tests.Editor;

public class PartitionDocumentTest
{
    private static readonly GUID s_PartitionGuid = new(Guid.Parse("11111111-0000-0000-0000-000000000010"));
    private static readonly GUID s_BlueprintGuid = new(Guid.Parse("22222222-0000-0000-0000-000000000020"));
    private static readonly GUID s_ObjectGuid = new(Guid.Parse("33333333-0000-0000-0000-000000000030"));

    /// <summary>A Frostbite 2.0 prefab with one placed object and one event connection to it, built in memory.</summary>
    private static PartitionDocument Prefab()
    {
        var s_Object = new ReferenceObjectData { InstanceId = new DataContainerId.Guid(s_ObjectGuid), Excluded = true };
        s_Object.BlueprintTransform.trans.x = 1.5f;
        s_Object.BlueprintTransform.trans.y = 2f;

        var s_Blueprint = new PrefabBlueprint { InstanceId = new DataContainerId.Guid(s_BlueprintGuid), Name = "levels/test/prefab" };
        s_Blueprint.Objects.Add(new CtrRef<RimeLib.Serialization.Types.IGameObjectData>(s_PartitionGuid, s_ObjectGuid));
        s_Blueprint.EventConnections.Add(new EventConnection
        {
            Source = new CtrRef<RimeLib.Serialization.Types.IDataContainer>(s_PartitionGuid, s_BlueprintGuid),
            Target = new CtrRef<RimeLib.Serialization.Types.IDataContainer>(s_PartitionGuid, s_ObjectGuid),
        });

        // A placed object listed first, to check the primary instance still comes first.
        var s_Partition = new TypeLibrary2_0().CreatePartition("levels/test/prefab", s_PartitionGuid, s_BlueprintGuid, [s_Object, s_Blueprint]);
        return new PartitionDocument(null!, "levels/test/prefab", s_Partition);
    }

    [Fact]
    public void Instances_PrimaryFirst_AndDescribed()
    {
        var s_Document = Prefab();

        Assert.IsType<PrefabBlueprint>(s_Document.Instances[0]);
        Assert.Equal(2, s_Document.Instances.Count);
        Assert.Same(s_Document.Instances[0], s_Document.SelectedInstance);
        Assert.Equal("PrefabBlueprint levels/test/prefab", PartitionDocument.Describe(s_Document.Instances[0]));
        Assert.Equal($"ReferenceObjectData {s_ObjectGuid}", PartitionDocument.Describe(s_Document.Instances[1]));
    }

    [Fact]
    public void Properties_BaseClassFirst_WithPaths_AndLiveValues()
    {
        var s_Document = Prefab();
        var s_Object = (ReferenceObjectData)s_Document.Instances[1];
        var s_Nodes = PropertyNode.Of(s_Object);

        // Base classes first: nothing from ReferenceObjectData comes before a field of a base class.
        var s_FirstOwn = s_Nodes.ToList().FindIndex(p_N => p_N.Category == nameof(ReferenceObjectData));
        Assert.True(s_FirstOwn > 0);
        Assert.All(s_Nodes.Skip(s_FirstOwn), p_N => Assert.Equal(nameof(ReferenceObjectData), p_N.Category));

        var s_Transform = s_Nodes.Single(p_N => p_N.Name == nameof(ReferenceObjectData.BlueprintTransform));
        Assert.Equal(PropertyNodeKind.Struct, s_Transform.Kind);
        var s_Trans = s_Transform.Children.Single(p_N => p_N.Name == "trans");
        Assert.Equal("BlueprintTransform.trans", s_Trans.Path);
        Assert.Equal("1.5, 2, 0", s_Trans.DisplayValue);

        // Values are read from the object, not copied.
        s_Object.BlueprintTransform.trans.z = 3f;
        Assert.Equal("1.5, 2, 3", s_Trans.DisplayValue);
        Assert.Equal("true", s_Nodes.Single(p_N => p_N.Name == nameof(ReferenceObjectData.Excluded)).DisplayValue);
    }

    [Fact]
    public void Arrays_AndReferences_Resolve_AndFollowSelects()
    {
        var s_Document = Prefab();
        var s_Objects = PropertyNode.Of(s_Document.Instances[0]).Single(p_N => p_N.Name == nameof(PrefabBlueprint.Objects));

        Assert.Equal(PropertyNodeKind.Array, s_Objects.Kind);
        Assert.Equal("1 item", s_Objects.DisplayValue);
        var s_Element = Assert.Single(s_Objects.Children);
        Assert.Equal("Objects[0]", s_Element.Path);
        Assert.Equal(PropertyNodeKind.Reference, s_Element.Kind);

        var s_Ref = (CtrRefBase)s_Element.Value!;
        Assert.Equal(ReferenceTargetKind.Internal, s_Document.Resolve(s_Ref).Kind);
        Assert.Equal($"ReferenceObjectData {s_ObjectGuid}", s_Document.Describe(s_Ref));
        Assert.Equal("null", s_Document.Describe(new CtrRefBase()));

        var s_Changes = 0;
        s_Document.SelectionChanged += (_, _) => s_Changes++;
        s_Document.Follow(s_Ref);
        Assert.Same(s_Document.Instances[1], s_Document.SelectedInstance);
        s_Document.Follow(s_Ref);
        Assert.Equal(1, s_Changes);
    }

    [Fact]
    public void Connections_AreFoundByShape()
    {
        var s_Connection = Assert.Single(Prefab().Connections);

        Assert.Equal("Event", s_Connection.Kind);
        Assert.Equal("EventConnections[0]", s_Connection.Path);
        Assert.Equal(s_BlueprintGuid, ((DataContainerId.Guid)s_Connection.Source.InstanceId).Id);
        Assert.Equal(s_ObjectGuid, ((DataContainerId.Guid)s_Connection.Target.InstanceId).Id);
        Assert.Equal("event 0x00000000", s_Connection.SourcePort);
    }
}
