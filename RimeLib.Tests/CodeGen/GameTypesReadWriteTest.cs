extern alias Havana;
extern alias Venice;
extern alias Warsaw;

using System;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using RimeLib.Frostbite.Core;
using RimeLib.IO;
using RimeLib.IO.Conversion;
using RimeLib.Serialization;
using RimeLib.Serialization.Frostbite2013_2;
using RimeLib.Serialization.Frostbite2013_2.Ebx;
using RimeLib.Serialization.Types;
using RimeLib.Tests.Modding;
using Xunit;
using Fb2_0 = RimeLib.Serialization.Frostbite2_0;

namespace RimeLib.Tests.CodeGen;

/// <summary>
/// The engines reading and writing a game's types (PLAN_MULTIGAME.md, phase 4): each game's resolver holds
/// only its own types, 2013.2 keeps layouts per game, and 2.0 writes and reads a partition of BF3's
/// generated, interface-typed classes. No game install needed.
/// </summary>
public class GameTypesReadWriteTest
{
    private static GameTypes Venice => GameTypes.FromAssembly(typeof(Venice::RimeLib.Serialization.Venice.VeniceTypeFactory).Assembly);
    private static GameTypes Warsaw => GameTypes.FromAssembly(typeof(Warsaw::RimeLib.Serialization.Warsaw.WarsawTypeFactory).Assembly);
    private static GameTypes Havana => GameTypes.FromAssembly(typeof(Havana::RimeLib.Serialization.Havana.HavanaTypeFactory).Assembly);

    private static GUID Guid(string p_Text) => new(System.Guid.Parse(p_Text));

    private static void Id(IDataContainerBase p_Instance, GUID p_Guid) => p_Instance.InstanceId = new DataContainerId.Guid(p_Guid);

    private static readonly GUID s_PartitionGuid = Guid("11111111-0000-0000-0000-000000000001");
    private static readonly GUID s_ModelGuid = Guid("22222222-0000-0000-0000-000000000001");
    private static readonly GUID s_MeshGuid = Guid("33333333-0000-0000-0000-000000000001");
    private static readonly GUID s_ChatGuid = Guid("44444444-0000-0000-0000-000000000001");
    private static readonly GUID s_ElsewhereGuid = Guid("55555555-0000-0000-0000-000000000001");

    [Fact]
    public void AGamesTypes_LoadByInternalNameOncePerGame()
    {
        Assert.True(GameTypes.TryLoad("Warsaw", out var s_Warsaw));
        Assert.Same(Warsaw, s_Warsaw);
        Assert.Equal(("Warsaw", RimeLib.Frostbite.EngineType.Frostbite2013_2), (s_Warsaw.Game, s_Warsaw.Engine));
        Assert.Equal(RimeLib.Frostbite.EngineType.Frostbite2_0, Venice.Engine);
        Assert.Equal("RimeLib.Serialization.Havana", GameTypes.AssemblyName("Havana"));

        // Not a game: an engine assembly, the interfaces, something that isn't there, or not a name at all.
        foreach (var s_Name in new[] { "Frostbite2013_2", "Types", "NoSuchGame", "../Warsaw", "" })
            Assert.False(GameTypes.TryLoad(s_Name, out _), s_Name);
    }

    [Fact]
    public void AGamesResolver_HoldsOnlyItsOwnTypes()
    {
        var s_Warsaw = Warsaw.FindType("MeshAsset")!;
        var s_Havana = Havana.FindType("MeshAsset")!;

        Assert.Equal(Warsaw.Factory.ClassOf(typeof(IMeshAsset)), s_Warsaw);
        Assert.NotEqual(s_Warsaw, s_Havana);
        Assert.True(Warsaw.FindType("EnlightenType")!.IsEnum);
        // The math types are one shared class every game resolves.
        Assert.Equal(typeof(LinearTransform), Warsaw.FindType("LinearTransform"));
        Assert.Equal(typeof(LinearTransform), Havana.FindType("LinearTransform"));

        // Hardline's own type; BF4 has no such type and doesn't borrow the engine's or another game's.
        Assert.NotNull(Havana.FindType("LevelDescriptionInclusionCategory"));
        Assert.Null(Warsaw.FindType("NoSuchType"));
        Assert.Same(Warsaw, GameTypes.Of(s_Warsaw));
        Assert.Null(GameTypes.Of(typeof(fb.MeshAsset)));
    }

