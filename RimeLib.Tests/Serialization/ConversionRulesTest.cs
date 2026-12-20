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

/// <summary>Frostbite 2013.2's rules for converting to Frostbite 2, and the conversion's rule kinds through them.</summary>
public class ConversionRulesTest
{
    private static readonly GUID s_PartitionGuid = new(Guid.Parse("11111111-2222-3333-4444-555555555555"));
    private static readonly GUID s_Primary = new(Guid.Parse("aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee"));

    private static PartitionConversion Conversion() => PartitionConversion.Between(EngineType.Frostbite2013_2, EngineType.Frostbite2_0);

    private static Bf4 Partition(params DataContainerBase[] p_Instances)
    {
        var s_Partition = new Bf4 { Name = "fx/test", PartitionGuid = s_PartitionGuid, PrimaryInstanceGuid = s_Primary };
        foreach (var s_Instance in p_Instances)
            s_Partition.InstanceMap.Add(s_Instance.InstanceId, s_Instance);
        return s_Partition;
    }

    private static CtrRefBase Ref(DataContainerBase p_Instance) => new(s_PartitionGuid, p_Instance.InstanceId);

    /// <summary>An emitter with a template for low and medium, one for high and ultra, and a processor each.</summary>
    private static Bf4 Emitter()
    {
        var s_Document = new fb.Emitter.ScalableEmitterDocument { InstanceId = new DataContainerId.Guid(s_Primary) };
        var s_Low = new fb.Emitter.EmitterTemplateData { InstanceId = new DataContainerId.Index(1), MaxCount = 10 };
        var s_High = new fb.Emitter.EmitterTemplateData
        {
            InstanceId = new DataContainerId.Index(2),
            MaxCount = 40,
            EmittableType = fb.Emitter.EmittableType.EmittableType_Quad,
            EmittableAlignment = fb.Emitter.EmittableAlignment.EmittableAlignment_Direction,
        };
        var s_LowSize = new fb.Emitter.SpawnSizeData { InstanceId = new DataContainerId.Index(3), Size = 1 };
        var s_HighSize = new fb.Emitter.SpawnSizeData { InstanceId = new DataContainerId.Index(4), Size = 2 };

        s_Document.TemplateDataLow.SetValue(Ref(s_Low));
        s_Document.TemplateDataMedium.SetValue(Ref(s_Low));
        s_Document.TemplateDataHigh.SetValue(Ref(s_High));
        s_Document.TemplateDataUltra.SetValue(Ref(s_High));
        s_Low.RootProcessor.SetValue(Ref(s_LowSize));
        s_High.RootProcessor.SetValue(Ref(s_HighSize));
        return Partition(s_Document, s_Low, s_High, s_LowSize, s_HighSize);
    }

    [Fact]
    public void MakesTheHighTemplateTheEmitterAndItsDocument()
    {
        var s_Partition = Conversion().Convert(Emitter());

        var s_Template = Assert.IsType<fb.EmitterTemplateData>(s_Partition.PrimaryInstance);
        var s_Document = s_Partition.Instances.OfType<fb.EmitterDocument>().Single();
        Assert.Equal(40u, s_Template.MaxCount);
        Assert.Equal(s_Template.InstanceId, s_Document.TemplateData.InstanceId);
        Assert.Equal(s_Template.RootProcessor.InstanceId, s_Document.RootProcessor.InstanceId);
        Assert.Equal(2, Assert.IsType<fb.SpawnSizeData>(s_Partition.Instances.Single(p_I => p_I.InstanceId == s_Template.RootProcessor.InstanceId)).Size);
        Assert.Equal("fx/test", s_Template.Name);
        Assert.Equal("fx/test", s_Document.Name);
    }

