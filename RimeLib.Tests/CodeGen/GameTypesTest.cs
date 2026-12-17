extern alias Havana;
extern alias Venice;
extern alias Warsaw;

using System;
using System.IO;
using System.Linq;
using System.Reflection;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using RimeLib.IO;
using RimeLib.Serialization;
using RimeLib.Serialization.Types;
using Xunit;

namespace RimeLib.Tests.CodeGen;

/// <summary>
/// The generated game types assemblies (built from the checked-in schemas by generate_types) behind the
/// shared interfaces: PLAN_MULTIGAME.md, phase 3. No game install needed.
/// </summary>
public class GameTypesTest
{
    private static readonly ITypeFactory s_Venice = new Venice::RimeLib.Serialization.Venice.VeniceTypeFactory();
    private static readonly ITypeFactory s_Warsaw = new Warsaw::RimeLib.Serialization.Warsaw.WarsawTypeFactory();
    private static readonly ITypeFactory s_Havana = new Havana::RimeLib.Serialization.Havana.HavanaTypeFactory();

    private static string AssemblyOf(object p_Object) => p_Object.GetType().Assembly.GetName().Name!;

    /// <summary>The value of the game class's own property, as the readers and writers see it.</summary>
    private static object? GameValue(object p_Object, string p_Property) =>
        p_Object.GetType().GetProperty(p_Property, BindingFlags.Public | BindingFlags.Instance)!.GetValue(p_Object);

    [Fact]
    public void EachGamesFactory_CreatesItsOwnClass()
    {
        Assert.Equal("RimeLib.Serialization.Warsaw", AssemblyOf(s_Warsaw.Create<IMeshAsset>()));
        Assert.Equal("RimeLib.Serialization.Havana", AssemblyOf(s_Havana.Create<IMeshAsset>()));
        Assert.Equal("RimeLib.Serialization.Venice", AssemblyOf(s_Venice.Create<IMeshAsset>()));
        Assert.Equal("MeshAsset", s_Warsaw.ClassOf(typeof(IMeshAsset))!.Name);

        Assert.Null(s_Warsaw.TryCreate<IEbxSerializable>());
        Assert.Throws<TypeNotInGameException>(() => s_Warsaw.Create<IEbxSerializable>());

        foreach (var s_Factory in new[] { s_Venice, s_Warsaw, s_Havana })
            Assert.Equal(s_Factory.Game, s_Factory.GetType().Assembly.GetCustomAttribute<GameTypesAttribute>()!.Game);
    }

    [Fact]
    public void AnEnum_IsTheGamesOwnInTheClassAndSharedInTheInterface()
    {
        var s_Mesh = s_Warsaw.Create<IMeshAsset>();

        s_Mesh.EnlightenType = EnlightenType.EnlightenType_Static;

        Assert.Equal(EnlightenType.EnlightenType_Static, s_Mesh.EnlightenType);
        var s_GameValue = GameValue(s_Mesh, nameof(IMeshAsset.EnlightenType))!;
        Assert.Equal("fb.Render.EnlightenType", s_GameValue.GetType().FullName);
        Assert.Equal("EnlightenType_Static", s_GameValue.ToString());
    }

    [Fact]
    public void AnEnumAlias_MapsARenamedMember()
    {
        // overrides.json: BF3's AntSpeedLevel_Jog_DEPRECATED_DO_NOT_USE is the shared AntSpeedLevel_Jog.
        var s_Task = s_Venice.Create<IAILocoBaseTaskData>();
        s_Task.SpeedLevelChange = AntSpeedLevel.AntSpeedLevel_Jog;

        Assert.Equal("AntSpeedLevel_Jog_DEPRECATED_DO_NOT_USE", GameValue(s_Task, nameof(IAILocoBaseTaskData.SpeedLevelChange))!.ToString());
        Assert.Equal(AntSpeedLevel.AntSpeedLevel_Jog, s_Task.SpeedLevelChange);
    }

    [Fact]
    public void AFieldTheGameDoesntHave_ReadsAsDefaultAndThrowsWhenSet()
    {
        var s_Warsaw = GameTypesTest.s_Warsaw.Create<IMeshAsset>();
        var s_Havana = GameTypesTest.s_Havana.Create<IMeshAsset>();

        Assert.False(s_Warsaw.HasField(nameof(IMeshAsset.ManualDrawOrderEnable)));
        Assert.False(s_Warsaw.ManualDrawOrderEnable);
        var s_Exception = Assert.Throws<FieldNotInGameException>(() => s_Warsaw.ManualDrawOrderEnable = true);
        Assert.Equal(("Warsaw", "MeshAsset", "ManualDrawOrderEnable"), (s_Exception.Game, s_Exception.Type, s_Exception.Field));

        Assert.True(s_Havana.HasField(nameof(IMeshAsset.ManualDrawOrderEnable)));
        s_Havana.ManualDrawOrderEnable = true;
        Assert.True(s_Havana.ManualDrawOrderEnable);

        Assert.True(s_Warsaw.HasField(nameof(IMeshAsset.LodScale)));
    }

    [Fact]
    public void AnEnumArray_IsAViewOfTheGamesList()
    {
        var s_Settings = s_Warsaw.Create<IChatSettings>();

        s_Settings.Channels.Add(ChatChannelType.CctTeam);
        s_Settings.Channels = [ChatChannelType.CctSquad, ChatChannelType.CctSayAll];

        Assert.Equal([ChatChannelType.CctSquad, ChatChannelType.CctSayAll], s_Settings.Channels);
        var s_GameList = (System.Collections.IList)GameValue(s_Settings, nameof(IChatSettings.Channels))!;
        Assert.Equal(["CctSquad", "CctSayAll"], s_GameList.Cast<object>().Select(p_V => p_V.ToString()));
    }

