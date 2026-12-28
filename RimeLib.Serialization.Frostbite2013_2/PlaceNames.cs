using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RimeLib.Frostbite;
using RimeLib.Serialization.Conversion;

namespace RimeLib.Serialization.Frostbite2013_2;

/// <summary>
/// The names of the flags of Battlefield 4's levels, from its English texts. An installed game has the texts of its own
/// language only, and a level has to come out the same from each.
/// </summary>
public class PlaceNames : IPlaceNames
{
    private static readonly Lazy<Dictionary<string, string>> s_Names = new(() =>
    {
        using var s_Reader = new StreamReader(typeof(PlaceNames).Assembly.GetManifestResourceStream("PlaceNames.txt")!);
        return s_Reader.ReadToEnd().Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries).Select(p_L => p_L.Split('=', 2)).ToDictionary(p_L => p_L[0], p_L => p_L[1]);
    });

    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite2013_2];

    /// <summary>Every name, by its id.</summary>
    public static IReadOnlyDictionary<string, string> All => s_Names.Value;

    public string? Name(string p_Text) => s_Names.Value.GetValueOrDefault(p_Text);
}