    [Fact]
    public void GivesAProcessorWithoutAnEvaluatorTheValueFrostbite2DoesItWith()
    {
        var s_Source = Emitter();
        var s_Color = new fb.Emitter.UpdateColorData { InstanceId = new DataContainerId.Index(5), Color = new fb.Core.Vec3 { x = 0.5f, y = 0.25f, z = 2 } };
        var s_Direction = new fb.Emitter.SpawnDirectionData { InstanceId = new DataContainerId.Index(6) };
        s_Source.InstanceMap.Add(s_Color.InstanceId, s_Color);
        s_Source.InstanceMap.Add(s_Direction.InstanceId, s_Direction);
        s_Source.InstanceMap.Values.OfType<fb.Emitter.SpawnSizeData>().Single(p_S => p_S.Size == 2).NextProcessor.SetValue(Ref(s_Color));
        s_Color.NextProcessor.SetValue(Ref(s_Direction));
        s_Color.EvaluatorInput = fb.Emitter.EmittableField.EfNormSpeed;

        var s_Processors = Conversion().Convert(s_Source).Instances.OfType<fb.ProcessorData>().ToList();
        Assert.Equal(fb.EmittableField.EfOne, s_Processors.OfType<fb.UpdateColorData>().Single().EvaluatorInput);

        (float, float, float, float) Values<T>() where T : fb.ProcessorData =>
            s_Processors.OfType<T>().Single().DefaultValues is var s_V ? (s_V.x, s_V.y, s_V.z, s_V.w) : default;
        Assert.Equal((1, 1, 1, 1), Values<fb.SpawnSizeData>());
        Assert.Equal((0.5f, 0.25f, 2, 1), Values<fb.UpdateColorData>());
        Assert.Equal((0, 1, 0, 0), Values<fb.SpawnDirectionData>());
    }

    [Fact]
    public void MakesOfEvaluatorsFrostbite2LacksItsNearestOnes()
    {
        var s_Source = Emitter();
        var s_Size = s_Source.InstanceMap.Values.OfType<fb.Emitter.SpawnSizeData>().Single(p_S => p_S.Size == 2);
        var s_Position = new fb.Emitter.SpawnPositionData { InstanceId = new DataContainerId.Index(5) };
        var s_Direction = new fb.Emitter.SpawnDirectionData { InstanceId = new DataContainerId.Index(6) };
        // Falls from 1 to 0.25 by 0.2, stays there and rises to 0.75 from 0.8 on.
        var s_Curve = new fb.Core.SplineCurve
        {
            SplineType = fb.Core.SplineType.SplineType_5ControlPoints,
            XValues0 = new fb.Core.Vec4 { x = 0, y = 0.2f, z = 0.5f, w = 0.8f },
            YValues0 = new fb.Core.Vec4 { x = 1, y = 0.25f, z = 0.25f, w = 0.25f },
            YValues3 = new fb.Core.Vec4 { x = 0.25f, y = 1, w = 0.75f },
        };
        var s_Spline = new fb.Emitter.SplineData { InstanceId = new DataContainerId.Index(7), SplineCurve = s_Curve };
        var s_Dome = new fb.Emitter.SuperSphereEvaluatorData
        {
            InstanceId = new DataContainerId.Index(8), OuterRadius = 3, StartZenithAngle = 0, EndZenithAngle = 90, Scale = new fb.Core.Vec3 { x = 1, y = 2, z = 1 },
        };
        var s_Constant = new fb.Emitter.DefaultEvaluatorData { InstanceId = new DataContainerId.Index(9), Values = new fb.Core.Vec4 { y = -1, z = 0.5f } };
        foreach (var s_Instance in new DataContainerBase[] { s_Position, s_Direction, s_Spline, s_Dome, s_Constant })
            s_Source.InstanceMap.Add(s_Instance.InstanceId, s_Instance);
        s_Size.NextProcessor.SetValue(Ref(s_Position));
        s_Position.NextProcessor.SetValue(Ref(s_Direction));
        s_Size.Pre.SetValue(Ref(s_Spline));
        s_Position.Pre.SetValue(Ref(s_Dome));
        s_Direction.Pre.SetValue(Ref(s_Constant));

        var s_Partition = Conversion().Convert(s_Source);

        T Evaluator<T>(fb.ProcessorData p_Of) => Assert.IsType<T>(s_Partition.Instances.Single(p_I => p_I.InstanceId == p_Of.Pre.InstanceId));
        var s_Sum = Evaluator<fb.PolynomialOperatorData>(s_Partition.Instances.OfType<fb.SpawnSizeData>().Single());
        static double Part(fb.PolynomialTempData p_P, double x) =>
            p_P.ScaleValue * System.Math.Clamp(((p_P.Coefficients.x * x + p_P.Coefficients.y) * x + p_P.Coefficients.z) * x + p_P.Coefficients.w, p_P.MinClamp, p_P.MaxClamp);
        Assert.Equal(fb.PolynomialOperation.Addition, s_Sum.Operation);
        foreach (var x in new[] { 0, 0.1, 0.2, 0.5, 0.8, 0.9, 1 })
            Assert.InRange(Part(s_Sum.FirstOperand, x) + Part(s_Sum.SecondOperand, x) - RimeLib.Serialization.Frostbite2013_2.EmitterCurves.Evaluate(s_Curve, (float)x), -0.05, 0.05);

        // The upper half of a sphere of radius 3, twice as high: a ball between the ground and 6.
        var s_Ball = Evaluator<fb.SphereEvaluatorData>(s_Partition.Instances.OfType<fb.SpawnPositionData>().Single());
        Assert.Equal((3f, 1f, 1f, 1f, 1f), (s_Ball.Radius, s_Ball.Scale.x, MathF.Round(s_Ball.Scale.y, 4), s_Ball.Scale.z, MathF.Round(s_Ball.Pivot.y, 4)));

        var s_Point = Evaluator<fb.SphereEvaluatorData>(s_Partition.Instances.OfType<fb.SpawnDirectionData>().Single());
        Assert.Equal((1f, 0f, 0f, 0f), (s_Point.Radius, s_Point.Scale.x, s_Point.Scale.y, s_Point.Scale.z));
        Assert.Equal((0f, -1f, 0.5f), (s_Point.Pivot.x, s_Point.Pivot.y, s_Point.Pivot.z));
    }

