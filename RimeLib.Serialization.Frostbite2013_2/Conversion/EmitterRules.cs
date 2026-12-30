using System;
using System.Collections.Generic;
using System.Linq;
using Rime.Serialization.Types;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization.Conversion;
using FbUtils = RimeLib.Frostbite.Utils;

namespace RimeLib.Serialization.Frostbite2013_2;

/// <summary>What effects become in Frostbite 2, which has one emitter template where this engine has one per quality, and fewer evaluators.</summary>
internal static class EmitterRules
{
    public static Conversion.ConversionRules ToFrostbite2 { get; } = new()
    {
        // Frostbite 2 has one emitter template, which is the partition's primary instance.
        Types = new Dictionary<string, string>
        {
            ["ScalableEmitterDocument"] = "EmitterDocument",
            // Evaluators Frostbite 2 has none of, as its own nearest ones.
            ["SplineData"] = "PolynomialOperatorData",
            ["SuperSphereEvaluatorData"] = "SphereEvaluatorData",
            ["DefaultEvaluatorData"] = "SphereEvaluatorData",
        },
        Primary = new Dictionary<string, string> { ["ScalableEmitterDocument"] = "TemplateDataHigh" },
        Fields = new Dictionary<(string, string), FieldSource>
        {
            [("ScalableEmitterDocument", "TemplateData")] = new("TemplateDataHigh"),
            [("ScalableEmitterDocument", "RootProcessor")] = new("TemplateDataHigh.RootProcessor"),
            // Frostbite 2 names the emitter parameter an evaluator reads.
            [("EvaluatorData", "EmitterParameter")] = new("Parameter.Name", p_Name => EmitterParameter((string)p_Name)),
            // A property that sets an effect parameter Frostbite 2 has no name for sets the one it becomes.
            [("PropertyConnection", "SourceFieldId")] = new("SourceFieldId", ParameterField),
            [("PropertyConnection", "TargetFieldId")] = new("TargetFieldId", ParameterField),
            [("DataField", "Id")] = new("Id", ParameterField),
            [("EmitterTemplateData", "EmittableType")] = new("", p_Template => Emittables((IEmitterTemplateData)p_Template))
            {
                Reads = ["EmittableType", "EmittableAlignment"],
            },
            // Processors here have no switch to turn them off.
            [("ProcessorData", "Enable")] = new("", _ => true),
            [("ProcessorData", "DefaultValues")] = new("", Unevaluated),
            [("SplineData", "FirstOperand")] = new("SplineCurve", p_Curve => EmitterCurves.Fit((ISplineCurve)p_Curve).FirstOperand),
            [("SplineData", "SecondOperand")] = new("SplineCurve", p_Curve => EmitterCurves.Fit((ISplineCurve)p_Curve).SecondOperand),
            [("SplineData", "Operation")] = new("SplineCurve", p_Curve => EmitterCurves.Fit((ISplineCurve)p_Curve).Operation),
            [("SplineData", "MinClampResult")] = new("SplineCurve", p_Curve => EmitterCurves.Fit((ISplineCurve)p_Curve).MinClampResult),
            [("SplineData", "MaxClampResult")] = new("SplineCurve", p_Curve => EmitterCurves.Fit((ISplineCurve)p_Curve).MaxClampResult),
            [("SuperSphereEvaluatorData", "Radius")] = new("OuterRadius"),
            [("SuperSphereEvaluatorData", "Scale")] = new("", p_Part => EmitterCurves.Ball((ISuperSphereEvaluatorData)p_Part).Scale)
            {
                Reads = ["Scale", "StartZenithAngle", "EndZenithAngle"],
            },
            [("SuperSphereEvaluatorData", "Pivot")] = new("", p_Part => EmitterCurves.Ball((ISuperSphereEvaluatorData)p_Part).Pivot) { Reads = ["Pivot"] },
            // A constant is the middle of a sphere of no size.
            [("DefaultEvaluatorData", "Radius")] = new("", _ => 1f),
            [("DefaultEvaluatorData", "Scale")] = new("", _ => new Vec3()),
            [("DefaultEvaluatorData", "Pivot")] = new("Values", p_Values => p_Values is IVec4 s_V ? new Vec3 { x = s_V.x, y = s_V.y, z = s_V.z } : new Vec3()),
            // Frostbite 2 finds a particle's texture by name in the level's emitter system, with the
            // atlas texture's animation layout; normal maps come from the system's default one.
            [("UpdateTextureCoordsData", "TextureInfo1")] = new("BaseTexture", p_Asset => p_Asset) { Reads = ["NormalTexture"] },
            [("UpdateTextureCoordsData", "TextureBlendValue")] = new("", _ => 1f),
            [("AtlasTextureAsset", "TextureName")] = new("Name"),
            [("AtlasTextureAsset", "NormalmapName")] = new("", _ => "Systems/Emitter/DefaultNormalmap"),
            [("AtlasTextureAsset", "AnimationFrameColumnCount")] = new("AnimationColumnCount"),
            [("AtlasTextureAsset", "EnableAnimation")] = new("AnimationFrameCount", p_Count => (int)p_Count > 1),
        },
        EnumValues = new Dictionary<(string, string), string>
        {
            // Frostbite 2 gives an evaluator no particle's speed, nor the wind. What reads the speed, over the speed
            // named normal, spawns at that speed or faster; indoors there is no wind.
            [("EmittableField", "EfNormSpeed")] = "EfOne",
            [("EmittableField", "EfNormWindSpeed")] = "EfZero",
            [("EmittableField", "EfEmitterNormWindSpeed")] = "EfZero",
        },
        // Evaluators and connections name the parameters of an effect parameter list instead.
        HeldByReferrers = new HashSet<string> { "EffectParameterList" },
    };