    [Fact]
    public void Frostbite2013_2_KeepsLayoutsPerGame()
    {
        Assert.NotSame(EbxLayoutLibrary.For(Warsaw), EbxLayoutLibrary.For(Havana));
        Assert.Same(EbxLayoutLibrary.For(Warsaw), EbxLayoutLibrary.ForClass(Warsaw.FindType("MeshAsset")!));
        Assert.NotSame(EbxLayoutLibrary.Shared, EbxLayoutLibrary.For(Warsaw));

        // The engine's own types (until phase 5 removes them), which a session without a game name reads with, share one library as before.
        Assert.Same(EbxLayoutLibrary.Shared, EbxLayoutLibrary.For(EngineInterfaceRegistry.Create<IContainerTypeResolverFactory>(RimeLib.Frostbite.EngineType.Frostbite2013_2).Create([])));
        Assert.Same(EbxLayoutLibrary.Shared, EbxLayoutLibrary.ForClass(typeof(fb.MeshAsset)));
    }

    [Fact]
    public void Frostbite2013_2_ReadsJsonAsTheGamesClasses()
    {
        var s_Mesh = Warsaw.Factory.Create<IRigidMeshAsset>();
        Id(s_Mesh, s_MeshGuid);
        s_Mesh.Name = "props/crate";
        s_Mesh.EnlightenType = EnlightenType.EnlightenType_Static;
        var s_Partition = new DatabasePartition { Name = "props/crate", PartitionGuid = s_PartitionGuid, PrimaryInstanceGuid = s_MeshGuid };
        s_Partition.AddInstance((DataContainerBase)s_Mesh);

        var s_Read = DatabasePartition.FromJsonStream(new StringReader(s_Partition.ToJsonString()), Warsaw);

        var s_ReadMesh = Assert.IsAssignableFrom<IRigidMeshAsset>(s_Read.PrimaryInstance);
        Assert.Same(Warsaw, GameTypes.Of(s_ReadMesh.GetType()));
        Assert.Equal(("props/crate", EnlightenType.EnlightenType_Static), (s_ReadMesh.Name, s_ReadMesh.EnlightenType));
    }

    /// <summary>
    /// A BF3 partition of every kind of field, built through the interfaces: a struct and lists of structs
    /// (held as interfaces, nested), references and a reference list (internal and imported), an enum, an
    /// enum list, strings.
    /// </summary>
    private static Fb2_0.Ebx.DatabasePartition Bf3Partition()
    {
        var s_Types = Venice.Factory;

        var s_Model = s_Types.Create<IStaticModelEntityData>();
        Id(s_Model, s_ModelGuid);
        s_Model.Enabled = true;
        s_Model.BoneCount = 3;
        s_Model.Transform.trans.x = 12.5f;
        s_Model.Mesh.SetValue(s_PartitionGuid, new DataContainerId.Guid(s_MeshGuid));
        s_Model.Components.Add(new CtrRef<IGameObjectData>(s_ElsewhereGuid, new DataContainerId.Guid(s_ElsewhereGuid)));
        for (var i = 0; i < 2; ++i)
        {
            var s_Pose = new LinearTransform();
            s_Pose.up.y = i + 1;
            s_Model.BasePoseTransforms.Add(s_Pose);
        }
        var s_Range = new IndexRange { Last = 9 };
        s_Model.NetworkInfo.PartNetworkIdRanges.Add(s_Range);

        var s_Mesh = s_Types.Create<IRigidMeshAsset>();
        Id(s_Mesh, s_MeshGuid);
        s_Mesh.Name = "props/crate";
        s_Mesh.EnlightenType = EnlightenType.EnlightenType_Static;

        var s_Chat = s_Types.Create<IChatSettings>();
        Id(s_Chat, s_ChatGuid);
        s_Chat.Name = "chat";
        s_Chat.Channels = [ChatChannelType.CctTeam, ChatChannelType.CctSquad];
        s_Chat.AntiSpam.NotificationSid = "ID_SPAM";

        var s_Partition = new Fb2_0.Ebx.DatabasePartition { Name = "props/crate", PartitionGuid = s_PartitionGuid, PrimaryInstanceGuid = s_ModelGuid };
        foreach (var s_Instance in new object[] { s_Model, s_Mesh, s_Chat })
            s_Partition.AddInstance((DataContainerBase)s_Instance);
        return s_Partition;
    }