    [Theory]
    [InlineData(true, true, true, true)]
    [InlineData(true, false, true, true)]
    [InlineData(true, false, false, false)]
    [InlineData(false, true, true, false)]
    public void ShowsALightThatBouncesOrShines(bool p_Visible, bool p_Direct, bool p_Bounces, bool p_Shown)
    {
        var s_Light = new fb.WorldRender.PointLightEntityData { InstanceId = new DataContainerId.Guid(s_Primary), Visible = p_Visible, DirectLightEnable = p_Direct, EnlightenEnable = p_Bounces };

        Assert.Equal(p_Shown, Assert.IsType<fb.PointLightEntityData>(Conversion().Convert(Partition(s_Light)).PrimaryInstance).Visible);
    }

    [Fact]
    public void AllowsTenTimesTheExposure()
    {
        var s_Tonemap = new fb.Render.TonemapComponentData { InstanceId = new DataContainerId.Guid(s_Primary), MaxExposure = 3, MinExposure = 1 };

        var s_Converted = Assert.IsType<fb.TonemapComponentData>(Conversion().Convert(Partition(s_Tonemap)).PrimaryInstance);

        Assert.Equal((30f, 1f), (s_Converted.MaxExposure, s_Converted.MinExposure));
    }

    [Fact]
    public void GivesALightThatOnlyBouncesItsBounceAndAlmostNoDirectLight()
    {
        var s_Light = new fb.WorldRender.PointLightEntityData
        {
            InstanceId = new DataContainerId.Guid(s_Primary), DirectLightEnable = false, EnlightenEnable = true, Intensity = 10, Radius = 5,
            Color = new fb.Core.Vec3 { x = 0.36f, y = 0.24f, z = 0.07f }, EnlightenColorScale = new fb.Core.Vec3 { x = 1, y = 1, z = 1 },
        };

        var s_Converted = Assert.IsType<fb.PointLightEntityData>(Conversion().Convert(Partition(s_Light)).PrimaryInstance);

        Assert.Equal(fb.EnlightenColorMode.EnlightenColorMode_Override, s_Converted.EnlightenColorMode);
        Assert.Equal((3.6f, 2.4f, 0.7f), (MathF.Round(s_Converted.EnlightenColorScale.x, 3), MathF.Round(s_Converted.EnlightenColorScale.y, 3), MathF.Round(s_Converted.EnlightenColorScale.z, 3)));
        var s_Direct = s_Converted.Intensity * s_Converted.Radius * MathF.Sqrt(0.36f * 0.36f + 0.24f * 0.24f + 0.07f * 0.07f);
        Assert.Equal(0.01f, s_Direct, 4);
    }

    [Fact]
    public void DropsTheTemplatesNothingReferencesAnyMore()
    {
        var s_Conversion = Conversion();
        var s_Partition = s_Conversion.Convert(Emitter());

        Assert.Equal(3, s_Partition.Instances.Count());
        Assert.Equal(1, s_Conversion.Report.Unreferenced["EmitterTemplateData"]);
        Assert.Equal(1, s_Conversion.Report.Unreferenced["SpawnSizeData"]);
        Assert.Equal(1, s_Conversion.Report.DroppedFields["ScalableEmitterDocument.TemplateDataLow"]);
        Assert.DoesNotContain("ScalableEmitterDocument.TemplateDataHigh", s_Conversion.Report.DroppedFields.Keys);
    }