    [Fact]
    public void TheWritersCheck_RefusesAnotherGamesStruct()
    {
        var s_Entity = s_Warsaw.Create<IStaticModelEntityData>();
        EbxObjects.CheckSameGame([s_Entity]);

        // Compiles: the field holds the interface. Only the writer can tell.
        s_Entity.NetworkInfo = s_Havana.Create<IStaticModelNetworkInfo>();

        var s_Exception = Assert.Throws<InvalidOperationException>(() => EbxObjects.CheckSameGame([s_Entity]));
        Assert.Contains("StaticModelEntityData.NetworkInfo holds fb.GameShared.StaticModelNetworkInfo from RimeLib.Serialization.Havana, expected RimeLib.Serialization.Warsaw", s_Exception.Message);
    }

    [Fact]
    public void TheWritersCheck_TakesTheSharedMathTypesAsEveryGames()
    {
        var s_Entity = s_Warsaw.Create<IStaticModelEntityData>();
        s_Entity.Transform = new LinearTransform { trans = new Vec3 { x = 1 } };

        // The same class whichever game's object holds it, and no game's: nothing to refuse.
        EbxObjects.CheckSameGame([s_Entity]);
        Assert.IsType<LinearTransform>(s_Havana.Create<IStaticModelEntityData>().Transform);
    }

    [Fact]
    public void TypeTests_FollowEachGamesOwnHierarchy()
    {
        // WeaponEntityData derives GameEntityData in BF3, GameComponentEntityData in BF4 (which has no
        // GameEntityData): `is` answers by the object's own game.
        var s_Bf3 = s_Venice.ClassOf(typeof(IWeaponEntityData))!;
        var s_Bf4 = s_Warsaw.ClassOf(typeof(IWeaponEntityData))!;

        Assert.True(s_Bf3.IsAssignableTo(typeof(IGameEntityData)));
        Assert.False(s_Bf4.IsAssignableTo(typeof(IGameEntityData)));
        Assert.True(s_Bf4.IsAssignableTo(typeof(IGameComponentEntityData)));
        Assert.False(s_Bf3.IsAssignableTo(typeof(IGameComponentEntityData)));

        // Both games' share the agreed base, and the members either reaches through the bases they disagree on.
        Assert.True(s_Bf4.IsAssignableTo(typeof(ISpatialEntityData)));
        static (bool, RefArray<IGameObjectData>) Members(IWeaponEntityData p_Weapon) => (p_Weapon.Enabled, p_Weapon.Components);
        _ = (Func<IWeaponEntityData, (bool, RefArray<IGameObjectData>)>)Members;
    }

    [Fact]
    public void AnObjectsIdAndPartition_AreOnItsInterface()
    {
        var s_Mesh = s_Warsaw.Create<IMeshAsset>();
        var s_Id = new DataContainerId.Index(3);

        s_Mesh.InstanceId = s_Id;

        Assert.Equal(s_Id, ((DataContainerBase)s_Mesh).InstanceId);
        Assert.Null(s_Mesh.Partition);
    }

    [Fact]
    public void Json_ReadsInterfaceTypedStructsAsTheGamesClasses()
    {
        var s_Settings = new JsonSerializerSettings { Converters = { new InterfaceJsonConverter(s_Havana), new StringEnumConverter() } };
        var s_Class = s_Havana.ClassOf(typeof(ILevelDescriptionAsset))!;

        var s_Asset = (ILevelDescriptionAsset)JsonConvert.DeserializeObject(
            """{ "Categories": [ { "Category": "GameMode", "Mode": [ "Conquest" ] } ], "Description": { "Name": "Downtown" } }""", s_Class, s_Settings)!;

        var s_Category = Assert.Single(s_Asset.Categories);
        Assert.Equal("RimeLib.Serialization.Havana", AssemblyOf(s_Category));
        Assert.Equal(("GameMode", "Conquest"), (s_Category.Category, s_Category.Mode.Single()));
        Assert.Equal("RimeLib.Serialization.Havana", AssemblyOf(s_Asset.Description));
    }

    [Fact]
    public void Venice_SerializesAStructHeldAsItsInterfaceInTheFileLayout()
    {
        // AILocoCoverTaskData: 96 bytes in BF3's files, WantedPos (a Vec3) at 48, CoverType at 0.
        var s_Task = s_Venice.Create<IAILocoCoverTaskData>();
        s_Task.WantedPos.x = 1.5f;
        s_Task.CoverType = AntCoverEnum.AntCoverEnum_Prone;

        using var s_Stream = new MemoryStream();
        using (var s_Writer = new RimeWriter(s_Stream, p_ShouldDispose: false))
            s_Task.Serialize(s_Writer, new NullEbxWriter());

        var s_Bytes = s_Stream.ToArray();
        Assert.Equal(96, s_Bytes.Length);
        Assert.Equal(1.5f, BitConverter.ToSingle(s_Bytes, 48));
        Assert.Equal(5, BitConverter.ToInt32(s_Bytes, 0));
    }

    private sealed class NullEbxWriter : IEbxWriter
    {
        public uint WriteImport(CtrRefBase p_CtrRef) => 0;
        public uint WriteString(string p_String) => 0;
        public (RimeWriter, uint) GetArrayWriter(Type p_ArrayType, int p_ElementCount) => (new RimeWriter(new MemoryStream()), 0);
        public void Dispose() { }
    }
}
