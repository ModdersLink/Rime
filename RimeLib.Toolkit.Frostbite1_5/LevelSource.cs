using System.Numerics;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Math;
using RimeLib.Serialization.Frostbite1_5;
using RimeLib.Shader.Frostbite1_5;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Toolkit.Frostbite1_5;

/// <summary>Reads a multiplayer level of a Frostbite 1.5 game, Battlefield: Bad Company 2.</summary>
public sealed class LevelSource : ILevelSource
{
    public string Game => "BC2";

    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite1_5];

    public IReadOnlyList<string> Superbundles(string p_Level) => [$"win32/{p_Level}/level", $"win32/{p_Level}/terrain"];

    public ImportedLevel Read(IEngineMounter p_Mounter, string p_Level, TextWriter p_Log)
    {
        var s_Content = new GameContent(p_Mounter);
        var s_Level = s_Content.Partition(p_Level)?.Primary ?? throw new BuildException(BuildError.InvalidInput, $"The game has no level '{p_Level}'.");
        // A map of another mode's level can bring that one's too.
        var s_Shaders = p_Mounter.GetResources().Where(p_R => p_R.Value.FirstVariant.GetResourceType() == ResourceType.Dx9ShaderDatabase).ToList();
        var s_Own = s_Shaders.Where(p_R => s_Shaders.Count == 1 || p_R.Key.StartsWith(p_Level + "/", StringComparison.OrdinalIgnoreCase)).ToList();
        if (s_Own.Count != 1)
            throw new BuildException(BuildError.Unsupported, $"The mounted level has {s_Own.Count} shader databases of its own, not one.");

        var s_Database = new ShaderDatabase(s_Own[0].Value.FirstVariant.ReadAll());
        var s_Materials = new MaterialReader(s_Content);
        var s_Models = new ModelReader(s_Content, s_Database, s_Materials);
        var s_Placements = new PlacementReader(s_Content, s_Models);
        var s_Mode = new ModeReader(s_Content, s_Level);
        s_Placements.Read(s_Level, s_Mode.Crates);
        foreach (var (s_Reason, s_Count) in s_Placements.Skipped)
            p_Log.WriteLine($"Left out {s_Count}: {s_Reason}");
        foreach (var s_Material in s_Materials.Skipped.Order())
            p_Log.WriteLine($"Left out the material {s_Material}");

        foreach (var (s_Name, s_Color) in s_Materials.Dark)
            p_Log.WriteLine($"Lifted a material that is all but black, {s_Color:0.0000}: {s_Name}");

        var s_Layered = s_Materials.Layered.ToList();
        p_Log.WriteLine($"{s_Layered.Count} of {s_Placements.Models.SelectMany(p_M => p_M.Materials).Distinct().Count()} materials blend textures at different places and get two");
        foreach (var (s_Material, s_Surface) in s_Layered.OrderBy(p_L => p_L.Material.Name))
            p_Log.WriteLine($"  {s_Material.Name}: {s_Material.Diffuse ?? "no fine texture"}, off by {s_Surface.Error.Single:P0} with one texture and {s_Surface.Error.Layered:P0} with two");

        if (s_Mode.LaterVehicles > 0)
            p_Log.WriteLine($"Left out {s_Mode.LaterVehicles} vehicles of the later bases.");

        foreach (var s_Area in s_Mode.Setup.DeathAreas)
            p_Log.WriteLine($"Death area of {s_Area.Damage:0} after {s_Area.Seconds:0} s from {s_Area.Bottom:0.0} to {s_Area.Top:0.0} m up around {s_Area.Corners.Average(p_C => p_C[0]):0} {s_Area.Corners.Average(p_C => p_C[1]):0}");

        foreach (var s_Note in s_Mode.Setup.TakeAwaySpawnsOutside())
            p_Log.WriteLine(s_Note);

        var s_Ground = GroundReader.Read(p_Mounter, s_Content, s_Level, s_Database, s_Materials, s_Models, s_Mode.Setup.Area, p_Log);
        // The point of a flag hangs in the air, about as high as a soldier's head. Its pole stands on what is below.
        var s_Surfaces = new LevelSurfaces(s_Placements.Models, s_Placements.Placements, s_Ground.Height);
        foreach (var s_Flag in s_Mode.Setup.Flags)
            s_Flag.At[3] = s_Surfaces.Below(s_Flag.At[0], s_Flag.At[3], s_Flag.At[1]);
        foreach (var s_Station in s_Mode.Setup.Stages.SelectMany(p_S => p_S.Stations))
            s_Station[3] = s_Surfaces.Floor(s_Station[0], s_Station[3], s_Station[1], LevelSurfaces.Station);
        foreach (var s_Note in s_Mode.Setup.PutSpawnsDown(s_Surfaces))
            p_Log.WriteLine(s_Note);

        return new ImportedLevel(p_Level[(p_Level.LastIndexOf('/') + 1)..].ToUpperInvariant(), WeatherReader.Read(s_Content, s_Level, s_Materials.Texture), s_Ground,
            s_Placements.Models, s_Placements.Placements, s_Mode.Setup, s_Mode.Vehicles, AmbienceReader.Read(s_Content, s_Level),
            p_Name => s_Materials.Texture(p_Name) ?? throw new BuildException(BuildError.Unsupported, $"The game has no texture '{p_Name}'."),
            [
                "the ground's own physics materials, and litter on it", "the waves at the shore", "the collapse of a whole house, and debris that lies around",
                "graffiti and other see-through materials that are not glass", "invisible walls",
            ]) { Mode = s_Mode.Mode, MaxVehicleHeight = s_Level.Float("MaxVehicleHeight") is > 0 and var s_Highest ? s_Highest : null };
    }
}
