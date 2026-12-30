using System;
using System.Collections.Generic;
using System.Linq;
using Rime.Serialization.Types;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization.Conversion;
using FbUtils = RimeLib.Frostbite.Utils;

namespace RimeLib.Serialization.Frostbite2013_2;

public class ConversionRules : IConversionRules
{
    private static readonly string[] s_Fade = ["TransparencyFadeStart", "TransparencyFadeEnd", "TransparencyFadeClamp", "TransparencyFadeCurve"];

    /// <summary>
    /// To Frostbite 2, which names some enum values differently, keeps single values where this engine
    /// has structs or flags, and has one emitter template where this engine has one per quality.
    /// </summary>
    private static readonly Conversion.ConversionRules s_ToFrostbite2 = new()
    {
        // Frostbite 2 has one emitter template, which is the partition's primary instance. Its mesh
        // variation redirects are entries without materials, which take the mesh's plain entry's.
        Types = new Dictionary<string, string>
        {
            ["ScalableEmitterDocument"] = "EmitterDocument",
            // Frostbite 2's effects have their lights as emitters that act as one (IDerivedFields.Light).
            ["LightEffectEntityData"] = "EmitterEntityData",
            // A visual environment logic fades in, by an area say: Frostbite 2's placed ones take a visibility as well.
            ["LogicVisualEnvironmentReferenceObjectData"] = "VisualEnvironmentReferenceObjectData",
            ["MeshVariationDatabaseRedirectEntry"] = "MeshVariationDatabaseEntry",
            ["AudioGraphValueParameterConfigData"] = "SoundPatchConfigurationParameterEntry",
            ["AudioGraphAssetParameterConfigData"] = "SoundPatchConfigurationAssetEntry",
            // Evaluators Frostbite 2 has none of, as its own nearest ones.
            ["SplineData"] = "PolynomialOperatorData",
            ["SuperSphereEvaluatorData"] = "SphereEvaluatorData",
            ["DefaultEvaluatorData"] = "SphereEvaluatorData",
        },
        Added = SoundRules.ConfiguredPatches,
        ReplacedAcross = Environments.Fill,
        Replaced = p_Partition => Movies.Loop(Starts.Ask(Glides.Replace(p_Partition))),
        Primary = new Dictionary<string, string> { ["ScalableEmitterDocument"] = "TemplateDataHigh" },
        Fields = new Dictionary<(string, string), FieldSource>(SoundRules.Fields)
        {
            [("ScalableEmitterDocument", "TemplateData")] = new("TemplateDataHigh"),
            [("ScalableEmitterDocument", "RootProcessor")] = new("TemplateDataHigh.RootProcessor"),
            [("DebrisClusterData", "ClusterLifetime")] = new("RuntimeClusterLifetime"),
            [("EffectEntityData", "LowEndPc")] = new("Enable.Low"),
            [("EffectEntityData", "MediumPc")] = new("Enable.Medium"),
            [("EffectEntityData", "HighEndPc")] = new("Enable.High"),
            [("EffectEntityData", "MaxInstanceCount")] = new("MaxActiveInstanceCount.High"),
            // Frostbite 2 names the emitter parameter of fx/globaleffectparameterlist an evaluator reads.
            [("EvaluatorData", "EmitterParameter")] = new("Parameter.Name", p_Name => EmitterParameter((string)p_Name)),
            // A property that sets an effect parameter Frostbite 2 has no name for sets the one it becomes.
            [("PropertyConnection", "SourceFieldId")] = new("SourceFieldId", ParameterField),
            [("PropertyConnection", "TargetFieldId")] = new("TargetFieldId", ParameterField),
            [("DataField", "Id")] = new("Id", ParameterField),
            [("EmitterTemplateData", "EmittableType")] = new("", p_Template => Emittables((IEmitterTemplateData)p_Template))
            {
                Reads = ["EmittableType", "EmittableAlignment"],
            },
            // Frostbite 2's game configuration, which a level names.
            [("LevelData", "GameConfigurationName")] = new("", _ => "gameconfigurations/game") { Reads = ["GameConfigurationName"] },
            // Processors here have no switch to turn them off, nor has a visual environment's radiosity.
            [("ProcessorData", "Enable")] = new("", _ => true),
            [("ProcessorData", "DefaultValues")] = new("", Unevaluated),
            [("EnlightenComponentData", "Enable")] = new("", _ => true),
            // Frostbite 2 ranks a placed environment by its reference, and what logic shows above all others.
            [("LogicVisualEnvironmentReferenceObjectData", "Priority")] = new("Blueprint.Object.Priority", p_Priority => 10000000 + (p_Priority as int? ?? 0)),
            // A light that only bounces (no direct light) has no switch in Frostbite 2, and its renderer hands Enlighten
            // only the lights it draws: hidden, it would light nothing, its bounce included. So it stays shown, bounces
            // what this engine's would (Override: the colour scale as it is, Multiply's product worked out), and gives
            // just above the least direct light the renderer keeps, too little to see or to shine through floors.
            [("LocalLightEntityData", "Visible")] = new("", p_Light => p_Light is ILocalLightEntityData { Visible: true } s_Light && (s_Light.DirectLightEnable || s_Light.EnlightenEnable))
            {
                Reads = ["Visible", "DirectLightEnable", "EnlightenEnable"],
            },
            [("LocalLightEntityData", "EnlightenColorMode")] = new("", p_Light => BouncesOnly(p_Light) ? EnlightenColorMode.EnlightenColorMode_Override : ((ILocalLightEntityData)p_Light).EnlightenColorMode)
            {
                Reads = ["EnlightenColorMode", "DirectLightEnable", "EnlightenEnable", "Visible"],
            },
            [("LocalLightEntityData", "EnlightenColorScale")] = new("", p_Light => BouncesOnly(p_Light) ? BounceColor((ILocalLightEntityData)p_Light) : ((ILocalLightEntityData)p_Light).EnlightenColorScale)
            {
                Reads = ["EnlightenColorScale", "EnlightenColorMode", "Color", "Intensity", "DirectLightEnable", "EnlightenEnable", "Visible"],
            },
            [("LocalLightEntityData", "Intensity")] = new("", p_Light => BouncesOnly(p_Light) ? LeastDirectIntensity((ILocalLightEntityData)p_Light) : ((ILocalLightEntityData)p_Light).Intensity)
            {
                Reads = ["Intensity", "Color", "Radius", "DirectLightEnable", "EnlightenEnable", "Visible"],
            },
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
            // Frostbite 2 names a track's keys resource.
            [("TransformPartPropertyTrackData", "ResourceName")] = new("Resource"),
            [("AtlasTextureAsset", "TextureName")] = new("Name"),
            [("AtlasTextureAsset", "NormalmapName")] = new("", _ => "Systems/Emitter/DefaultNormalmap"),
            [("AtlasTextureAsset", "AnimationFrameColumnCount")] = new("AnimationColumnCount"),
            [("AtlasTextureAsset", "EnableAnimation")] = new("AnimationFrameCount", p_Count => (int)p_Count > 1),
            [("DataBusData", "Descriptor")] = new("Interface"),
            // The bus flags' bits, in the order Frostbite 2 has the fields: bit 1 is set where a
            // connection uses the interface; the others follow from that order.
            [("DataBusData", "NeedNetworkId")] = new("Flags", Bit(0)),
            [("DataBusData", "InterfaceHasConnections")] = new("Flags", Bit(1)),
            [("DataBusData", "AlwaysCreateEntityBusClient")] = new("Flags", Bit(2)),
            [("DataBusData", "AlwaysCreateEntityBusServer")] = new("Flags", Bit(3)),
            [("SoundWaveAsset", "Variations")] = new("", p_Wave => Variations((ISoundWaveAsset)p_Wave))
            {
                Reads = ["RuntimeVariations", "Segments", "Subtitles"],
            },
            [("FogComponentData", "TransparencyFadeStart")] = new("", p_Fog => Fade((IFogComponentData)p_Fog).Start) { Reads = s_Fade },
            [("FogComponentData", "TransparencyFadeEnd")] = new("", p_Fog => Fade((IFogComponentData)p_Fog).End) { Reads = s_Fade },
            [("FogComponentData", "TransparencyFadeClamp")] = new("", p_Fog => Fade((IFogComponentData)p_Fog).Clamp) { Reads = s_Fade },
            // Set exactly where the variation's segments have seek tables, in both engines.
            [("SoundWaveVariation", "SeekTablesSize")] = new("PersistentDataSize"),
            [("GameObjectData", "IsEventConnectionTarget")] = new("Flags", Realm(25)),
            [("GameObjectData", "IsPropertyConnectionTarget")] = new("Flags", Realm(27)),
        },
        EnumValues = new Dictionary<(string, string), string>
        {
            [("SoundWaveVariationSelection", "SoundWaveVariationSelection_Sequential")] = "SwvsSequential",
            [("SoundWaveVariationSelection", "SoundWaveVariationSelection_Random")] = "SwvsRandom",
            // Frostbite 2 gives an evaluator no particle's speed, nor the wind. What reads the speed, over the speed
            // named normal, spawns at that speed or faster; indoors there is no wind.
            [("EmittableField", "EfNormSpeed")] = "EfOne",
            [("EmittableField", "EfNormWindSpeed")] = "EfZero",
            [("EmittableField", "EfEmitterNormWindSpeed")] = "EfZero",
            // The value between Unconnected and Bus in both engines.
            [("SoundGraphPluginConnectionType", "SoundGraphPluginConnectionType_Signal")] = "SoundGraphPluginConnectionType_Voice",
        },
        Unwrap = new Dictionary<string, string>
        {
            ["EffectWithSpeedRange"] = "Effect",
            // Frostbite 2 has one value for every quality setting.
            ["QualityScalableFloat"] = "High",
            ["AudioGraphNodePort"] = "UnconnectedValue",
            // Where Frostbite 2 references the shader alone, as decal templates do.
            ["SurfaceShaderInstanceDataStruct"] = "Shader",
        },
        // Each such resource is named after the asset's partition, which is how Frostbite 2 finds it;
        // a GroupHavokAsset's is not.
        NamedResources = new HashSet<string>
        {
            "RigidMeshAsset.MeshSetResource",
            "SkinnedMeshAsset.MeshSetResource",
            "CompositeMeshAsset.MeshSetResource",
            "TextureAsset.Resource",
            "HavokAsset.Resource",
            "EnlightenShaderDatabaseAsset.DatabaseResource",
            "TerrainData.VisualResource",
        },
        // A static model group's external assets line up with its members and part bounds.
        PositionalLists = new HashSet<string> { "GroupHavokAsset.ExternalAssets" },
        // Evaluators and connections name the parameters of fx/globaleffectparameterlist instead.
        HeldByReferrers = new HashSet<string> { "EffectParameterList" },
        // Frostbite 2 has nothing that makes a vector of numbers other objects set.
        Outputs = new Dictionary<string, Func<object, object>>
        {
            ["VecBuilderEntityData"] = p_Builder => p_Builder is IVecBuilderEntityData s_Vec
                ? new Vec4 { x = s_Vec.X, y = s_Vec.Y, z = s_Vec.Z, w = s_Vec.W } : p_Builder,
        },
        // A sub-world's network registry is a partition beside it.
        NetworkRegistrySuffix = "_networkregistry_win32",
        // BF4 ships no material names; the impact effects, sounds and decals of a material's row say
        // what surface it is, and Frostbite 2 names its materials after the surface. Earlier keywords
        // win among equals, so the specific come before the general.
        MaterialKeywords =
        [
            ("steampipe", "Steampipe"), ("chickenwire", "ChickenWire"), ("fence", "Fences"),
            ("concrete", "Concrete"), ("brick", "Brick"), ("marble", "Marble"), ("ceramic", "Tile"), ("tile", "Tile"),
            ("plaster", "Plaster"), ("metal", "Metal"), ("wood", "Wood"), ("glass", "Glass"), ("plastic", "Plastic"),
            ("cloth", "Cloth"), ("gravel", "Gravel"), ("sand", "Sand"), ("stone", "Stone"), ("grass", "Grass"),
            ("foliage", "Foliage"), ("leaves", "Leafs"), ("tarmac", "Tarmac"), ("asphalt", "Tarmac"), ("water", "Water"),
            ("mud", "Mud"), ("dirt", "Dirt"), ("earth", "Dirt"), ("snow", "Snow"), ("ice", "Ice"),
            ("hithead", "Head"), ("head", "Head"), ("hitbody", "Body"), ("limbs", "Body"), ("body", "Body"), ("soldier", "Body"),
        ],
        // What damages an object is its physics property's row. BF4 numbers its materials anew, so the same
        // property sits at another index: told by the projectiles both games have (the bullets of
        // 556x45mmnato have property 76 in BF4 and 77 in BF3) and by what each takes from them.
        MaterialProperties = new PropertyRules
        {
            // Indestructible, NoPassThrough, AllProjectiles, BulletsOnly: the same from every weapon below.
            Same = new Dictionary<uint, uint> { [33] = 34, [108] = 110, [109] = 111, [110] = 112 },
            // The damage classes were balanced anew for BF4, which is what breaks its objects when they should.
            // Each gets an index BF3 has no grid row and no content for, and is like BF3's nearest class.
            Carried = new Dictionary<uint, (uint, uint)>
            {
                [71] = (68, 72), [72] = (69, 73), [73] = (70, 74), [74] = (100, 75), [141] = (101, 147), [145] = (102, 152),
                [163] = (104, 75), [164] = (119, 73), [165] = (125, 152), [193] = (144, 110), [197] = (163, 152),
            },
            Weapons = new Dictionary<uint, uint>
            {
                [77] = 76, [85] = 83, [166] = 83, // bullets, of bolt action rifles, of 338magnum
                [88] = 86, [164] = 153, [146] = 140, // buckshot, flechettes, frag rounds
                [79] = 78, [139] = 134, [80] = 79, [123] = 120, [115] = 234, // blasts of rockets, frag rounds, hand grenades, C4, Javelins
                [82] = 81, [87] = 85, [116] = 114, [151] = 144, // Stingers, rockets, 40mm grenades, EMP missiles
                [113] = 111, [149] = 142, // knife, repair tool
            },
        },
        // A sub-world is included by game mode through Frostbite 2's own level layer inclusion
        // (levellayerinclusion), not a converted copy of levels/mp/levellayerinclusion.
        EquivalentReferences = new Dictionary<(GUID, GUID), (GUID, GUID)>(SoundSystemReferences.ToFrostbite2())
        {
            [(new GUID("9694af88-7a9a-4740-b714-5cacdcabbc25"), new GUID("24727b40-75c3-433c-8603-e4faa1205be4"))] =
                (new GUID("8553f314-33c6-11de-9a60-82a633f14a46"), new GUID("8b89e816-f442-4194-a093-1f82487cf732")),
        },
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

    private static Func<object, object> Bit(int p_Bit) => p_Flags => ((ushort)p_Flags & (1 << p_Bit)) != 0;

    /// <summary>
    /// The realms that connect to an object, from the two bits of its flags at <paramref name="p_Shift"/>:
    /// none, client, server or both here, and client, server, both or none in Frostbite 2.
    /// </summary>
    private static Func<object, object> Realm(int p_Shift) => p_Flags => (int)((((uint)p_Flags >> p_Shift) + 3) & 3);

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

    /// <summary>
    /// How transparent surfaces fade by distance, without the curve Frostbite 2 does not have: along the line through where
    /// the curve reaches 15 and 85 percent of its end, up to that end. Without such a line, as for a curve that falls to 0
    /// again, only the end counts.
    /// </summary>
    private static (float Start, float End, float Clamp) Fade(IFogComponentData p_Fog)
    {
        const int c_Steps = 500;
        var s_Curve = p_Fog.TransparencyFadeCurve;
        var s_Last = MathF.Min(p_Fog.TransparencyFadeClamp, 1);

        float At(float p_X) => float.Clamp(((s_Curve.x * p_X + s_Curve.y) * p_X + s_Curve.z) * p_X + s_Curve.w, 0, 1);

        var s_End = At(s_Last);
        float Reaches(float p_Share) => Enumerable.Range(0, c_Steps + 1).Select(p_I => s_Last * p_I / c_Steps).First(p_X => At(p_X) >= p_Share * s_End);

        var s_Low = Reaches(0.15f);
        var s_High = Reaches(0.85f);
        if (s_High <= s_Low)
            return (p_Fog.TransparencyFadeStart, p_Fog.TransparencyFadeEnd, s_End);

        var s_Slope = (At(s_High) - At(s_Low)) / (s_High - s_Low);
        var s_Range = p_Fog.TransparencyFadeEnd - p_Fog.TransparencyFadeStart;
        var s_Start = p_Fog.TransparencyFadeStart + (s_Low - At(s_Low) / s_Slope) * s_Range;
        return (s_Start, s_Start + s_Range / s_Slope, s_End);
    }

    /// <summary>The type of an emitter's emittables that also says how quads align, as Frostbite 2 has it.</summary>
    private static bool BouncesOnly(object p_Light) => p_Light is ILocalLightEntityData { Visible: true, DirectLightEnable: false, EnlightenEnable: true };

    /// <summary>What a light gives Enlighten: in Multiply mode its colour scale times its colour and intensity.</summary>
    private static IVec3 BounceColor(ILocalLightEntityData p_Light) => p_Light.EnlightenColorMode == EnlightenColorMode.EnlightenColorMode_Override
        ? p_Light.EnlightenColorScale
        : new Vec3
        {
            x = p_Light.EnlightenColorScale.x * p_Light.Color.x * p_Light.Intensity,
            y = p_Light.EnlightenColorScale.y * p_Light.Color.y * p_Light.Intensity,
            z = p_Light.EnlightenColorScale.z * p_Light.Color.z * p_Light.Intensity,
        };

    /// <summary>
    /// Frostbite 2 drops a light whose colour times intensity times radius has a squared length under 1e-5. This intensity
    /// makes that length 0.01 (squared 1e-4), a ten-thousandth of what an ordinary lamp of intensity 5 and radius 5 gives.
    /// </summary>
    private static float LeastDirectIntensity(ILocalLightEntityData p_Light)
    {
        var s_Length = MathF.Sqrt(p_Light.Color.x * p_Light.Color.x + p_Light.Color.y * p_Light.Color.y + p_Light.Color.z * p_Light.Color.z) * MathF.Max(p_Light.Radius, 0.001f);
        return s_Length > 0 ? 0.01f / s_Length : 0;
    }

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

    /// <summary>
    /// A sound wave's variations, each with its range of the wave's segments and subtitles, as
    /// Frostbite 2 has them.
    /// </summary>
    private static List<ISoundWaveVariation> Variations(ISoundWaveAsset p_Wave) => p_Wave.RuntimeVariations.Select(p_Variation =>
    {
        var s_Variation = GameTypes.Of(p_Wave).Create<ISoundWaveVariation>();
        s_Variation.Segments = p_Wave.Segments.Skip(p_Variation.FirstSegmentIndex).Take(p_Variation.SegmentCount).ToList();
        s_Variation.Subtitles = p_Wave.Subtitles.Skip(p_Variation.FirstSubtitleIndex).Take(p_Variation.SubtitleCount).ToList();
        s_Variation.PersistentDataSize = p_Variation.PersistentDataSize;
        s_Variation.ChunkIndex = p_Variation.ChunkIndex;
        s_Variation.FirstLoopSegmentIndex = p_Variation.FirstLoopSegmentIndex;
        s_Variation.LastLoopSegmentIndex = p_Variation.LastLoopSegmentIndex;
        return s_Variation;
    }).ToList();

    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite2013_2];

    public Conversion.ConversionRules? For(EngineType p_Target) => p_Target == EngineType.Frostbite2_0 ? s_ToFrostbite2 : null;
}