    private static byte[] Write(Fb2_0.Ebx.DatabasePartition p_Partition)
    {
        var s_Stream = new MemoryStream();
        using (var s_Writer = new RimeWriter(s_Stream, Endianness.LittleEndian, false))
            new Fb2_0.Ebx.EbxWriter().Serialize(s_Writer, p_Partition);
        return s_Stream.ToArray();
    }

    private static Fb2_0.Ebx.DatabasePartition Read(byte[] p_Bytes, IContainerTypeResolver p_Types)
    {
        using var s_Reader = new Fb2_0.Ebx.EbxReader(p_Types);
        return s_Reader.ParsePartition("props/crate", new ChangeEntryTest.BytesVariant(p_Bytes));
    }

    [Fact]
    public void Frostbite2_0_WritesAndReadsAGamesTypes()
    {
        var s_Bytes = Write(Bf3Partition());
        var s_Read = Read(s_Bytes, Venice);

        Assert.All(s_Read.Instances, p_I => Assert.Same(Venice, GameTypes.Of(p_I.GetType())));

        var s_Model = Assert.IsAssignableFrom<IStaticModelEntityData>(s_Read.PrimaryInstance);
        Assert.True(s_Model.Enabled);
        Assert.Equal(3u, s_Model.BoneCount);
        Assert.Equal(12.5f, s_Model.Transform.trans.x);
        Assert.Equal(new DataContainerId.Guid(s_MeshGuid), s_Model.Mesh.InstanceId);
        Assert.Equal(s_ElsewhereGuid, Assert.Single(s_Model.Components).PartitionGuid);
        Assert.Equal([1f, 2f], s_Model.BasePoseTransforms.Select(p_T => p_T.up.y));
        Assert.Equal(9u, Assert.Single(s_Model.NetworkInfo.PartNetworkIdRanges).Last);

        var s_Mesh = s_Read.Instances.OfType<IRigidMeshAsset>().Single();
        Assert.Equal(("props/crate", EnlightenType.EnlightenType_Static), (s_Mesh.Name, s_Mesh.EnlightenType));

        var s_Chat = s_Read.Instances.OfType<IChatSettings>().Single();
        Assert.Equal([ChatChannelType.CctTeam, ChatChannelType.CctSquad], s_Chat.Channels);
        Assert.Equal("ID_SPAM", s_Chat.AntiSpam.NotificationSid);

        // Written again, the same bytes; and through JSON too.
        Assert.Equal(s_Bytes, Write(s_Read));
        var s_FromJson = Fb2_0.Ebx.DatabasePartition.FromJsonStream(new StringReader(s_Read.ToJsonString(Formatting.Indented)), Venice);
        Assert.Equal(s_Bytes, Write(s_FromJson));
    }

    [Fact]
    public void Frostbite2_0_WritesTheFileLayoutsDescriptors()
    {
        var s_Read = Read(Write(Bf3Partition()), Fb2_0.ContainerTypeResolver.Instance);

        // The engine's own types read it too: the descriptors are the game's classes', not the interfaces'.
        var s_Model = Assert.IsType<fb.StaticModelEntityData>(s_Read.PrimaryInstance);
        Assert.Equal(12.5f, s_Model.Transform.trans.x);
        Assert.Equal(2, s_Model.BasePoseTransforms.Count);
        Assert.Equal([fb.ChatChannelType.CctTeam, fb.ChatChannelType.CctSquad], s_Read.Instances.OfType<fb.ChatSettings>().Single().Channels);
    }

    [Fact]
    public void Frostbite2_0_RefusesToMixGames()
    {
        var s_Partition = Bf3Partition();
        var s_Engine = new fb.ReferenceObjectData { InstanceId = new DataContainerId.Guid(s_ElsewhereGuid) };
        s_Partition.AddInstance(s_Engine);

        Assert.Throws<InvalidOperationException>(() => Write(s_Partition));
    }
}
