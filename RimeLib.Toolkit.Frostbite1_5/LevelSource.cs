using System.Numerics;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Serialization.Frostbite1_5;
using RimeLib.Shader.Frostbite1_5;
using RimeLib.Terrain.Frostbite1_5;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Toolkit.Frostbite1_5;

/// <summary>Reads a conquest level of a Frostbite 1.5 game, Battlefield: Bad Company 2.</summary>
public sealed class LevelSource : ILevelSource
{
    private const string c_Team1 = "Team1";
    private const string c_Team2 = "Team2";

    /// <summary>In the names of the vehicles that only the scene at the end of a round shows.</summary>
    private const string c_Victory = "Victory";

    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite1_5];

    public IReadOnlyList<string> Superbundles(string p_Level) => [$"win32/{p_Level}/level", $"win32/{p_Level}/terrain"];

    public ImportedLevel Read(IEngineMounter p_Mounter, string p_Level, TextWriter p_Log)
    {
        var s_Content = new GameContent(p_Mounter);
        var s_Level = s_Content.Partition(p_Level)?.Primary ?? throw new BuildException(BuildError.InvalidInput, $"The game has no level '{p_Level}'.");
        var s_Shaders = Resources(p_Mounter, ResourceType.Dx9ShaderDatabase).ToList();
        if (s_Shaders.Count != 1)
            throw new BuildException(BuildError.Unsupported, $"The mounted level has {s_Shaders.Count} shader databases, not one.");

        var s_Materials = new MaterialReader(s_Content);
        var s_Placements = new PlacementReader(s_Content, new ModelReader(s_Content, new ShaderDatabase(s_Shaders[0]), s_Materials));
        s_Placements.Read(s_Level);
        foreach (var (s_Reason, s_Count) in s_Placements.Skipped)
            p_Log.WriteLine($"Left out {s_Count}: {s_Reason}");
        foreach (var s_Material in s_Materials.Skipped.Order())
            p_Log.WriteLine($"Left out the material {s_Material}");

        // The tile in the middle has all of the playable area. The ones around it are the coarse land to the horizon.
        var s_Tiles = Resources(p_Mounter, ResourceType.TerrainHeightfield).Select(p_Data => new Heightfield(p_Data)).ToList();
        var s_Tile = s_Tiles.Where(p_Tile => p_Tile.Covers(0, 0)).MinBy(p_Tile => p_Tile.Spacing) ??
                     throw new BuildException(BuildError.Unsupported, "The level has no terrain at its middle.");
        if (s_Tile.MinX != -s_Tile.MaxX || s_Tile.MinZ != -s_Tile.MaxZ || s_Tile.MaxX != s_Tile.MaxZ)
            throw new BuildException(BuildError.Unsupported, "The terrain's tile is not a square around the middle of the level.");

        return new ImportedLevel(p_Level[(p_Level.LastIndexOf('/') + 1)..].ToUpperInvariant(), WeatherReader.Read(s_Content, s_Level, s_Materials.Texture),
            new ImportedGround((int)(s_Tile.MaxX - s_Tile.MinX), s_Tile.MinY, s_Tile.MaxY, s_Tile.HeightAt),
            s_Placements.Models, s_Placements.Placements, Conquest(s_Content, s_Level), Vehicles(s_Content, s_Level).ToList(),
            p_Name => s_Materials.Texture(p_Name) ?? throw new BuildException(BuildError.Unsupported, $"The game has no texture '{p_Name}'."),
            [
                $"{s_Tiles.Count - 1} outer tiles of the terrain, the terrain's own materials, decals and roads",
                "water, sounds and effects", "destruction: buildings and props are static, in their whole state",
                "glass, graffiti and other see-through materials", "invisible walls",
            ]);
    }

    private static IEnumerable<byte[]> Resources(IEngineMounter p_Mounter, ResourceType p_Type) =>
        p_Mounter.GetResources().Where(p_R => p_R.Value.FirstVariant.GetResourceType() == p_Type).Select(p_R => p_R.Value.FirstVariant.ReadAll());

    private static LevelModeSetup Conquest(GameContent p_Content, DbxInstance p_Level)
    {
        var s_Objects = p_Level.Partition.Instances;
        var s_Points = s_Objects.Where(p_I => p_I.Type == "CapturePointEntityData").ToList();
        LevelModeBase Point(DbxInstance p_Point) => new()
        {
            At = Place(p_Point.Transform()),
            Spawns = p_Content.FollowAll(p_Point, "Spawners").SelectMany(p_Spawner => p_Content.FollowAll(p_Spawner, "AlternativeSpawnPoints"))
                .Select(p_Spawn => Place(p_Spawn.Transform())).ToArray(),
            // Some points are taken in a box, and have a radius of next to nothing.
            Radius = System.Math.Max(p_Point.Float("CaptureRadius"), 10),
        };

        LevelModeBase Base(string p_Team) => s_Points.Where(p_P => p_P.Bool("UnableToChangeTeam") && p_P.Text("InitialOwnerTeam") == p_Team).Select(Point).Select(Lower).FirstOrDefault() ??
                                            throw new BuildException(BuildError.Unsupported, $"The level has no base of {p_Team}.");

        // The point of a base hangs in the air, where its icon is.
        LevelModeBase Lower(LevelModeBase p_Base)
        {
            if (p_Base.Spawns.Length > 0)
                p_Base.At[3] = p_Base.Spawns.Average(p_Spawn => p_Spawn[3]);
            return p_Base;
        }

        var s_Tickets = s_Objects.Where(p_I => p_I.Type == "TicketCounterEntityData").Select(p_I => p_I.Field("InitialTicketCount")?.Integers() is [var s_Count, ..] ? s_Count : 0).ToList();
        return new LevelModeSetup
        {
            Area = Area(p_Content, p_Level),
            Bases = [Base(c_Team1), Base(c_Team2)],
            Flags = s_Points.Where(p_P => !p_P.Bool("UnableToChangeTeam")).OrderBy(p_P => p_P.Integer("Index")).Select(Point).ToArray(),
            Tickets = s_Tickets.DefaultIfEmpty(0).Max(),
        };
    }

    /// <summary>The corners of the area that soldiers may not leave: a ring of objects of which each names the next.</summary>
    private static double[][] Area(GameContent p_Content, DbxInstance p_Level)
    {
        const string c_Player = "UAV";
        foreach (var s_Trigger in p_Level.Partition.Instances.Where(p_I => p_I.Type == "CombatAreaTriggerEntityData"))
        {
            var s_First = p_Content.FollowAll(s_Trigger, "Geometry").FirstOrDefault(p_G => !p_G.Text("Name").StartsWith(c_Player, StringComparison.Ordinal));
            var s_Corners = new List<double[]>();
            var s_Seen = new HashSet<string>();
            for (var s_Corner = s_First; s_Corner != null && s_Seen.Add(s_Corner.Id); s_Corner = p_Content.Follow(s_Corner, "Next"))
            {
                var s_At = s_Corner.Transform().Translation;
                s_Corners.Add([s_At.X, s_At.Z]);
            }

            if (s_Corners.Count >= 3)
                return s_Corners.ToArray();
        }

        throw new BuildException(BuildError.Unsupported, "The level has no combat area.");
    }

    private static IEnumerable<ImportedVehicle> Vehicles(GameContent p_Content, DbxInstance p_Level) =>
        from s_Spawn in p_Level.Partition.Instances
        where s_Spawn.Type == "VehicleSpawnEntityData" && s_Spawn.Bool("Enabled") && !s_Spawn.Text("Name").Contains(c_Victory, StringComparison.OrdinalIgnoreCase)
        let s_Vehicle = s_Spawn.Reference("Vehicle") is { } s_Reference ? DbxPartition.Split(s_Reference).Partition : null
        where s_Vehicle != null
        select new ImportedVehicle(s_Spawn.Id, s_Vehicle[(s_Vehicle.LastIndexOf('/') + 1)..].ToLowerInvariant(), s_Spawn.Transform());

    /// <summary>A place of a game mode: x, z, the turn around the up axis and the height.</summary>
    private static double[] Place(Matrix4x4 p_Transform)
    {
        var s_At = p_Transform.Translation;
        return [s_At.X, s_At.Z, System.Math.Atan2(p_Transform.M31, p_Transform.M33) * 180 / System.Math.PI, s_At.Y];
    }
}
