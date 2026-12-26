using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using fb;
using RimeLib.Frostbite.Core;
using RimeLib.Toolkit.Authoring;
using RimeLib.Toolkit.Frostbite1_5;
using RimeLib.Toolkit.Frostbite2_0.Authoring;
using Xunit;

namespace RimeLib.Tests.Building;

public class AmbienceTest
{
    [Theory]
    [InlineData("fx_amb_mp06_sandmist_xxl", EffectKind.Dust, 4, "fx/ambient/levelspecific/mp_12/fx_amb_mp12_sandmist_01_xl")]
    [InlineData("fx_amb_mp06_smokepillardense_xxl", EffectKind.SmokeColumn, 4, "fx/ambient/generic/firesmoke/smoke/smokepillars/background/fx_amb_generic_background_smokepillar_l_01")]
    [InlineData("fx_ambwar_mp06_heavyfire_l_01", EffectKind.Fire, 2, "fx/ambient/generic/firesmoke/fire/generic/fx_amb_generic_fire_l_01")]
    [InlineData("fx_amb_mp06_debris_flying_area_m", EffectKind.Litter, 1, "fx/ambient/generic/debris/flyingtrash/fx_amb_generic_flyingtrash_01_looping")]
    [InlineData("fx_amb_mp07_snowstorm_xl", EffectKind.Snow, 3, "fx/ambient/generic/mist/fx_amb_mist_softmist_m")]
    [InlineData("fx_amb_mp12_frostymist_area_m", EffectKind.Snow, 1, "fx/ambient/generic/mist/fx_amb_mist_softmist_m")]
    [InlineData("fx_amb_nam_mp03_groundmist_area_m", EffectKind.Mist, 1, "fx/ambient/levelspecific/mp_03/fx_amb_mp03_dustfog_m")]
    [InlineData("fx_amb_sp5_groundsmoke_xl", EffectKind.GroundSmoke, 3, "fx/ambient/levelspecific/sp_03/fx_amb_sp03_dustfog_m")]
    [InlineData("fx_amb_mp04_debirs_area_m", EffectKind.Litter, 1, "fx/ambient/generic/debris/flyingtrash/fx_amb_generic_flyingtrash_01_looping")]
    [InlineData("fx_ambwar_mp05_cruisebattery", null, 1, null)]
    public void ReadsTheKindAndTheSizeOfAnEffectFromItsName(string p_Name, EffectKind? p_Kind, int p_Size, string? p_Expected)
    {
        var s_Effect = AmbienceReader.Effect("1", p_Name, Matrix4x4.CreateRotationY(0.5f) * Matrix4x4.CreateTranslation(1, 2, 3));

        Assert.Equal((p_Kind, p_Size, new Vector3(1, 2, 3)), (s_Effect.Kind, s_Effect.Size, s_Effect.At));
        Assert.Equal(0.5f, s_Effect.Turn, 5);
        Assert.Equal(p_Expected, Ambience.Effect(s_Effect));
    }

    [Theory]
    [InlineData("fx_ambwar_mp05_cruisebattery_groundsmoke", true)]
    [InlineData("fx_amb_mp12_snowstorm_l", false)]
    [InlineData("fx_amb_mp04_heavyfire_l", false)]
    public void SmokeThatASequenceStartsIsOfABlast(string p_Name, bool p_Expected) =>
        Assert.Equal(p_Expected, AmbienceReader.IsOfBlast(AmbienceReader.Effect("1", p_Name, Matrix4x4.Identity).Kind));

    [Theory]
    [InlineData("mp06_ambient_desert_beach_01", SoundscapeKind.Shore)]
    [InlineData("mp06_ambient_desert_field_01", SoundscapeKind.Field)]
    [InlineData("mp06_ambient_desert_village_01", SoundscapeKind.Town)]
    [InlineData("mp01_ambient_area_base_01", SoundscapeKind.Industry)]
    [InlineData("something", null)]
    public void ReadsTheKindOfASoundFromItsName(string p_Name, SoundscapeKind? p_Kind) => Assert.Equal(p_Kind, AmbienceReader.Sound(p_Name));

    [Fact]
    public void LinksEachSoundToItsArea()
    {
        List<Vector3> s_Corners = [new(0, 5, 0), new(10, 5, 0), new(0, 5, 10)];
        ImportedSoundscape Sound(string p_Id, SoundscapeKind? p_Kind) => new(p_Id, p_Id, p_Kind, s_Corners, 120, 20);

        var s_Partition = Ambience.Sounds([Sound("a", SoundscapeKind.Shore), Sound("b", null), Sound("c", SoundscapeKind.Forest)], "Levels/A/Ambience",
            p_Name => ((GUID)AssetIds.For(p_Name, "partition"), (GUID)AssetIds.For(p_Name, "instance")), TextWriter.Null)!;

        var s_Prefab = (PrefabBlueprint)s_Partition.PrimaryInstance;
        Assert.Equal(4, s_Prefab.Objects.Count);
        Assert.Equal([0, 1, 2, 3], s_Partition.InstanceMap.Values.OfType<GameObjectData>().Select(p_O => (int)p_O.IndexInBlueprint).Order());
        Assert.Equal(2, s_Prefab.LinkConnections.Count);
        foreach (var s_Link in s_Prefab.LinkConnections)
        {
            var s_Area = Assert.Single(s_Partition.InstanceMap, p_I => s_Link.Target.InstanceId.ToString() == p_I.Key.ToString()).Value;
            Assert.Equal((120, 3, true), (((VolumeVectorShapeData)s_Area).Height, ((VolumeVectorShapeData)s_Area).Points.Count, ((VolumeVectorShapeData)s_Area).IsClosed));
        }

        Assert.Null(Ambience.Sounds([Sound("b", null)], "Levels/A/Ambience", null!, TextWriter.Null));
    }
}
