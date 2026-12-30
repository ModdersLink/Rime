using System;
using System.Collections.Generic;
using System.Linq;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization.Conversion;
using FbUtils = RimeLib.Frostbite.Utils;

namespace RimeLib.Serialization.Frostbite2013_2;

/// <summary>
/// What of Battlefield 4's own content Battlefield 3 has under another name, number or id. What holds for every game of
/// the two engines is in <see cref="ConversionRules"/>.
/// </summary>
public class WarsawToVenice : IGameConversionRules
{
    public string Source => "Warsaw";

    public string Target => "Venice";

    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite2013_2];

    public Conversion.ConversionRules Rules => s_Rules;

    private static readonly Conversion.ConversionRules s_Rules = new()
    {
        Fields = new Dictionary<(string, string), FieldSource>
        {
            // The emitter parameter of fx/globaleffectparameterlist an evaluator reads.
            [("EvaluatorData", "EmitterParameter")] = new("Parameter.Name", p_Name => EmitterParameter((string)p_Name)),
            // A property that sets an effect parameter BF3 has no name for sets the one it becomes.
            [("PropertyConnection", "SourceFieldId")] = new("SourceFieldId", ParameterField),
            [("PropertyConnection", "TargetFieldId")] = new("TargetFieldId", ParameterField),
            [("DataField", "Id")] = new("Id", ParameterField),
            // BF3's game configuration, which a level names.
            [("LevelData", "GameConfigurationName")] = new("", _ => "gameconfigurations/game") { Reads = ["GameConfigurationName"] },
            [("AtlasTextureAsset", "NormalmapName")] = new("", _ => "Systems/Emitter/DefaultNormalmap"),
        },
        // BF4 ships no material names; the impact effects, sounds and decals of a material's row say
        // what surface it is, and BF3 names its materials after the surface. Earlier keywords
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
        // A sub-world is included by game mode through BF3's own level layer inclusion
        // (levellayerinclusion), not a converted copy of levels/mp/levellayerinclusion.
        EquivalentReferences = new Dictionary<(GUID, GUID), (GUID, GUID)>(WarsawToVeniceSounds.References())
        {
            [(new GUID("9694af88-7a9a-4740-b714-5cacdcabbc25"), new GUID("24727b40-75c3-433c-8603-e4faa1205be4"))] =
                (new GUID("8553f314-33c6-11de-9a60-82a633f14a46"), new GUID("8b89e816-f442-4194-a093-1f82487cf732")),
        },
    };

    /// <summary>
    /// The effect parameters BF3 has no name for, by the emitter parameter each becomes: one
    /// an effect component sets from its property of that name. A level sequence drives SequenceDriven
    /// through the effect component of the object it grows.
    /// </summary>
    private static readonly Dictionary<string, string> s_EmitterParameters = new() { ["SequenceDriven"] = "EmitterParameter1" };

    private static readonly Dictionary<int, int> s_ParameterFields = s_EmitterParameters.ToDictionary(
        p_P => (int)FbUtils.HashQuick(p_P.Key), p_P => (int)FbUtils.HashQuick(p_P.Value));

    private static object EmitterParameter(string p_Name) => s_EmitterParameters.GetValueOrDefault(p_Name, p_Name);

    /// <summary>A field id, that of the emitter parameter it becomes where it names an effect parameter BF3 has no name for.</summary>
    private static object ParameterField(object p_Id) => s_ParameterFields.GetValueOrDefault((int)p_Id, (int)p_Id);
}
