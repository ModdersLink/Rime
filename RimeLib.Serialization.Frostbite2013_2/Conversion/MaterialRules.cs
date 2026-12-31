using System.Collections.Generic;
using RimeLib.Serialization.Conversion;

namespace RimeLib.Serialization.Frostbite2013_2;

/// <summary>What the materials of objects become in Frostbite 2.</summary>
internal static class MaterialRules
{
    public static Conversion.ConversionRules ToFrostbite2 { get; } = new()
    {
        // This engine's games ship no material names; the impact effects, sounds and decals of a material's
        // row say what surface it is, and Battlefield 3 names its materials after the surface. Earlier keywords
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
    };
}