    /// <summary>
    /// The effect parameters Frostbite 2 has no name for, by the emitter parameter each becomes: one
    /// an effect component sets from its property of that name. A level sequence drives SequenceDriven
    /// through the effect component of the object it grows.
    /// </summary>
    private static readonly Dictionary<string, string> s_EmitterParameters = new() { ["SequenceDriven"] = "EmitterParameter1" };

    private static readonly Dictionary<int, int> s_ParameterFields = s_EmitterParameters.ToDictionary(
        p_P => (int)FbUtils.HashQuick(p_P.Key), p_P => (int)FbUtils.HashQuick(p_P.Value));

    private static object EmitterParameter(string p_Name) => s_EmitterParameters.GetValueOrDefault(p_Name, p_Name);

    /// <summary>A field id, that of the emitter parameter it becomes where it names an effect parameter Frostbite 2 has no name for.</summary>
    private static object ParameterField(object p_Id) => s_ParameterFields.GetValueOrDefault((int)p_Id, (int)p_Id);

    /// <summary>
    /// What a processor without an evaluator takes for the evaluator's value, which Frostbite 2 keeps in the
    /// processor: one, which leaves the processor's own value as it is, but for those whose value is a vector or a
    /// colour. Those are what Frostbite 2's own emitters have there. Left zero, a colour is black and a size nothing.
    /// </summary>
    private static object Unevaluated(object p_Processor) => p_Processor switch
    {
        IUpdateColorData s_Color => new Vec4 { x = s_Color.Color.x, y = s_Color.Color.y, z = s_Color.Color.z, w = 1f },
        ISpawnDirectionData => new Vec4 { y = 1f },
        ISpawnPositionData => new Vec4 { w = 1f },
        IUpdateRotationData or IUpdateTextureCoordsData or ISpawnAnimationFrameData => new Vec4 { x = 1f },
        ISpawnAnimationData or ISpawnOrientationData => new Vec4(),
        _ => new Vec4 { x = 1f, y = 1f, z = 1f, w = 1f },
    };

    /// <summary>The type of an emitter's emittables that also says how quads align, as Frostbite 2 has it.</summary>
    private static EmittableType Emittables(IEmitterTemplateData p_Template) => (p_Template.EmittableType, p_Template.EmittableAlignment) switch
    {
        (EmittableType.EmittableType_Quad, EmittableAlignment.EmittableAlignment_Screen) => EmittableType.ScreenAlignedQuad,
        // A quad stretched by its motion lies along its direction.
        (EmittableType.EmittableType_Quad, EmittableAlignment.EmittableAlignment_Direction or EmittableAlignment.EmittableAlignment_MotionStretch) => EmittableType.DirectionAlignedQuad,
        (EmittableType.EmittableType_Quad, EmittableAlignment.EmittableAlignment_World or EmittableAlignment.EmittableAlignment_WorldFixedRotation) => EmittableType.WorldAlignedQuad,
        (EmittableType.EmittableType_Quad, _) => EmittableType.Quad,
        (EmittableType.EmittableType_Mesh, _) => EmittableType.ParticleMesh,
        (EmittableType.EmittableType_Point, _) => EmittableType.Point,
        (EmittableType.EmittableType_Ribbon, _) => EmittableType.Trail,
        (var s_Type, _) => s_Type,
    };
}
