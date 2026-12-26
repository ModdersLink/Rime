using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using fb;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization.Frostbite1_5;
using RimeLib.Tests.Frostbite1_5;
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
    // Puffs of 1.5 m that last 3 s, beside the first station of a level.
    [InlineData("fx_amb_mp04_smokepillarsoft_s", 4.5f, "smoke/smokepillars/generic/fx_dark_smoke_01_m")]
    // The same size in the name, but puffs of 7 and of 45 m.
    [InlineData("fx_amb_mp12_smokepillarsoft_xl", 56f, "smoke/smokepillars/generic/fx_dark_smoke_01_l")]
    [InlineData("fx_amb_mp2_citydistant_smokepillar_xl", 720f, "smoke/smokepillars/background/fx_amb_generic_background_smokepillar_m_01")]
    [InlineData("fx_amb_mp09_fire_s", 15f, "fire/generic/fx_amb_generic_fire_m_01")]
    [InlineData("fx_amb_mp01_fire_xxl_city", 1200f, "fire/background/fx_amb_generic_fire_background_l_01")]
    // It has no flames.
    [InlineData("fx_amb_mp01_fire_smokedrift_m", 40f, "smoke/smokepillars/generic/fx_dark_smoke_01_l")]
    public void SmokeAndFireAreAsLargeAsTheirPuffs(string p_Name, float p_Reach, string p_Expected) =>
        Assert.Equal("fx/ambient/generic/firesmoke/" + p_Expected, Ambience.Effect(AmbienceReader.Effect("1", p_Name, Matrix4x4.Identity) with { Reach = p_Reach }));

    [Theory]
    [InlineData(0.7f, "generic/fx_amb_generic_fire_s_01")]
    [InlineData(1.5f, "generic/fx_amb_generic_fire_m_01")]
    [InlineData(3f, "generic/fx_amb_generic_fire_l_01")]
    [InlineData(8f, "generic/fx_amb_generic_fire_l_01")]
    public void AFireWithoutSmokeIsAsLargeAsItsFlames(float p_Reach, string p_Expected) =>
        Assert.Equal("fx/ambient/generic/firesmoke/fire/" + p_Expected, Ambience.Effect(new ImportedEffect("1", "groundfire", EffectKind.Flames, 1, default, 0, p_Reach)));

    [Fact]
    public void OnlyAFireWithoutASmokeEmitterIsFlames()
    {
        var s_Fire = AmbienceReader.Effect("1", "fx_amb_groundfire_area_l", Matrix4x4.Identity);
        var (s_Flames, s_Smoke) = (Emitter("levels/a/em_groundfire_fire"), Emitter("levels/a/em_groundfire_smoke"));
        Assert.Equal((EffectKind.Flames, 4f), (AmbienceReader.Measured(s_Fire, [s_Flames]).Kind, AmbienceReader.Measured(s_Fire, [s_Flames]).Reach));
        Assert.Equal((EffectKind.Fire, 24f), (AmbienceReader.Measured(s_Fire, [s_Flames, s_Smoke]).Kind, AmbienceReader.Measured(s_Fire, [s_Flames, s_Smoke]).Reach));
        Assert.Equal(s_Fire, AmbienceReader.Measured(s_Fire, []));
    }

    /// <summary>An emitter of puffs of 8 m that grow to half their size and last six seconds.</summary>
    private static DbxPartition Emitter(string p_Name)
    {
        var s_File = new DbxTest.Writer();
        s_File.Open("partition", ("guid", "P"), ("primaryInstance", "A"));
        void Instance(string p_Id, string p_Type, params (string Name, float[] Values)[] p_Fields)
        {
            s_File.Open("instance", ("guid", p_Id), ("type", p_Type));
            foreach (var (s_Name, s_Values) in p_Fields)
                s_File.Numbers("field", s_Values.SelectMany(p_V => BitConverter.GetBytes(BitConverter.SingleToInt32Bits(p_V)).Reverse()).ToArray(), 4, ("name", s_Name));
            if (p_Type == "UpdateSizeData")
            {
                s_File.Open("field", ("name", "Pre"), ("ref", "C"));
                s_File.Close();
            }

            s_File.Close();
        }

        Instance("A", "UpdateAgeData", ("Lifetime", [6]));
        Instance("S", "SpawnSizeData", ("Size", [8]));
        Instance("U", "UpdateSizeData");
        Instance("C", "PolynomialData", ("Coefficients", [0, 0, 1, 0]), ("ScaleValue", [0.5f]), ("MaxClamp", [1]));
        s_File.Close();

        return new DbxPartition(p_Name, s_File.ToArray());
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