    [Fact]
    public void AlignsQuadsByTheirType()
    {
        var s_Conversion = Conversion();
        var s_Partition = s_Conversion.Convert(Emitter());

        Assert.Equal(fb.EmittableType.DirectionAlignedQuad, ((fb.EmitterTemplateData)s_Partition.PrimaryInstance).EmittableType);
        Assert.DoesNotContain("EmitterTemplateData.EmittableAlignment", s_Conversion.Report.DroppedFields.Keys);
        Assert.True(s_Partition.Instances.OfType<fb.SpawnSizeData>().Single().Enable);
    }

    [Fact]
    public void EnablesEffectsByQualityAndKeepsTheConnectionRealms()
    {
        var s_Effect = new fb.Entity.EffectEntityData
        {
            InstanceId = new DataContainerId.Guid(s_Primary),
            // Event connections from the server, property connections from both realms.
            Flags = (2u << 25) | (3u << 27),
        };
        s_Effect.Enable.Low = false;
        s_Effect.Enable.Medium = true;
        s_Effect.Enable.High = true;
        s_Effect.MaxActiveInstanceCount.High = 8;

        var s_Conversion = Conversion();
        var s_Converted = (fb.EffectEntityData)s_Conversion.Convert(Partition(s_Effect)).PrimaryInstance;

        Assert.False(s_Converted.LowEndPc);
        Assert.True(s_Converted.MediumPc);
        Assert.True(s_Converted.HighEndPc);
        Assert.Equal(8u, s_Converted.MaxInstanceCount);
        Assert.Equal(1, s_Converted.IsEventConnectionTarget);
        Assert.Equal(2, s_Converted.IsPropertyConnectionTarget);
        Assert.DoesNotContain("GameObjectData.IsEventConnectionTarget", s_Conversion.Report.MissingFields.Keys);
    }

    [Fact]
    public void MarksAnObjectNoConnectionTargets()
    {
        var s_Effect = new fb.Entity.EffectEntityData { InstanceId = new DataContainerId.Guid(s_Primary) };

        var s_Converted = (fb.EffectEntityData)Conversion().Convert(Partition(s_Effect)).PrimaryInstance;

        Assert.Equal(3, s_Converted.IsEventConnectionTarget);
        Assert.Equal(3, s_Converted.IsPropertyConnectionTarget);
    }

    /// <summary>BF4's level places the environments logic fades in by a type of their own, which BF3 has not.</summary>
    [Fact]
    public void PlacesAnEnvironmentLogicShowsAboveTheOthers()
    {
        var s_Other = new GUID(Guid.Parse("99999999-2222-3333-4444-555555555555"));
        var s_Entity = new fb.GameShared.VisualEnvironmentEntityData { InstanceId = new DataContainerId.Index(5), Priority = 2 };
        var s_Blueprint = new fb.GameShared.VisualEnvironmentBlueprint { InstanceId = new DataContainerId.Guid(s_Primary) };
        s_Blueprint.Object.SetValue(new CtrRefBase(s_Other, s_Entity.InstanceId));
        var s_Environment = new Bf4 { Name = "ve", PartitionGuid = s_Other, PrimaryInstanceGuid = s_Primary };
        s_Environment.InstanceMap.Add(s_Entity.InstanceId, s_Entity);
        s_Environment.InstanceMap.Add(s_Blueprint.InstanceId, s_Blueprint);
        var s_Placed = new fb.GameShared.LogicVisualEnvironmentReferenceObjectData { InstanceId = new DataContainerId.Guid(s_Primary) };
        s_Placed.Blueprint.SetValue(new CtrRefBase(s_Other, s_Blueprint.InstanceId));
        var s_Conversion = Conversion();
        s_Conversion.SourcePartitions = p_Guid => p_Guid == s_Other ? s_Environment : null;

        var s_Converted = (fb.VisualEnvironmentReferenceObjectData)s_Conversion.Convert(Partition(s_Placed)).PrimaryInstance;

        Assert.Equal(10000002, s_Converted.Priority);
        Assert.Equal(s_Other, s_Converted.Blueprint.PartitionGuid);
    }

