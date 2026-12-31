using System.Collections.Generic;
﻿using System;
using System.Linq;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;
using RimeLib.Serialization.Conversion;
using RimeLib.Serialization.Frostbite2_0;
using Xunit;
using Venice = Rime.Serialization.Venice;
using Bf4 = RimeLib.Serialization.Frostbite2_0.Ebx.DatabasePartition;
using Warsaw = Rime.Serialization.Warsaw;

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
        var s_Document = new Warsaw.ScalableEmitterDocument { InstanceId = new DataContainerId.Guid(s_Primary) };
        var s_Low = new Warsaw.EmitterTemplateData { InstanceId = new DataContainerId.Index(1), MaxCount = 10 };
        var s_High = new Warsaw.EmitterTemplateData
        {
            InstanceId = new DataContainerId.Index(2),
            MaxCount = 40,
            EmittableType = Warsaw.EmittableType.EmittableType_Quad,
            EmittableAlignment = Warsaw.EmittableAlignment.EmittableAlignment_Direction,
        };
        var s_LowSize = new Warsaw.SpawnSizeData { InstanceId = new DataContainerId.Index(3), Size = 1 };
        var s_HighSize = new Warsaw.SpawnSizeData { InstanceId = new DataContainerId.Index(4), Size = 2 };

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

        var s_Template = Assert.IsType<Venice.EmitterTemplateData>(s_Partition.PrimaryInstance);
        var s_Document = s_Partition.Instances.OfType<Venice.EmitterDocument>().Single();
        Assert.Equal(40u, s_Template.MaxCount);
        Assert.Equal(s_Template.InstanceId, s_Document.TemplateData.InstanceId);
        Assert.Equal(s_Template.RootProcessor.InstanceId, s_Document.RootProcessor.InstanceId);
        Assert.Equal(2, Assert.IsType<Venice.SpawnSizeData>(s_Partition.Instances.Single(p_I => p_I.InstanceId == s_Template.RootProcessor.InstanceId)).Size);
        Assert.Equal("fx/test", s_Template.Name);
        Assert.Equal("fx/test", s_Document.Name);
    }

    [Fact]
    public void GivesAProcessorWithoutAnEvaluatorTheValueFrostbite2DoesItWith()
    {
        var s_Source = Emitter();
        var s_Color = new Warsaw.UpdateColorData { InstanceId = new DataContainerId.Index(5), Color = new Warsaw.Vec3 { x = 0.5f, y = 0.25f, z = 2 } };
        var s_Direction = new Warsaw.SpawnDirectionData { InstanceId = new DataContainerId.Index(6) };
        s_Source.InstanceMap.Add(s_Color.InstanceId, s_Color);
        s_Source.InstanceMap.Add(s_Direction.InstanceId, s_Direction);
        s_Source.InstanceMap.Values.OfType<Warsaw.SpawnSizeData>().Single(p_S => p_S.Size == 2).NextProcessor.SetValue(Ref(s_Color));
        s_Color.NextProcessor.SetValue(Ref(s_Direction));
        s_Color.EvaluatorInput = Warsaw.EmittableField.EfNormSpeed;

        var s_Processors = Conversion().Convert(s_Source).Instances.OfType<Venice.ProcessorData>().ToList();
        Assert.Equal(Venice.EmittableField.EfOne, s_Processors.OfType<Venice.UpdateColorData>().Single().EvaluatorInput);

        (float, float, float, float) Values<T>() where T : Venice.ProcessorData =>
            s_Processors.OfType<T>().Single().DefaultValues is var s_V ? (s_V.x, s_V.y, s_V.z, s_V.w) : default;
        Assert.Equal((1, 1, 1, 1), Values<Venice.SpawnSizeData>());
        Assert.Equal((0.5f, 0.25f, 2, 1), Values<Venice.UpdateColorData>());
        Assert.Equal((0, 1, 0, 0), Values<Venice.SpawnDirectionData>());
    }

    [Fact]
    public void MakesOfEvaluatorsFrostbite2LacksItsNearestOnes()
    {
        var s_Source = Emitter();
        var s_Size = s_Source.InstanceMap.Values.OfType<Warsaw.SpawnSizeData>().Single(p_S => p_S.Size == 2);
        var s_Position = new Warsaw.SpawnPositionData { InstanceId = new DataContainerId.Index(5) };
        var s_Direction = new Warsaw.SpawnDirectionData { InstanceId = new DataContainerId.Index(6) };
        // Falls from 1 to 0.25 by 0.2, stays there and rises to 0.75 from 0.8 on.
        var s_Curve = new Warsaw.SplineCurve
        {
            SplineType = Warsaw.SplineType.SplineType_5ControlPoints,
            XValues0 = new Warsaw.Vec4 { x = 0, y = 0.2f, z = 0.5f, w = 0.8f },
            YValues0 = new Warsaw.Vec4 { x = 1, y = 0.25f, z = 0.25f, w = 0.25f },
            YValues3 = new Warsaw.Vec4 { x = 0.25f, y = 1, w = 0.75f },
        };
        var s_Spline = new Warsaw.SplineData { InstanceId = new DataContainerId.Index(7), SplineCurve = s_Curve };
        var s_Dome = new Warsaw.SuperSphereEvaluatorData
        {
            InstanceId = new DataContainerId.Index(8), OuterRadius = 3, StartZenithAngle = 0, EndZenithAngle = 90, Scale = new Warsaw.Vec3 { x = 1, y = 2, z = 1 },
        };
        var s_Constant = new Warsaw.DefaultEvaluatorData { InstanceId = new DataContainerId.Index(9), Values = new Warsaw.Vec4 { y = -1, z = 0.5f } };
        foreach (var s_Instance in new DataContainerBase[] { s_Position, s_Direction, s_Spline, s_Dome, s_Constant })
            s_Source.InstanceMap.Add(s_Instance.InstanceId, s_Instance);
        s_Size.NextProcessor.SetValue(Ref(s_Position));
        s_Position.NextProcessor.SetValue(Ref(s_Direction));
        s_Size.Pre.SetValue(Ref(s_Spline));
        s_Position.Pre.SetValue(Ref(s_Dome));
        s_Direction.Pre.SetValue(Ref(s_Constant));

        var s_Partition = Conversion().Convert(s_Source);

        T Evaluator<T>(Venice.ProcessorData p_Of) => Assert.IsType<T>(s_Partition.Instances.Single(p_I => p_I.InstanceId == p_Of.Pre.InstanceId));
        var s_Sum = Evaluator<Venice.PolynomialOperatorData>(s_Partition.Instances.OfType<Venice.SpawnSizeData>().Single());
        static double Part(Venice.PolynomialTempData p_P, double x) =>
            p_P.ScaleValue * System.Math.Clamp(((p_P.Coefficients.x * x + p_P.Coefficients.y) * x + p_P.Coefficients.z) * x + p_P.Coefficients.w, p_P.MinClamp, p_P.MaxClamp);
        Assert.Equal(Venice.PolynomialOperation.Addition, s_Sum.Operation);
        foreach (var x in new[] { 0, 0.1, 0.2, 0.5, 0.8, 0.9, 1 })
            Assert.InRange(Part(s_Sum.FirstOperand, x) + Part(s_Sum.SecondOperand, x) - RimeLib.Serialization.Frostbite2013_2.EmitterCurves.Evaluate(s_Curve, (float)x), -0.05, 0.05);

        // The upper half of a sphere of radius 3, twice as high: a ball between the ground and 6.
        var s_Ball = Evaluator<Venice.SphereEvaluatorData>(s_Partition.Instances.OfType<Venice.SpawnPositionData>().Single());
        Assert.Equal((3f, 1f, 1f, 1f, 1f), (s_Ball.Radius, s_Ball.Scale.x, MathF.Round(s_Ball.Scale.y, 4), s_Ball.Scale.z, MathF.Round(s_Ball.Pivot.y, 4)));

        var s_Point = Evaluator<Venice.SphereEvaluatorData>(s_Partition.Instances.OfType<Venice.SpawnDirectionData>().Single());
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
        var s_Light = new Warsaw.PointLightEntityData { InstanceId = new DataContainerId.Guid(s_Primary), Visible = p_Visible, DirectLightEnable = p_Direct, EnlightenEnable = p_Bounces };

        Assert.Equal(p_Shown, Assert.IsType<Venice.PointLightEntityData>(Conversion().Convert(Partition(s_Light)).PrimaryInstance).Visible);
    }

    [Fact]
    public void KeepsTheExposureLimits()
    {
        var s_Tonemap = new Warsaw.TonemapComponentData { InstanceId = new DataContainerId.Guid(s_Primary), MaxExposure = 3, MinExposure = 1 };

        var s_Converted = Assert.IsType<Venice.TonemapComponentData>(Conversion().Convert(Partition(s_Tonemap)).PrimaryInstance);

        Assert.Equal((3f, 1f), (s_Converted.MaxExposure, s_Converted.MinExposure));
    }

    [Fact]
    public void FadesTransparentSurfacesAlongTheCurve()
    {
        var s_Fog = new Warsaw.FogComponentData
        {
            InstanceId = new DataContainerId.Guid(s_Primary), TransparencyFadeStart = 100, TransparencyFadeEnd = 300, TransparencyFadeClamp = 0.85f,
            TransparencyFadeCurve = new Warsaw.Vec4 { x = -2, y = 3 },
        };

        var s_Converted = Assert.IsType<Venice.FogComponentData>(Conversion().Convert(Partition(s_Fog)).PrimaryInstance);

        for (var x = 0f; x <= 1; x += 0.05f)
        {
            var s_Last = MathF.Min(x, 0.85f);
            var s_Line = (100 + 200 * x - s_Converted.TransparencyFadeStart) / (s_Converted.TransparencyFadeEnd - s_Converted.TransparencyFadeStart);
            Assert.Equal((3 - 2 * s_Last) * s_Last * s_Last, MathF.Min(MathF.Max(s_Line, 0), s_Converted.TransparencyFadeClamp), 0.05f);
        }
    }

    [Fact]
    public void GivesALightThatOnlyBouncesItsBounceAndAlmostNoDirectLight()
    {
        var s_Light = new Warsaw.PointLightEntityData
        {
            InstanceId = new DataContainerId.Guid(s_Primary), DirectLightEnable = false, EnlightenEnable = true, Intensity = 10, Radius = 5,
            Color = new Warsaw.Vec3 { x = 0.36f, y = 0.24f, z = 0.07f }, EnlightenColorScale = new Warsaw.Vec3 { x = 1, y = 1, z = 1 },
        };

        var s_Converted = Assert.IsType<Venice.PointLightEntityData>(Conversion().Convert(Partition(s_Light)).PrimaryInstance);

        Assert.Equal(Venice.EnlightenColorMode.EnlightenColorMode_Override, s_Converted.EnlightenColorMode);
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

        Assert.Equal(Venice.EmittableType.DirectionAlignedQuad, ((Venice.EmitterTemplateData)s_Partition.PrimaryInstance).EmittableType);
        Assert.DoesNotContain("EmitterTemplateData.EmittableAlignment", s_Conversion.Report.DroppedFields.Keys);
        Assert.True(s_Partition.Instances.OfType<Venice.SpawnSizeData>().Single().Enable);
    }

    [Fact]
    public void EnablesEffectsByQualityAndKeepsTheConnectionRealms()
    {
        var s_Effect = new Warsaw.EffectEntityData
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
        var s_Converted = (Venice.EffectEntityData)s_Conversion.Convert(Partition(s_Effect)).PrimaryInstance;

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
        var s_Effect = new Warsaw.EffectEntityData { InstanceId = new DataContainerId.Guid(s_Primary) };

        var s_Converted = (Venice.EffectEntityData)Conversion().Convert(Partition(s_Effect)).PrimaryInstance;

        Assert.Equal(3, s_Converted.IsEventConnectionTarget);
        Assert.Equal(3, s_Converted.IsPropertyConnectionTarget);
    }

    /// <summary>BF4's level places the environments logic fades in by a type of their own, which BF3 has not.</summary>
    [Fact]
    public void PlacesAnEnvironmentLogicShowsAboveTheOthers()
    {
        var s_Other = new GUID(Guid.Parse("99999999-2222-3333-4444-555555555555"));
        var s_Entity = new Warsaw.VisualEnvironmentEntityData { InstanceId = new DataContainerId.Index(5), Priority = 2 };
        var s_Blueprint = new Warsaw.VisualEnvironmentBlueprint { InstanceId = new DataContainerId.Guid(s_Primary) };
        s_Blueprint.Object.SetValue(new CtrRefBase(s_Other, s_Entity.InstanceId));
        var s_Environment = new Bf4 { Name = "ve", PartitionGuid = s_Other, PrimaryInstanceGuid = s_Primary };
        s_Environment.InstanceMap.Add(s_Entity.InstanceId, s_Entity);
        s_Environment.InstanceMap.Add(s_Blueprint.InstanceId, s_Blueprint);
        var s_Placed = new Warsaw.LogicVisualEnvironmentReferenceObjectData { InstanceId = new DataContainerId.Guid(s_Primary) };
        s_Placed.Blueprint.SetValue(new CtrRefBase(s_Other, s_Blueprint.InstanceId));
        var s_Conversion = Conversion();
        s_Conversion.SourcePartitions = p_Guid => p_Guid == s_Other ? s_Environment : null;

        var s_Converted = (Venice.VisualEnvironmentReferenceObjectData)s_Conversion.Convert(Partition(s_Placed)).PrimaryInstance;

        Assert.Equal(10000002, s_Converted.Priority);
        Assert.Equal(s_Other, s_Converted.Blueprint.PartitionGuid);
    }

    /// <summary>BF4's environments let the ones below show through what they do not set, BF3's do not.</summary>
    [Fact]
    public void TakesWhatAnEnvironmentDoesNotSetFromTheOneBelow()
    {
        static Bf4 Environment(string p_Guid, params Warsaw.VisualEnvironmentComponentData[] p_Components)
        {
            var s_Guid = new GUID(Guid.Parse(p_Guid));
            var s_Entity = new Warsaw.VisualEnvironmentEntityData { InstanceId = new DataContainerId.Guid(s_Primary) };
            var s_Environment = new Bf4 { Name = "ve", PartitionGuid = s_Guid, PrimaryInstanceGuid = s_Primary };
            s_Environment.InstanceMap.Add(s_Entity.InstanceId, s_Entity);
            foreach (var s_Component in p_Components)
            {
                s_Component.InstanceId = new DataContainerId.Index(s_Environment.InstanceMap.Count);
                s_Environment.InstanceMap.Add(s_Component.InstanceId, s_Component);
                s_Entity.Components.Add(new(s_Guid, s_Component.InstanceId));
            }

            return s_Environment;
        }

        static Warsaw.VisualEnvironmentReferenceObjectData Placed(int p_Index, int p_Priority, Bf4 p_Environment)
        {
            var s_Reference = new Warsaw.VisualEnvironmentReferenceObjectData { InstanceId = new DataContainerId.Index(p_Index), Priority = p_Priority };
            s_Reference.Blueprint.SetValue(new CtrRefBase(p_Environment.PartitionGuid, new DataContainerId.Guid(s_Primary)));
            return s_Reference;
        }

        var s_Base = Environment("11111111-0000-0000-0000-000000000000",
            new Warsaw.FogComponentData { Start = 25, End = 500, PropertyOverrides = ["Start", "End"] },
            new Warsaw.TonemapComponentData { MaxExposure = 3, PropertyOverrides = ["MaxExposure"] });
        var s_Dust = Environment("22222222-0000-0000-0000-000000000000",
            new Warsaw.FogComponentData { Start = 1, End = 100, PropertyOverrides = ["End"] },
            new Warsaw.TonemapComponentData { MaxExposure = 9 });
        var s_World = Partition(Placed(1, 7000, s_Dust), Placed(2, 3000, s_Base));

        var s_Replaced = Assert.Single(Conversion().Rules.ReplacedAcross!([s_World, s_Dust], [s_Base]));

        Assert.Equal(s_Dust.PartitionGuid, s_Replaced.PartitionGuid);
        var s_Fog = Assert.Single(s_Replaced.Instances.OfType<Warsaw.VisualEnvironmentComponentData>());
        Assert.Equal((25f, 100f), (((Warsaw.FogComponentData)s_Fog).Start, ((Warsaw.FogComponentData)s_Fog).End));
        Assert.Equal(s_Fog.InstanceId, Assert.Single(((Warsaw.VisualEnvironmentEntityData)s_Replaced.PrimaryInstance).Components).InstanceId);
    }

    /// <summary>An evaluator using a parameter of a global list in another partition, as BF4's do.</summary>
    private static (Bf4 Evaluator, Bf4 List) EvaluatorWithParameter(string p_Name)
    {
        var s_ListGuid = new GUID(Guid.Parse("99999999-2222-3333-4444-555555555555"));
        var s_Parameter = new Warsaw.EffectParameter { InstanceId = new DataContainerId.Guid(new GUID(Guid.NewGuid())), Name = p_Name };
        var s_List = new Bf4 { Name = "fx/globaleffectparameterlist", PartitionGuid = s_ListGuid, PrimaryInstanceGuid = ((DataContainerId.Guid)s_Parameter.InstanceId).Id };
        s_List.InstanceMap.Add(s_Parameter.InstanceId, s_Parameter);

        var s_Evaluator = new Warsaw.PolynomialData { InstanceId = new DataContainerId.Guid(s_Primary) };
        s_Evaluator.Parameter.SetValue(new CtrRefBase(s_ListGuid, s_Parameter.InstanceId));
        return (Partition(s_Evaluator), s_List);
    }

    [Fact]
    public void NamesTheEvaluatorsParameterThroughThePartitionItIsIn()
    {
        var (s_Evaluator, s_List) = EvaluatorWithParameter("EmitterParameterDistance");
        var s_Conversion = Conversion();
        s_Conversion.SourcePartitions = p_Guid => p_Guid == s_List.PartitionGuid ? s_List : null;

        var s_Converted = (Venice.PolynomialData)s_Conversion.Convert(s_Evaluator).PrimaryInstance;

        Assert.Equal(Venice.EmitterParameter.EmitterParameterDistance, s_Converted.EmitterParameter);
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

        var s_Converted = (Venice.PolynomialData)s_Conversion.Convert(s_Evaluator).PrimaryInstance;

        Assert.Equal(Venice.EmitterParameter.EmitterParameter1, s_Converted.EmitterParameter);
    }

    [Fact]
    public void ConnectsAParameterTheTargetHasNoNameForToTheEmitterParameterItBecomes()
    {
        var s_SequenceDriven = (int)RimeLib.Frostbite.Utils.HashQuick("SequenceDriven");
        var s_Blueprint = new Warsaw.ObjectBlueprint { InstanceId = new DataContainerId.Guid(s_Primary) };
        var s_Interface = new Warsaw.InterfaceDescriptorData { InstanceId = new DataContainerId.Guid(new GUID(Guid.NewGuid())) };
        var s_Effect = new Warsaw.EffectComponentData { InstanceId = new DataContainerId.Guid(new GUID(Guid.NewGuid())) };
        s_Interface.Fields.Add(new Warsaw.DataField { Id = s_SequenceDriven });
        s_Interface.Fields.Add(new Warsaw.DataField { Id = 7 });
        s_Blueprint.PropertyConnections.Add(new Warsaw.PropertyConnection { SourceFieldId = s_SequenceDriven, TargetFieldId = s_SequenceDriven });
        s_Blueprint.PropertyConnections[0].Source.SetValue(Ref(s_Interface));
        s_Blueprint.PropertyConnections[0].Target.SetValue(Ref(s_Effect));

        var s_Partition = Conversion().Convert(Partition(s_Blueprint, s_Interface, s_Effect));

        var s_EmitterParameter1 = (int)RimeLib.Frostbite.Utils.HashQuick("EmitterParameter1");
        var s_Connection = ((Venice.ObjectBlueprint)s_Partition.PrimaryInstance).PropertyConnections.Single();
        Assert.Equal((s_EmitterParameter1, s_EmitterParameter1), (s_Connection.SourceFieldId, s_Connection.TargetFieldId));
        Assert.Equal([s_EmitterParameter1, 7], s_Partition.Instances.OfType<Venice.InterfaceDescriptorData>().Single().Fields.Select(p_F => p_F.Id));
    }

    [Fact]
    public void GivesEachSoundVariationItsRangeOfTheWavesSegments()
    {
        var s_Wave = new Warsaw.SoundWaveAsset { InstanceId = new DataContainerId.Guid(s_Primary), Name = "Sound/Test_Wave" };
        for (var i = 0; i < 3; i++)
            s_Wave.Segments.Add(new Warsaw.SoundWaveVariationSegment { SamplesOffset = (uint)i * 100 });
        s_Wave.RuntimeVariations.Add(new Warsaw.SoundWaveRuntimeVariation { FirstSegmentIndex = 0, SegmentCount = 1, ChunkIndex = 0 });
        s_Wave.RuntimeVariations.Add(new Warsaw.SoundWaveRuntimeVariation { FirstSegmentIndex = 1, SegmentCount = 2, ChunkIndex = 1, LastLoopSegmentIndex = 1, PersistentDataSize = 44 });
        var s_Conversion = Conversion();

        var s_Partition = s_Conversion.Convert(Partition(s_Wave));

        var s_Converted = (Venice.SoundWaveAsset)s_Partition.PrimaryInstance;
        var s_Variations = s_Converted.Variations
            .Select(p_Ref => (Venice.SoundWaveVariation)s_Partition.Instances.Single(p_I => p_I.InstanceId == p_Ref.InstanceId))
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
        var s_Blueprint = new Warsaw.LogicPrefabBlueprint { InstanceId = new DataContainerId.Guid(s_Primary), Flags = 0b1010 };
        var s_Interface = new Warsaw.InterfaceDescriptorData { InstanceId = new DataContainerId.Index(1) };
        s_Blueprint.Interface.SetValue(Ref(s_Interface));

        var s_Partition = Conversion().Convert(Partition(s_Blueprint, s_Interface));
        var s_Converted = (Venice.LogicPrefabBlueprint)s_Partition.PrimaryInstance;

        Assert.False(s_Converted.NeedNetworkId);
        Assert.True(s_Converted.InterfaceHasConnections);
        Assert.False(s_Converted.AlwaysCreateEntityBusClient);
        Assert.True(s_Converted.AlwaysCreateEntityBusServer);
        Assert.Equal(s_Partition.Instances.OfType<Venice.InterfaceDescriptorData>().Single().InstanceId, s_Converted.Descriptor.InstanceId);
    }

    [Fact]
    public void NamesTheTargetsGameConfiguration()
    {
        var s_Level = new Warsaw.LevelData { InstanceId = new DataContainerId.Guid(s_Primary), GameConfigurationName = "gameconfigurations/warsaw" };

        var s_Converted = (Venice.LevelData)Conversion().Convert(Partition(s_Level)).PrimaryInstance;

        Assert.Equal("gameconfigurations/game", s_Converted.GameConfigurationName);
    }

    /// <summary>A switch that speaks as the level starts is asked once by the server, one of the client's or that only speaks when it changes is not.</summary>
    [Fact]
    public void AsksASwitchAtTheStart()
    {
        var s_Id = new GUID(Guid.Parse("22222222-2222-3333-4444-666666666666"));
        var s_Prefab = new Warsaw.SpatialPrefabBlueprint { InstanceId = new DataContainerId.Guid(s_Id), Name = "post" };
        var s_Source = new RimeLib.Serialization.Frostbite2_0.Ebx.DatabasePartition { Name = "post", PartitionGuid = s_Id, PrimaryInstanceGuid = s_Id };
        s_Source.InstanceMap.Add(s_Prefab.InstanceId, s_Prefab);
        var s_Index = 1;
        foreach (var (s_Realm, s_Start) in new[] { (Warsaw.Realm.Realm_ClientAndServer, true), (Warsaw.Realm.Realm_Client, true), (Warsaw.Realm.Realm_Server, false) })
        {
            var s_Switch = new Warsaw.CompareBoolEntityData { InstanceId = new DataContainerId.Index(s_Index++), Realm = s_Realm, TriggerOnStart = s_Start };
            s_Source.InstanceMap.Add(s_Switch.InstanceId, s_Switch);
            s_Prefab.Objects.AddRef(new CtrRefBase(s_Id, s_Switch.InstanceId));
        }

        var s_Converted = (Venice.SpatialPrefabBlueprint)Conversion().Convert(s_Source).PrimaryInstance;

        var s_Delay = Assert.Single(s_Converted.Partition!.Instances.OfType<Venice.DelayEntityData>());
        Assert.True(s_Delay is { AutoStart: true, RunOnce: true, Realm: Venice.Realm.Realm_Server });
        var s_Asked = Assert.Single(s_Converted.EventConnections);
        Assert.Equal(s_Delay.InstanceId, s_Asked.Source.InstanceId);
        var s_Both = s_Converted.Partition.Instances.OfType<Venice.CompareBoolEntityData>().Single(p_S => p_S.Realm == Venice.Realm.Realm_ClientAndServer);
        Assert.Equal(s_Both.InstanceId, s_Asked.Target.InstanceId);
        Assert.Equal(2, (int)s_Both.IsEventConnectionTarget);
        Assert.Contains(s_Converted.Objects, p_O => p_O.InstanceId.Equals(s_Delay.InstanceId));
    }

    /// <summary>A number stepped down and reset, followed by an interpolator that builds the transform of a post.</summary>
    [Fact]
    public void GlidesByASequence()
    {
        static int Hash(string p_Name) => (int)RimeLib.Frostbite.Utils.HashQuick(p_Name);
        var s_Id = new GUID(Guid.Parse("22222222-2222-3333-4444-555555555555"));
        var s_Number = new Warsaw.FloatEntityData { Realm = Warsaw.Realm.Realm_ClientAndServer, IncDecValue = -0.95f };
        var s_Interpolator = new Warsaw.FloatInterpolatorEntityData
        {
            Duration = 2, InterpolationType = Warsaw.PropertyInterpolationType.PropertyInterpolationType_Sine,
        };
        var s_Vector = new Warsaw.VecBuilderEntityData { X = 3 };
        var s_Builder = new Warsaw.TransformBuilderEntityData();
        var s_Switch = new Warsaw.CompareBoolEntityData();
        var s_Post = new Warsaw.ReferenceObjectData();
        var s_Prefab = new Warsaw.SpatialPrefabBlueprint { InstanceId = new DataContainerId.Guid(s_Id), Name = "post" };
        var s_Source = new RimeLib.Serialization.Frostbite2_0.Ebx.DatabasePartition { Name = "post", PartitionGuid = s_Id, PrimaryInstanceGuid = s_Id };
        s_Source.InstanceMap.Add(s_Prefab.InstanceId, s_Prefab);
        var s_Index = 1;
        foreach (var s_Object in new DataContainerBase[] { s_Number, s_Interpolator, s_Vector, s_Builder, s_Switch, s_Post })
        {
            s_Object.InstanceId = new DataContainerId.Index(s_Index++);
            s_Source.InstanceMap.Add(s_Object.InstanceId, s_Object);
            s_Prefab.Objects.AddRef(new CtrRefBase(s_Id, s_Object.InstanceId));
        }

        CtrRef<Warsaw.DataContainer> To(DataContainerBase p_Object)
        {
            var s_Ref = new CtrRef<Warsaw.DataContainer>();
            s_Ref.SetValue(s_Id, p_Object.InstanceId);
            return s_Ref;
        }

        void Sets(DataContainerBase p_From, string p_Out, DataContainerBase p_To, string p_In) => s_Prefab.PropertyConnections.Add(new Warsaw.PropertyConnection
        {
            Source = To(p_From), Target = To(p_To), SourceFieldId = Hash(p_Out), TargetFieldId = Hash(p_In),
        });
        void Fires(string p_Event, string p_Does) => s_Prefab.EventConnections.Add(new Warsaw.EventConnection
        {
            Source = To(s_Switch), Target = To(s_Number), SourceEvent = new() { Id = Hash(p_Event) }, TargetEvent = new() { Id = Hash(p_Does) },
            TargetType = Warsaw.EventConnectionTargetType.EventConnectionTargetType_ClientAndServer,
        });
        Sets(s_Number, "Value", s_Interpolator, "In");
        Sets(s_Interpolator, "Out", s_Vector, "Y");
        Sets(s_Vector, "Vec3", s_Builder, "Trans");
        Sets(s_Builder, "Transform", s_Post, "Transform");
        Fires("OnTrue", "Increment");
        Fires("OnFalse", "Reset");

        var s_Converted = (Venice.SpatialPrefabBlueprint)Conversion().Convert(s_Source).PrimaryInstance;
        var s_Partition = s_Converted.Partition!;
        var s_Sequence = s_Partition.Instances.OfType<Venice.SequenceEntityData>().Single();
        var s_Track = s_Partition.Instances.OfType<Venice.TransformPropertyTrackData>().Single();
        Assert.Equal(s_Track.Times.Count, s_Track.Values.Count);
        Assert.Equal(4500, s_Sequence.SequenceLength);
        Assert.Equal(2000, s_Sequence.Events.Single().Time);
        float Height(int p_Time) => s_Track.Values[s_Track.Times.IndexOf(p_Time)].trans.y;
        Assert.Equal(0f, Height(0), 4);
        Assert.Equal(-0.95f * (1 - MathF.Cos(MathF.PI / 4)), Height(1000), 4);
        Assert.Equal(-0.95f, Height(2000), 4);
        Assert.Equal(-0.95f, Height(2500), 4);
        Assert.Equal(0f, Height(4500), 4);
        Assert.Equal(3f, s_Track.Values[0].trans.x);

        // What the builder placed the sequence places, and each event has a gate that only the other opens.
        var s_Placed = Assert.Single(s_Converted.PropertyConnections);
        Assert.Equal((s_Sequence.InstanceId, Hash("Transform")), (s_Placed.Source.InstanceId, s_Placed.TargetFieldId));
        var s_Gates = s_Partition.Instances.OfType<Venice.EventGateEntityData>().ToDictionary(p_G => p_G.Default);
        Assert.Equal(s_Gates[true].InstanceId, s_Converted.EventConnections.Single(p_C => p_C.SourceEvent.Id == Hash("OnTrue")).Target.InstanceId);
        Assert.Equal(s_Gates[false].InstanceId, s_Converted.EventConnections.Single(p_C => p_C.SourceEvent.Id == Hash("OnFalse")).Target.InstanceId);
        Assert.Equal(2, s_Converted.EventConnections.Count(p_C => p_C.Target.InstanceId.Equals(s_Sequence.InstanceId) && p_C.TargetEvent.Id == Hash("Start")));
        Assert.Contains(s_Converted.Objects, p_O => p_O.InstanceId.Equals(s_Sequence.InstanceId));
        // Both realms' events reach them.
        Assert.All(s_Gates.Values.Cast<Venice.GameObjectData>().Append(s_Sequence), p_O => Assert.Equal(2, (int)p_O.IsEventConnectionTarget));
        Assert.Equal(4, s_Prefab.PropertyConnections.Count);
    }

    [Fact]
    public void TakesTheLaterPartWhereTwoSayTheSame()
    {
        var s_Calls = "";
        var s_Rules = ConversionRules.Combine(
            new ConversionRules
            {
                Types = new Dictionary<string, string> { ["A"] = "First", ["B"] = "Kept" },
                NetworkRegistrySuffix = "_first",
                Replaced = p_P => { s_Calls += "1"; return p_P; },
            },
            new ConversionRules
            {
                Types = new Dictionary<string, string> { ["A"] = "Second" },
                Replaced = p_P => { s_Calls += "2"; return p_P; },
            });
        s_Rules.Replaced!(null!);

        Assert.Equal("Second", s_Rules.Types["A"]);
        Assert.Equal("Kept", s_Rules.Types["B"]);
        Assert.Equal("_first", s_Rules.NetworkRegistrySuffix);
        Assert.Equal("12", s_Calls);
        Assert.Null(s_Rules.Added);
    }
}