    /// <summary>An evaluator using a parameter of a global list in another partition, as BF4's do.</summary>
    private static (Bf4 Evaluator, Bf4 List) EvaluatorWithParameter(string p_Name)
    {
        var s_ListGuid = new GUID(Guid.Parse("99999999-2222-3333-4444-555555555555"));
        var s_Parameter = new fb.Entity.EffectParameter { InstanceId = new DataContainerId.Guid(new GUID(Guid.NewGuid())), Name = p_Name };
        var s_List = new Bf4 { Name = "fx/globaleffectparameterlist", PartitionGuid = s_ListGuid, PrimaryInstanceGuid = ((DataContainerId.Guid)s_Parameter.InstanceId).Id };
        s_List.InstanceMap.Add(s_Parameter.InstanceId, s_Parameter);

        var s_Evaluator = new fb.Emitter.PolynomialData { InstanceId = new DataContainerId.Guid(s_Primary) };
        s_Evaluator.Parameter.SetValue(new CtrRefBase(s_ListGuid, s_Parameter.InstanceId));
        return (Partition(s_Evaluator), s_List);
    }

    [Fact]
    public void NamesTheEvaluatorsParameterThroughThePartitionItIsIn()
    {
        var (s_Evaluator, s_List) = EvaluatorWithParameter("EmitterParameterDistance");
        var s_Conversion = Conversion();
        s_Conversion.SourcePartitions = p_Guid => p_Guid == s_List.PartitionGuid ? s_List : null;

        var s_Converted = (fb.PolynomialData)s_Conversion.Convert(s_Evaluator).PrimaryInstance;

        Assert.Equal(fb.EmitterParameter.EmitterParameterDistance, s_Converted.EmitterParameter);
    }

    [Fact]
    public void CountsParametersTheTargetHasNoValueForAndOnesNotFound()
    {
        var (s_Evaluator, s_List) = EvaluatorWithParameter("Speed");
        var s_Named = Conversion();
        s_Named.SourcePartitions = _ => s_List;
        var s_Unfound = Conversion();

        s_Named.Convert(s_Evaluator);
        s_Unfound.Convert(s_Evaluator);

        Assert.Equal(1, s_Named.Report.UnconvertedValues["PolynomialData.Parameter.Name: no EmitterParameter Speed"]);
        Assert.Equal(1, s_Unfound.Report.UnconvertedValues["PolynomialData.Parameter.Name: a reference on the way to a partition not found"]);
    }

    [Fact]
    public void GivesParametersTheTargetHasNoNameForAnEmitterParameterOfTheirOwn()
    {
        var (s_Evaluator, s_List) = EvaluatorWithParameter("SequenceDriven");
        var s_Conversion = Conversion();
        s_Conversion.SourcePartitions = _ => s_List;

        var s_Converted = (fb.PolynomialData)s_Conversion.Convert(s_Evaluator).PrimaryInstance;

        Assert.Equal(fb.EmitterParameter.EmitterParameter1, s_Converted.EmitterParameter);
    }

    [Fact]
    public void ConnectsAParameterTheTargetHasNoNameForToTheEmitterParameterItBecomes()
    {
        var s_SequenceDriven = (int)RimeLib.Frostbite.Utils.HashQuick("SequenceDriven");
        var s_Blueprint = new fb.Entity.ObjectBlueprint { InstanceId = new DataContainerId.Guid(s_Primary) };
        var s_Interface = new fb.Entity.InterfaceDescriptorData { InstanceId = new DataContainerId.Guid(new GUID(Guid.NewGuid())) };
        var s_Effect = new fb.GameShared.EffectComponentData { InstanceId = new DataContainerId.Guid(new GUID(Guid.NewGuid())) };
        s_Interface.Fields.Add(new fb.Core.DataField { Id = s_SequenceDriven });
        s_Interface.Fields.Add(new fb.Core.DataField { Id = 7 });
        s_Blueprint.PropertyConnections.Add(new fb.Core.PropertyConnection { SourceFieldId = s_SequenceDriven, TargetFieldId = s_SequenceDriven });
        s_Blueprint.PropertyConnections[0].Source.SetValue(Ref(s_Interface));
        s_Blueprint.PropertyConnections[0].Target.SetValue(Ref(s_Effect));

        var s_Partition = Conversion().Convert(Partition(s_Blueprint, s_Interface, s_Effect));

        var s_EmitterParameter1 = (int)RimeLib.Frostbite.Utils.HashQuick("EmitterParameter1");
        var s_Connection = ((fb.ObjectBlueprint)s_Partition.PrimaryInstance).PropertyConnections.Single();
        Assert.Equal((s_EmitterParameter1, s_EmitterParameter1), (s_Connection.SourceFieldId, s_Connection.TargetFieldId));
        Assert.Equal([s_EmitterParameter1, 7], s_Partition.Instances.OfType<fb.InterfaceDescriptorData>().Single().Fields.Select(p_F => p_F.Id));
    }

    [Fact]
    public void GivesEachSoundVariationItsRangeOfTheWavesSegments()
    {
        var s_Wave = new fb.Audio.SoundWaveAsset { InstanceId = new DataContainerId.Guid(s_Primary), Name = "Sound/Test_Wave" };
        for (var i = 0; i < 3; i++)
            s_Wave.Segments.Add(new fb.Audio.SoundWaveVariationSegment { SamplesOffset = (uint)i * 100 });
        s_Wave.RuntimeVariations.Add(new fb.Audio.SoundWaveRuntimeVariation { FirstSegmentIndex = 0, SegmentCount = 1, ChunkIndex = 0 });
        s_Wave.RuntimeVariations.Add(new fb.Audio.SoundWaveRuntimeVariation { FirstSegmentIndex = 1, SegmentCount = 2, ChunkIndex = 1, LastLoopSegmentIndex = 1, PersistentDataSize = 44 });
        var s_Conversion = Conversion();

        var s_Partition = s_Conversion.Convert(Partition(s_Wave));

        var s_Converted = (fb.SoundWaveAsset)s_Partition.PrimaryInstance;
        var s_Variations = s_Converted.Variations
            .Select(p_Ref => (fb.SoundWaveVariation)s_Partition.Instances.Single(p_I => p_I.InstanceId == p_Ref.InstanceId))
            .ToList();
        Assert.Equal(new uint[] { 0 }, s_Variations[0].Segments.Select(p_S => p_S.SamplesOffset));
        Assert.Equal(new uint[] { 100, 200 }, s_Variations[1].Segments.Select(p_S => p_S.SamplesOffset));
        Assert.Equal(1, s_Variations[1].ChunkIndex);
        Assert.Equal(1, s_Variations[1].LastLoopSegmentIndex);
        Assert.Equal(44u, s_Variations[1].SeekTablesSize);
        Assert.Equal(RimeLib.Frostbite.Utils.HashQuick("Sound/Test_Wave"), s_Converted.NameHash);
        Assert.DoesNotContain("SoundWaveAsset.Segments", s_Conversion.Report.DroppedFields.Keys);
    }

    [Fact]
    public void SplitsTheBusFlagsAndKeepsTheInterface()
    {
        var s_Blueprint = new fb.Entity.LogicPrefabBlueprint { InstanceId = new DataContainerId.Guid(s_Primary), Flags = 0b1010 };
        var s_Interface = new fb.Entity.InterfaceDescriptorData { InstanceId = new DataContainerId.Index(1) };
        s_Blueprint.Interface.SetValue(Ref(s_Interface));

        var s_Partition = Conversion().Convert(Partition(s_Blueprint, s_Interface));
        var s_Converted = (fb.LogicPrefabBlueprint)s_Partition.PrimaryInstance;

        Assert.False(s_Converted.NeedNetworkId);
        Assert.True(s_Converted.InterfaceHasConnections);
        Assert.False(s_Converted.AlwaysCreateEntityBusClient);
        Assert.True(s_Converted.AlwaysCreateEntityBusServer);
        Assert.Equal(s_Partition.Instances.OfType<fb.InterfaceDescriptorData>().Single().InstanceId, s_Converted.Descriptor.InstanceId);
    }

    [Fact]
    public void NamesTheTargetsGameConfiguration()
    {
        var s_Level = new fb.GameShared.LevelData { InstanceId = new DataContainerId.Guid(s_Primary), GameConfigurationName = "gameconfigurations/warsaw" };

        var s_Converted = (fb.LevelData)Conversion().Convert(Partition(s_Level)).PrimaryInstance;

        Assert.Equal("gameconfigurations/game", s_Converted.GameConfigurationName);
    }
}
