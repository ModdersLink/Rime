using System.Numerics;
using Rime.Serialization.Types;
using RimeLib.Content.Mounting;
using RimeLib.Content.Frostbite;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Havok.Frostbite2_0;
using RimeLib.Havok.Frostbite2_0.Frostbite;
using RimeLib.Havok.Frostbite2_0.Packfile;
using RimeLib.Mesh;
using RimeLib.Mesh.Sets;
using RimeLib.Serialization;
using RimeLib.Serialization.Frostbite2_0;
using RimeLib.Shader.Frostbite2_0.Frostbite;
using RimeLib.Terrain.Resources;
using RimeLib.Texture;
using RimeLib.Toolkit.Authoring;
using Vector4 = System.Numerics.Vector4;
using SurfaceShaderType = Rime.Serialization.Frostbite2_0.SurfaceShaderType;

namespace RimeLib.Toolkit.Frostbite2_0;

/// <summary>
/// Writes a level for the light baker: each mesh once, its placements, a linear colour for each triangle, the ground, the lamps,
/// the borders and the brightness of the level, the placements that do not stand at its start, and the walls that can break. A model
/// that can break is one mesh for each of its parts.
/// </summary>
public class LightSceneExporter(IEngineMounter p_Mounter, TextWriter p_Writer)
{
    private const float c_DefaultAlbedo = 0.3f;

    private readonly SurfaceColours m_Colours = new(p_Mounter);
    private readonly List<(string Name, Vector3 Albedo)> m_Materials = [];
    private readonly Dictionary<(string Name, Vector3 Albedo), int> m_MaterialIndices = new();
    private readonly Dictionary<string, (float Area, string? Problem)> m_WithoutColour = new();
    private readonly Dictionary<uint, SurfaceShaderInfo> m_Shaders = new();
    private readonly Dictionary<string, long> m_TrianglesByMarks = new();
    private readonly Dictionary<(IMeshAsset Mesh, uint Variation), IMeshVariationDatabaseEntry> m_Variations = new();

    /// <summary>What the baker needs to know of a lamp, Scene.cs of the baker reads it.</summary>
    [Flags]
    private enum LampMarks : byte
    {
        None = 0,
        IsInIndirectLight = 1,
        Flickers = 2,
        GoesOff = 4,
        CanBreak = 8,
    }

    private sealed record SceneMesh(string Name, int EnlightenType, List<Vector3> Vertices, List<int> Indices, List<int> Materials, List<float[]> Placements)
    {
        /// <summary>The number of the first placement. The scene counts them through all meshes.</summary>
        public int First { get; set; }
    }

    /// <summary>A part that can break, or a whole building that falls.</summary>
    /// <param name="Gone">The placements that go.</param>
    /// <param name="Shown">The damaged ones that come.</param>
    private sealed record Wall(Vector3 Position, int[] Gone, int[] Shown, string Mesh, Vector3 Place, int Part);

    /// <summary>Writes LEVEL.scene and, for each game mode that adds objects, LEVEL-MODE.scene.</summary>
    /// <param name="p_Mod">A project whose changes the scenes have. Only its own game mode gets a scene, and notes.txt says what the scenes do not have of it.</param>
    public bool Export(string p_Level, string p_Folder, int p_Lod, BuiltMod? p_Mod)
    {
        if (p_Mod is null)
            return Export(p_Level, p_Folder, p_Lod, p_Mode => true);

        // Without the changes of an earlier project, and without these for the commands that come later
        PartitionRegistry.ClearRegisteredPartitions();
        try
        {
            PartitionRegistry.ParseAndRegisterAllPartitions(p_Mounter);
            var s_Notes = new ProjectChanges(p_Mod, p_Writer).Apply(FindLevel(p_Level));
            s_Notes.ForEach(p_Writer.WriteLine);
            File.WriteAllLines(Path.Combine(p_Folder, "notes.txt"), s_Notes);
            return Export(p_Level, p_Folder, p_Lod, p_Mode => p_Mod.GameMode is null || p_Mode.Equals(p_Mod.GameMode, StringComparison.OrdinalIgnoreCase));
        }
        finally
        {
            PartitionRegistry.ClearRegisteredPartitions();
        }
    }

    private bool Export(string p_Level, string p_Folder, int p_Lod, Func<string, bool> p_IsWanted)
    {
        if (!PartitionRegistry.Partitions.Any(p_Partition => p_Partition.Name.Equals(p_Level, StringComparison.OrdinalIgnoreCase)))
            PartitionRegistry.ParseAndRegisterAllPartitions(p_Mounter);

        ReadVariations();
        ReadShaders(p_Level);

        var s_Name = p_Level[(p_Level.LastIndexOf('/') + 1)..];
        var s_File = Path.Combine(p_Folder, s_Name);

        // The baker takes all of them, also those of a game mode that adds nothing any more
        foreach (var s_OldFile in Directory.GetFiles(p_Folder, $"{s_Name}-*.scene"))
            File.Delete(s_OldFile);

        if (!Export(p_Level, s_File + ".scene", p_Lod, ""))
            return false;

        var s_Modes = FindLevel(p_Level).Instances.OfType<ISubWorldReferenceObjectData>().Where(p_SubWorld => p_SubWorld.AutoLoad)
            .SelectMany(p_SubWorld => p_SubWorld.InclusionSettings.Get()?.Settings ?? []).SelectMany(p_Setting => p_Setting.Get()?.EnabledOptions ?? []);
        return s_Modes.Distinct(StringComparer.OrdinalIgnoreCase).Where(p_IsWanted).ToList().TrueForAll(p_Mode => Export(p_Level, $"{s_File}-{p_Mode}.scene", p_Lod, p_Mode));
    }

    private static DatabasePartitionBase FindLevel(string p_Level) => PartitionRegistry.Partitions.First(p_Partition => p_Partition.Name.Equals(p_Level, StringComparison.OrdinalIgnoreCase));

    /// <param name="p_GameMode">Only the objects that this game mode adds, without the ground. Empty for the objects that all modes have.</param>
    private bool Export(string p_Level, string p_Destination, int p_Lod, string p_GameMode)
    {
        m_Materials.Clear();
        m_MaterialIndices.Clear();
        m_WithoutColour.Clear();
        m_TrianglesByMarks.Clear();

        var s_Walk = new LevelMeshConverter(p_Mounter, TextWriter.Null) { GameMode = p_GameMode };
        if (!s_Walk.ExportLevelPlacements(p_Level, out var s_Standing) || s_Standing is null)
            return false;

        if (p_GameMode.Length > 0 && s_Standing.Count == 0 && s_Walk.LocalLights.Count == 0)
        {
            p_Writer.WriteLine($"{p_GameMode} adds nothing.");
            return true;
        }

        // Also what the level leaves out or hides at its start, for example ruins
        var s_WalkOfAll = p_GameMode.Length > 0 ? s_Walk : new LevelMeshConverter(p_Mounter, TextWriter.Null) { GameMode = p_GameMode, IncludesHidden = true };
        var s_Placements = s_Standing;
        if (p_GameMode.Length == 0 && !s_WalkOfAll.ExportLevelPlacements(p_Level, out s_Placements))
            return false;

        var s_Assets = PartitionRegistry.Partitions
            .Select(p_Partition => p_Partition.PrimaryInstance)
            .OfType<IMeshAsset>()
            .GroupBy(p_Asset => p_Asset.Name, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(p_Group => p_Group.Key, p_Group => p_Group.First(), StringComparer.OrdinalIgnoreCase);

        var s_Codec = EngineInterfaceRegistry.Create<IMeshSetCodec>(p_Mounter.GetEngineType());
        var s_Meshes = new List<SceneMesh>();
        var s_Hidden = new HashSet<int>();
        var s_Walls = new List<Wall>();
        var s_Models = new List<PlacedParts>();
        var s_BrokenParts = FindBrokenParts(s_Walk, s_Standing);

        foreach (var (s_Name, s_Transforms) in s_Placements!)
        {
            // The menu stands below the ground of each game mode
            if (s_Name.Contains("invisible", StringComparison.OrdinalIgnoreCase) || s_Name.Contains("ui_characterbackdrop", StringComparison.OrdinalIgnoreCase))
                continue;

            if (!p_Mounter.TryGetResource(s_Name, out var s_Resource))
            {
                p_Writer.WriteLine($"No mesh {s_Name} ({s_Transforms.Count} placements).");
                continue;
            }

            var s_Model = s_Codec.Decode(MeshSetPayload.Read(s_Resource.FirstVariant));
            s_Assets.TryGetValue(s_Name, out var s_Asset);

            var (s_Damaged, s_Breakable) = s_Walk.Parts.TryGetValue(s_Name, out var s_MeshParts) ? (s_MeshParts.Damaged, s_MeshParts.Breakable) : ([], []);
            var s_StandingPlaces = s_Standing.GetValueOrDefault(s_Name, []).DistinctBy(LevelTransform.Matrix).ToDictionary(LevelTransform.Matrix);

            // Copies of one mesh that look the same
            foreach (var s_Copies in s_Transforms.GroupBy(p_Transform => s_WalkOfAll.Variations.GetValueOrDefault((s_Name, p_Transform))))
            {
                Matrix4x4[] s_Places = [.. s_Copies.Select(LevelTransform.Matrix)];
                var s_Parts = ReadParts(s_Name, s_Model, s_Asset, s_Copies.Key, s_Places, p_Lod, s_Breakable.Count > 0 || s_Damaged.Count > 0);
                if (s_Parts.Count == 0)
                {
                    p_Writer.WriteLine($"No geometry in {s_Name}.");
                    continue;
                }

                foreach (var s_Mesh in s_Parts.Values)
                {
                    s_Mesh.Placements.AddRange(s_Copies.Select(Flat));
                    foreach (var (s_Material, s_Count) in s_Mesh.Materials.CountBy(p_Material => p_Material))
                    {
                        var s_Marks = string.Join(' ', m_Materials[s_Material].Name.Split(' ').Where(p_Part => p_Part.StartsWith('#')).Select(p_Part => p_Part.Split('=')[0]));
                        m_TrianglesByMarks[s_Marks] = m_TrianglesByMarks.GetValueOrDefault(s_Marks) + (long)s_Count * s_Mesh.Placements.Count;
                    }

                    Add(s_Meshes, s_Mesh);
                }

                for (var i = 0; i < s_Places.Length; ++i)
                {
                    var s_Placed = new PlacedParts(s_Name, s_Places[i], s_Parts, i);
                    s_Models.Add(s_Placed);
                    if (!s_StandingPlaces.TryGetValue(s_Places[i], out var s_Transform))
                    {
                        s_Hidden.UnionWith(s_Placed.Placements);
                        continue;
                    }

                    var s_BrokenNumbers = s_BrokenParts.GetValueOrDefault((s_Name, s_Transform)) ?? [];
                    var s_Broken = s_Breakable.Where(p_Part => s_BrokenNumbers.Contains(p_Part.Intact)).ToArray();
                    var s_HiddenParts = s_Damaged.Concat(s_Broken.Select(p_Part => p_Part.Intact)).Except(s_Broken.Select(p_Part => p_Part.Broken).OfType<int>()).ToHashSet();
                    s_Hidden.UnionWith(s_HiddenParts.Select(s_Placed.Find).OfType<int>());
                    s_Walls.AddRange(s_Breakable.Where(p_Part => !s_HiddenParts.Contains(p_Part.Intact)).Select(p_Part => FindWall(s_Placed, p_Part)).OfType<Wall>());
                }
            }
        }

        // Buildings that fall come last, the baker finds the walls in them
        s_Walls.AddRange(s_Walk.Falls.Select(p_Fall => FindFall(p_Fall.Model, p_Fall.Building, s_Models, s_Hidden)).OfType<Wall>());

        foreach (var (s_Name, s_Transform) in s_Walk.LeftOut)
            p_Writer.WriteLine(FormattableString.Invariant($"Left out: {s_Name} at {s_Transform.trans.x:F2} {s_Transform.trans.y:F2} {s_Transform.trans.z:F2}"));

        p_Writer.WriteLine($"{s_Walk.Predestructions.Count} places that are broken at the start.");
        foreach (var (s_Center, s_Radius) in s_Walk.Predestructions)
            p_Writer.WriteLine(FormattableString.Invariant($"Predestruction {s_Center.X:F2} {s_Center.Y:F2} {s_Center.Z:F2} {s_Radius:F2}"));

        // The baker takes the borders and the light of the scene that all game modes have
        var s_Borders = Vector4.Zero;
        var s_Brightness = 0.0f;
        var s_ToSun = Vector3.Zero;
        if (p_GameMode.Length == 0)
        {
            var s_Level = FindLevel(p_Level);
            var (s_Outdoor, s_Enlighten) = FindLight(s_Level);
            s_ToSun = FindRaisedSun(s_Outdoor);
            s_Brightness = FindBrightness(s_Outdoor, s_Enlighten, s_ToSun, s_Level.Instances.OfType<IDynamicEnlightenEntityData>().Any());

            var s_Terrain = ReadTerrain(p_Level, [.. s_Standing.Values.SelectMany(p_Transforms => p_Transforms)], s_Enlighten.TerrainColor);
            if (s_Terrain is not null)
                Add(s_Meshes, s_Terrain);

            s_Borders = FindBorders(p_Level, s_Terrain);
            p_Writer.WriteLine(FormattableString.Invariant($"Borders {s_Borders.X:F0} {s_Borders.Y:F0} to {s_Borders.Z:F0} {s_Borders.W:F0}, brightness {s_Brightness}, to the sun {s_ToSun.X:F4} {s_ToSun.Y:F4} {s_ToSun.Z:F4}."));
        }

        Write(p_Destination, s_Meshes, s_Walk.LocalLights, s_Borders, s_Brightness, s_ToSun, s_Hidden, s_Walls);

        var s_Triangles = s_Meshes.Sum(p_Mesh => (long)p_Mesh.Materials.Count);
        var s_PlacedTriangles = s_Meshes.Sum(p_Mesh => (long)p_Mesh.Materials.Count * p_Mesh.Placements.Count);
        p_Writer.WriteLine($"{Path.GetFileName(p_Destination)}: {s_Meshes.Count} meshes, {s_Meshes.Sum(p_Mesh => p_Mesh.Placements.Count)} placements, {s_Hidden.Count} of them hidden at the start, {s_Triangles} triangles, " +
                           $"{s_PlacedTriangles} placed triangles, {s_Walk.LocalLights.Count} lamps, {s_Walls.Count} walls that can break.");
        foreach (var (s_Data, s_Transform, s_Loop, _) in s_Walk.LocalLights)
        {
            if (s_Loop is { } s_Changes)
                p_Writer.WriteLine(FormattableString.Invariant($"Flickers: {s_Data.GetType().Name} at {s_Transform.trans.x:F2} {s_Transform.trans.y:F2} {s_Transform.trans.z:F2}, intensity {s_Data.Intensity}, mean {s_Changes.Mean:F3}, goes off: {s_Changes.GoesOff}, {s_Data.EnlightenColorMode}, in the indirect light: {s_Data.EnlightenEnable}"));
        }

        p_Writer.WriteLine($"{m_Materials.Count} materials.");
        foreach (var (s_Name, s_Surface) in m_WithoutColour.OrderByDescending(p_Pair => p_Pair.Value.Area))
            p_Writer.WriteLine(FormattableString.Invariant($"No colour for {s_Surface.Area:F1} square meters of {s_Name}: {s_Surface.Problem}"));
        foreach (var (s_Marks, s_Count) in m_TrianglesByMarks.OrderByDescending(p_Pair => p_Pair.Value))
            p_Writer.WriteLine($"Marks '{s_Marks}': {s_Count} placed triangles.");
        return true;
    }

    private static void Add(List<SceneMesh> p_Meshes, SceneMesh p_Mesh)
    {
        p_Mesh.First = p_Meshes.Count == 0 ? 0 : p_Meshes[^1].First + p_Meshes[^1].Placements.Count;
        p_Meshes.Add(p_Mesh);
    }

    /// <summary>A model in the level with the numbers of its parts among the placements of the scene.</summary>
    /// <param name="Copy">Its number among the placements of its meshes.</param>
    private sealed record PlacedParts(string Name, Matrix4x4 Place, SortedDictionary<int, SceneMesh> Parts, int Copy)
    {
        public IEnumerable<int> Placements => Parts.Values.Select(p_Mesh => p_Mesh.First + Copy);

        public int? Find(int p_Part) => Parts.TryGetValue(p_Part, out var s_Mesh) ? s_Mesh.First + Copy : null;
    }

    private static (Vector3 Middle, Vector3 Size) FindBox(SceneMesh p_Mesh)
    {
        var (s_Low, s_High) = (p_Mesh.Vertices.Aggregate(Vector3.Min), p_Mesh.Vertices.Aggregate(Vector3.Max));
        return ((s_Low + s_High) / 2.0f, s_High - s_Low);
    }

    /// <summary>The part as a wall for the baker, or null if it is too small to change the light of a room.</summary>
    private static Wall? FindWall(PlacedParts p_Model, LevelMeshConverter.BreakablePart p_Part)
    {
        const float c_SmallestArea = 1.0f;
        if (p_Model.Find(p_Part.Intact) is not { } s_Intact)
            return null;

        var (s_Middle, s_Size) = FindBox(p_Model.Parts[p_Part.Intact]);
        float[] s_Sides =
        [
            Vector3.TransformNormal(Vector3.UnitX, p_Model.Place).Length() * s_Size.X,
            Vector3.TransformNormal(Vector3.UnitY, p_Model.Place).Length() * s_Size.Y,
            Vector3.TransformNormal(Vector3.UnitZ, p_Model.Place).Length() * s_Size.Z,
        ];
        Array.Sort(s_Sides);
        if (s_Sides[1] * s_Sides[2] < c_SmallestArea)
            return null;

        int[] s_Shown = p_Part.Damaged is { } s_Damaged && p_Model.Find(s_Damaged) is { } s_Number ? [s_Number] : [];
        return new Wall(Vector3.Transform(s_Middle, p_Model.Place), [s_Intact], s_Shown, p_Model.Name, p_Model.Place.Translation, p_Part.Intact);
    }

    /// <summary>A building that falls: everything of it goes and its ruin comes. Null if nothing of it stands.</summary>
    private static Wall? FindFall(LevelMeshConverter.PlacedModel p_Model, LevelMeshConverter.PlacedModel[] p_Building, List<PlacedParts> p_Models, HashSet<int> p_Hidden)
    {
        const int c_WholeModel = 0xffff;
        const float c_RuinDistance = 1.0f;
        var s_Building = p_Building.Select(p_Placed => (p_Placed.Mesh, LevelTransform.Matrix(p_Placed.Place))).ToHashSet();
        var s_Place = LevelTransform.Matrix(p_Model.Place);
        int[] s_Gone = [.. p_Models.Where(p_Placed => s_Building.Contains((p_Placed.Name, p_Placed.Place))).SelectMany(p_Placed => p_Placed.Placements).Except(p_Hidden)];
        if (s_Gone.Length == 0)
            return null;

        int[] s_Ruins = [.. p_Models.Where(p_Placed => p_Placed.Name.Contains("ruin", StringComparison.OrdinalIgnoreCase) && !p_Placed.Name.StartsWith("animations", StringComparison.OrdinalIgnoreCase)
                                                      && Vector3.Distance(p_Placed.Place.Translation, s_Place.Translation) < c_RuinDistance).SelectMany(p_Placed => p_Placed.Placements)];
        var s_Falling = p_Models.First(p_Placed => p_Placed.Name == p_Model.Mesh && p_Placed.Place == s_Place);
        var s_Middle = s_Falling.Parts.Values.Aggregate(Vector3.Zero, (p_Sum, p_Mesh) => p_Sum + FindBox(p_Mesh).Middle) / s_Falling.Parts.Count;
        return new Wall(Vector3.Transform(s_Middle, s_Place), s_Gone, s_Ruins, p_Model.Mesh, s_Place.Translation, c_WholeModel);
    }

    /// <summary>The settings of the light that the level has, those with the highest priority.</summary>
    private static (IOutdoorLightComponentData Outdoor, IEnlightenComponentData Enlighten) FindLight(DatabasePartitionBase p_Level) =>
        p_Level.Instances.OfType<IVisualEnvironmentReferenceObjectData>().OrderByDescending(p_Reference => p_Reference.Priority)
            .Select(p_Reference => (p_Reference.Blueprint.Get() as IVisualEnvironmentBlueprint)?.Object.Get()).OfType<IVisualEnvironmentEntityData>()
            .Select(p_Entity => ((IGameEntityData)p_Entity).Components.Select(p_Component => p_Component.Get()).ToArray())
            .Select(p_Components => (p_Components.OfType<IOutdoorLightComponentData>().FirstOrDefault()!, p_Components.OfType<IEnlightenComponentData>().FirstOrDefault()!))
            .First(p_Light => p_Light is { Item1: not null, Item2: not null });

    /// <summary>The direction to the sun for its shadows and its bounced light. SunShadowHeightScale divides its height, so it stands higher there than in the sky.</summary>
    private static Vector3 FindRaisedSun(IOutdoorLightComponentData p_Outdoor)
    {
        const float c_SmallestScale = 0.0001f;
        var s_ToSun = Direction(p_Outdoor.SunRotationX, p_Outdoor.SunRotationY);
        return Vector3.Normalize(s_ToSun with { Y = s_ToSun.Y / MathF.Max(p_Outdoor.SunShadowHeightScale, c_SmallestScale) });
    }

    /// <summary>
    /// The brightness of the sky and half of the sun, because the light maps of a level hold only what surfaces give back of the sun.
    /// The table of a light grid has this number, and the present light is compared with it.
    /// </summary>
    /// <param name="p_HasSkyBox">If the level has light maps, which come with a sky of their own.</param>
    private static float FindBrightness(IOutdoorLightComponentData p_Outdoor, IEnlightenComponentData p_Enlighten, Vector3 p_ToRaisedSun, bool p_HasSkyBox)
    {
        const float c_BouncedSun = 0.5f;
        var s_ToSun = Direction(p_Outdoor.SunRotationX, p_Outdoor.SunRotationY);
        var s_Sun = Brightness(p_Outdoor.SunColor) * p_Enlighten.SunScale * MathF.Max(p_ToRaisedSun.Y, 0.0f);
        var s_Sky = p_HasSkyBox ? SkyBoxDirections().Average(p_Direction => SkyBoxBrightness(p_Enlighten, s_ToSun, p_Direction))
            : (Brightness(p_Outdoor.SkyColor) + Brightness(p_Outdoor.GroundColor)) / 2.0f;
        return MathF.PI * s_Sky + c_BouncedSun * s_Sun;
    }

    /// <summary>The directions of the sky that lights a level with light maps: four squares on each face of a cube.</summary>
    private static IEnumerable<Vector3> SkyBoxDirections() =>
        from i in Enumerable.Range(0, 24)
        let s_Large = i % 2 == 0 ? 0.816f : -0.816f
        let a = i / 2 % 2 == 0 ? 0.408f : -0.408f
        let b = i / 4 % 2 == 0 ? 0.408f : -0.408f
        select (i / 8) switch { 0 => new Vector3(s_Large, a, b), 1 => new Vector3(a, s_Large, b), _ => new Vector3(a, b, s_Large) };

    private static float SkyBoxBrightness(IEnlightenComponentData p_Sky, Vector3 p_ToSun, Vector3 p_Direction)
    {
        float Share(Vector3 p_ToLight, float p_Size) => 1.0f - System.Math.Clamp((1.0f - MathF.Max(0.0f, Vector3.Dot(p_ToLight, p_Direction))) / (p_Size / 2.0f), 0.0f, 1.0f);
        var s_Sun = Share(p_ToSun, p_Sky.SkyBoxSunLightColorSize);
        var s_Back = Share(Direction(p_Sky.SkyBoxBackLightRotationX, p_Sky.SkyBoxBackLightRotationY), p_Sky.SkyBoxBackLightColorSize);
        var s_Up = (p_Direction.Y + 1.0f) / 2.0f;
        return (Brightness(p_Sky.SkyBoxSkyColor) * s_Up + Brightness(p_Sky.SkyBoxGroundColor) * (1.0f - s_Up)) * MathF.Max(0.0f, 1.0f - s_Sun - s_Back)
               + Brightness(p_Sky.SkyBoxSunLightColor) * s_Sun + Brightness(p_Sky.SkyBoxBackLightColor) * s_Back;
    }

    private static Vector3 Direction(float p_Turn, float p_Height)
    {
        var (s_SinTurn, s_CosTurn) = MathF.SinCos(float.DegreesToRadians(p_Turn));
        var (s_SinHeight, s_CosHeight) = MathF.SinCos(float.DegreesToRadians(p_Height));
        return new Vector3(s_SinTurn * s_CosHeight, s_SinHeight, s_CosTurn * s_CosHeight);
    }

    private static float Brightness(IVec3 p_Colour) => p_Colour.x * 0.2126f + p_Colour.y * 0.7152f + p_Colour.z * 0.0722f;

    /// <summary>
    /// The lowest and the highest x and z of the area that gets indirect light: where soldiers spawn in any game mode, and around it
    /// as far as a player sees it well, but not over the end of the ground.
    /// </summary>
    private static Vector4 FindBorders(string p_Level, SceneMesh? p_Terrain)
    {
        const float c_LargestMargin = 450.0f;
        var s_Spawns = FindSpawns(p_Level).ToArray();
        if (s_Spawns.Length == 0)
            throw new InvalidOperationException($"{p_Level} has no spawn points to find its borders.");

        var (s_Low, s_High) = (s_Spawns.Aggregate(Vector3.Min), s_Spawns.Aggregate(Vector3.Max));

        // On a small map the ways between the spawns are short, and what stands farther away is only a backdrop
        var s_Margin = new Vector3(MathF.Min(MathF.Max(s_High.X - s_Low.X, s_High.Z - s_Low.Z), c_LargestMargin));
        (s_Low, s_High) = (s_Low - s_Margin, s_High + s_Margin);
        if (p_Terrain is not null)
        {
            s_Low = Vector3.Max(s_Low, p_Terrain.Vertices.Aggregate(Vector3.Min));
            s_High = Vector3.Min(s_High, p_Terrain.Vertices.Aggregate(Vector3.Max));
        }

        return new Vector4(s_Low.X, s_Low.Z, s_High.X, s_High.Z);
    }

    /// <summary>The spawns stand in the parts of the level, in a level of an author in prefabs there, such as a flag with its spawns.</summary>
    private static IEnumerable<Vector3> FindSpawns(string p_Level)
    {
        var s_Folder = p_Level[..(p_Level.LastIndexOf('/') + 1)];
        return PartitionRegistry.Partitions
            .Where(p_Partition => p_Partition.Name.StartsWith(s_Folder, StringComparison.OrdinalIgnoreCase) && p_Partition.PrimaryInstance is IWorldPartData or ISubWorldData)
            .SelectMany(p_Partition => FindSpawns(p_Partition.Instances, Matrix4x4.Identity));
    }

    private static IEnumerable<Vector3> FindSpawns(IEnumerable<object?> p_Objects, Matrix4x4 p_Place) => p_Objects.SelectMany(p_Object => p_Object switch
    {
        IAlternateSpawnEntityData s_Spawn => [(LevelTransform.Matrix(s_Spawn.Transform) * p_Place).Translation],
        IReferenceObjectData s_Reference when s_Reference.Blueprint.Get() is IPrefabBlueprint s_Prefab => FindSpawns(s_Prefab.Objects.Select(p_Child => p_Child.Get()), LevelTransform.Matrix(s_Reference.BlueprintTransform) * p_Place),
        _ => [],
    });

    /// <summary>For each placement of a mesh the parts that the server breaks when the level starts.</summary>
    private Dictionary<(string, ILinearTransform), int[]> FindBrokenParts(LevelMeshConverter p_Walk, Dictionary<string, List<ILinearTransform>> p_Placements)
    {
        var s_Broken = new Dictionary<(string, ILinearTransform), int[]>();
        var s_Nearby = new List<(Vector3 Center, float Radius)>();

        // Buildings first, because their parts break the static objects near them
        foreach (var (s_Name, s_Transforms) in p_Placements.OrderBy(p_Pair => p_Walk.Parts.GetValueOrDefault(p_Pair.Key)?.Breakable.Any(p_Part => p_Part.IsStatic)))
        {
            if (p_Walk.Parts.GetValueOrDefault(s_Name) is not { Breakable: { Count: > 0 } s_Parts, Physics: { } s_PhysicsName } s_MeshParts || ReadPhysics(s_PhysicsName) is not { } s_Physics)
                continue;

            (Vector3 Low, Vector3 High) Box(LevelMeshConverter.BreakablePart p_Part)
            {
                var s_Box = s_Physics.LocalAabbs[p_Part.Intact];
                return (s_Box.Min.AsVector3(), s_Box.Max.AsVector3());
            }

            var s_Connections = s_Parts.Any(p_Part => p_Part.IsFragile) ? ReadConnections(s_Physics) : [];
            foreach (var s_Transform in s_Transforms)
            {
                var s_ToWorld = s_Parts.ToDictionary(p_Part => p_Part, p_Part => LevelTransform.Matrix(p_Part.Place) * LevelTransform.Matrix(s_Transform));

                // A part breaks if the sphere touches the box of its physics
                var s_Hit = s_Parts.Where(p_Part =>
                {
                    if (!Matrix4x4.Invert(s_ToWorld[p_Part], out var s_ToPart))
                        return false;

                    var (s_Low, s_High) = Box(p_Part);
                    return p_Walk.Predestructions.Any(p_Sphere =>
                    {
                        var s_Nearest = Vector3.Clamp(Vector3.Transform(p_Sphere.Center, s_ToPart), s_Low, s_High);
                        return Vector3.Distance(Vector3.Transform(s_Nearest, s_ToWorld[p_Part]), p_Sphere.Center) <= p_Sphere.Radius;
                    });
                }).ToArray();

                // Fragile parts break with a connected part that is not fragile, and static objects with a part near them that breaks
                Vector3 Middle(LevelMeshConverter.BreakablePart p_Part)
                {
                    var (s_Low, s_High) = Box(p_Part);
                    return Vector3.Transform((s_Low + s_High) / 2, s_ToWorld[p_Part]);
                }

                var s_Connected = s_Parts.Where(p_Part => p_Part.IsFragile && s_Hit.Any(p_Hit => !p_Hit.IsFragile && s_Connections.Contains((p_Hit.Intact, p_Part.Intact))));
                var s_Near = s_Parts.Where(p_Part => p_Part.IsStatic && s_Nearby.Any(p_Sphere => Vector3.Distance(Middle(p_Part), p_Sphere.Center) <= p_Sphere.Radius));
                var s_All = s_Hit.Union(s_Connected).Union(s_Near).ToArray();

                foreach (var s_Part in s_All.Where(p_Part => p_Part.BreaksNearby))
                {
                    var (s_Low, s_High) = Box(s_Part);
                    s_Nearby.Add((Middle(s_Part), Vector3.Distance(s_Low, s_High) / 2));
                }

                var s_Numbers = s_All.Select(p_Part => p_Part.Intact).ToHashSet();
                if (s_Numbers.Count > 0)
                    BreakUnsupported(s_MeshParts.Linked, s_Numbers);

                s_Broken[(s_Name, s_Transform)] = s_Numbers.Order().ToArray();
            }
        }

        foreach (var (s_Source, s_Target) in p_Walk.BrokenWith)
        {
            if (s_Broken.TryGetValue((s_Source.Mesh, s_Source.Place), out var s_BrokenParts) && s_BrokenParts.Length == p_Walk.Parts[s_Source.Mesh].Breakable.Count && s_Broken.ContainsKey((s_Target.Mesh, s_Target.Place)))
                s_Broken[(s_Target.Mesh, s_Target.Place)] = p_Walk.Parts[s_Target.Mesh].Breakable.Select(p_Part => p_Part.Intact).Order().ToArray();
        }

        return s_Broken;
    }

    /// <summary>Adds the parts that fall because nothing holds them any more.</summary>
    private static void BreakUnsupported(List<LevelMeshConverter.LinkedPart> p_Parts, HashSet<int> p_Broken)
    {
        var s_Gone = p_Parts.Select(p_Part => p_Part.CanBreak && p_Broken.Contains(p_Part.Intact)).ToArray();
        bool Supports(int i) => p_Broken.Contains(p_Parts[i].Intact) ? p_Parts[i].SupportsWhenBroken : p_Parts[i].Supports;
        for (var i = 0; i < p_Parts.Count; ++i)
            s_Gone[i] |= p_Parts[i].IsSupported && !Supports(i);

        int s_Before;
        do
        {
            s_Before = s_Gone.Count(p_IsGone => p_IsGone);

            var s_Next = new Queue<int>(Enumerable.Range(0, p_Parts.Count).Where(i => s_Gone[i]));
            while (s_Next.TryDequeue(out var s_Part))
            {
                foreach (var s_Neighbour in p_Parts[s_Part].Neighbours.Where(i => !s_Gone[i] && p_Parts[i].IsFragile))
                {
                    s_Gone[s_Neighbour] = true;
                    s_Next.Enqueue(s_Neighbour);
                }
            }

            var s_Held = p_Parts.Select((p_Part, i) => p_Part.IsSupported && !s_Gone[i]).ToArray();
            s_Next = new Queue<int>(Enumerable.Range(0, p_Parts.Count).Where(i => s_Held[i]));
            while (s_Next.TryDequeue(out var s_Part))
            {
                foreach (var s_Neighbour in p_Parts[s_Part].Neighbours.Where(i => !s_Gone[i] && !s_Held[i]))
                {
                    s_Held[s_Neighbour] = true;
                    if (Supports(s_Neighbour))
                        s_Next.Enqueue(s_Neighbour);
                }
            }

            for (var i = 0; i < p_Parts.Count; ++i)
                s_Gone[i] |= !s_Held[i] && p_Parts[i].CanBreak;
        } while (s_Gone.Count(p_IsGone => p_IsGone) > s_Before);

        for (var i = 0; i < p_Parts.Count; ++i)
        {
            if (s_Gone[i] && p_Parts[i].CanBreak)
                p_Broken.Add(p_Parts[i].Intact);
        }
    }

    private HavokPhysicsData? ReadPhysics(string p_Name)
    {
        if (p_Mounter.TryGetResource(p_Name, out var s_Resource))
            return new HavokPhysicsData(s_Resource.FirstVariant.GetReader());

        p_Writer.WriteLine($"No physics {p_Name}.");
        return null;
    }

    /// <summary>The pairs of connected parts, each in both directions.</summary>
    private static HashSet<(int, int)> ReadConnections(HavokPhysicsData p_Physics)
    {
        var s_Root = HkPackfile.Read(p_Physics.HavokInstance32);
        return s_Root.NamedVariants.Select(p_Variant => p_Variant.Variant).OfType<HkMemoryResourceContainer>()
            .SelectMany(p_Container => p_Container.ResourceHandles).Select(p_Handle => p_Handle.Variant).OfType<HkdBreakableBody>()
            .SelectMany(p_Body => p_Body.BreakableShape?.ObjectProperties ?? []).Where(p_Property => p_Property.Key == BreakableBuilder.ConnectionList)
            .SelectMany(p_Property => ((HkdBreakableShapeConnectionList)p_Property.Object!).Connections)
            .Select(p_Connection => ((int)p_Connection.A!.UserData, (int)p_Connection.B!.UserData))
            .SelectMany(p_Pair => new[] { p_Pair, (p_Pair.Item2, p_Pair.Item1) }).ToHashSet();
    }

    private void ReadShaders(string p_Level)
    {
        // A level has a database for itself, but some of its materials are only in those of other bundles
        var s_Resources = p_Mounter.GetResources().Where(p_Resource => p_Resource.Value.FirstVariant.GetResourceType() == ResourceType.IShaderDatabase)
            .OrderByDescending(p_Resource => p_Resource.Key.Equals($"{p_Level}/shaderdb", StringComparison.OrdinalIgnoreCase)).ThenBy(p_Resource => p_Resource.Key, StringComparer.Ordinal);
        foreach (var (_, s_Resource) in s_Resources)
            foreach (var s_Database in new ShaderDatabaseContainer(s_Resource.FirstVariant.GetReader()).Databases.Values)
                foreach (var s_Shader in s_Database.ShaderInfos)
                    m_Shaders.TryAdd(s_Shader.Key, s_Shader);

        p_Writer.WriteLine($"{m_Shaders.Count} shaders.");
    }

    private void ReadVariations()
    {
        foreach (var s_Entry in PartitionRegistry.Partitions.Select(p_P => p_P.PrimaryInstance).OfType<IMeshVariationDatabase>().SelectMany(p_Database => (IList<ICtrRef<IMeshVariationDatabaseEntry>>)p_Database.Entries.Value!).Select(p_Entry => p_Entry.Get()))
        {
            if (s_Entry?.Mesh.Get() is { } s_Mesh)
                m_Variations.TryAdd((s_Mesh, s_Entry.VariationAssetNameHash), s_Entry);
        }

        p_Writer.WriteLine($"{m_Variations.Count} meshes and variations with textures.");
    }

    /// <summary>The shader of a part of a mesh and what the variation, the level and the material give to it.</summary>
    private MaterialValues? FindMaterial(IMeshAsset? p_Asset, uint p_Variation, MeshSubsetData p_Subset)
    {
        var s_Slot = (int)p_Subset.MaterialIndex;
        if (p_Asset is null || s_Slot >= p_Asset.Materials.Count || p_Asset.Materials[s_Slot].Get() is not { } s_Material)
            return null;

        var s_Entry = m_Variations.GetValueOrDefault((p_Asset, p_Variation)) ?? m_Variations.GetValueOrDefault((p_Asset, 0u));
        var s_InLevel = s_Entry is not null && s_Slot < s_Entry.Materials.Count ? s_Entry.Materials[s_Slot] : null;
        var s_Own = s_Material.Shader;
        var s_Varied = s_InLevel?.MaterialVariation.Get()?.Shader;
        return new MaterialValues((s_Varied?.Shader.Get() ?? s_Own.Shader.Get() ?? s_Material.ShaderInstance.Get()?.Shader.Get())?.Name,
            [.. s_InLevel?.TextureParameters ?? [], .. s_Varied?.TextureParameters ?? [], .. s_Own.TextureParameters],
            [.. s_Varied?.VectorParameters ?? [], .. s_Own.VectorParameters],
            [.. s_Varied?.BoolParameters ?? [], .. s_Own.BoolParameters]);
    }

    /// <summary>The mesh, or one for each part of a model that can break.</summary>
    private SortedDictionary<int, SceneMesh> ReadParts(string p_Name, MeshSetModel p_Model, IMeshAsset? p_Asset, uint p_Variation, Matrix4x4[] p_Places, int p_Lod, bool p_CanBreak)
    {
        var s_Parts = new SortedDictionary<int, SceneMesh>();
        var s_Index = System.Math.Min(p_Lod, p_Model.Lods.Count - 1);
        if (MeshExporter.Lod(p_Model, p_Mounter, s_Index) is not { } s_Lod)
            return s_Parts;

        var s_Numbers = new Dictionary<(int Part, int Subset, uint Vertex), int>();
        var s_Categories = p_Model.Lods[s_Index].CategorySubsetIndices;

        // The shadow pass draws its own copy of the triangles
        var s_Shadows = s_Categories[3].SelectMany(p_Subset => Triangles(s_Lod.Subsets[p_Subset])).ToHashSet();

        foreach (var s_SubsetIndex in s_Categories[0])
        {
            var s_Subset = s_Lod.Subsets[s_SubsetIndex];
            if (s_Subset.Primitive != MeshPrimitive.TriangleList)
                continue;

            var s_Positions = s_Subset.Positions;
            var s_Name = $"{p_Name} {s_Subset.MaterialName}";
            var s_Values = FindMaterial(p_Asset, p_Variation, s_Subset);
            var s_Shader = FindShader(s_Values);
            var s_Surface = s_Shader is null ? null : m_Colours.Find(s_Shader, s_Values!, s_Subset, p_Places);
            if (s_Surface is null)
            {
                var s_Area = s_Positions.Length == 0 ? 0.0f : Triangles(s_Subset).Sum(p_T => Vector3.Cross(p_T.Item2 - p_T.Item1, p_T.Item3 - p_T.Item1).Length() / 2.0f) * p_Places.Length;
                m_WithoutColour[s_Name] = (m_WithoutColour.GetValueOrDefault(s_Name).Area + s_Area, s_Shader is null ? $"no shader {s_Values?.Shader}" : m_Colours.Problem);
                s_Name = $"default {s_Name}";
            }

            s_Name += FindMarks(s_Shader, s_Surface?.OpenShare ?? 0.0f);
            var s_NameWithoutShadow = s_Name + " #noshadow";
            var s_Triangles = Triangles(s_Subset);

            for (var i = 0; i < s_Triangles.Length; ++i)
            {
                // The first bone of a vertex is the part that it belongs to
                var s_Part = p_CanBreak && s_Subset.BoneIndices is { } s_Bones ? s_Bones[s_Subset.Indices[i * 3] * 4] : 0;
                if (!s_Parts.TryGetValue(s_Part, out var s_Mesh))
                    s_Parts.Add(s_Part, s_Mesh = new SceneMesh(p_CanBreak ? $"{p_Name}#{s_Part}" : p_Name, (int)(p_Asset?.EnlightenType ?? 0), [], [], [], []));

                foreach (var s_Vertex in s_Subset.Indices.AsSpan(i * 3, 3))
                {
                    if (!s_Numbers.TryGetValue((s_Part, s_SubsetIndex, s_Vertex), out var s_Number))
                    {
                        s_Numbers.Add((s_Part, s_SubsetIndex, s_Vertex), s_Number = s_Mesh.Vertices.Count);
                        s_Mesh.Vertices.Add(s_Positions[s_Vertex]);
                    }

                    s_Mesh.Indices.Add(s_Number);
                }

                s_Mesh.Materials.Add(MaterialIndex(s_Shadows.Contains(s_Triangles[i]) ? s_Name : s_NameWithoutShadow, s_Surface?.Colours[i] ?? new Vector3(c_DefaultAlbedo)));
            }
        }

        return s_Parts;
    }

    private static (Vector3, Vector3, Vector3)[] Triangles(MeshSubsetData p_Subset)
    {
        var s_Positions = p_Subset.Positions;
        return p_Subset.Indices.Chunk(3).Where(p_Corners => p_Corners.Length == 3)
            .Select(p_Corners => (s_Positions[p_Corners[0]], s_Positions[p_Corners[1]], s_Positions[p_Corners[2]])).ToArray();
    }

    private SurfaceShaderInfo? FindShader(MaterialValues? p_Values) =>
        p_Values?.Shader is { } s_Name ? m_Shaders.GetValueOrDefault(RimeLib.Frostbite.Utils.HashQuickLowerCase(s_Name)) : null;

    /// <summary>What the baker needs to know of how the game draws a material. It reads the marks from the name of the material.</summary>
    private static string FindMarks(SurfaceShaderInfo? p_Shader, float p_OpenShare)
    {
        if (p_Shader is null)
            return "";

        var s_Marks = p_Shader.Solutions.Any(p_Solution => (p_Solution.Flags & 1) != 0) ? " #doublesided" : "";
        if (p_Shader.SurfaceShaderType is SurfaceShaderType.SurfaceShaderType_OpaqueAlphaTest or SurfaceShaderType.SurfaceShaderType_OpaqueAlphaTestSimple)
            s_Marks += FormattableString.Invariant($" #open={p_OpenShare:F2}");
        return s_Marks;
    }

    private int MaterialIndex(string p_Name, Vector3 p_Albedo)
    {
        // Steps that nobody sees keep the list short
        const float c_Steps = 64.0f;
        var s_Root = Vector3.SquareRoot(p_Albedo) * c_Steps;
        s_Root = new Vector3(MathF.Round(s_Root.X), MathF.Round(s_Root.Y), MathF.Round(s_Root.Z)) / c_Steps;
        var s_Material = (p_Name, s_Root * s_Root);
        if (!m_MaterialIndices.TryGetValue(s_Material, out var s_Index))
        {
            m_MaterialIndices.Add(s_Material, s_Index = m_Materials.Count);
            m_Materials.Add(s_Material);
        }

        return s_Index;
    }

    private SceneMesh? ReadTerrain(string p_Level, ILinearTransform[] p_Objects, IVec3 p_Colour)
    {
        TerrainHeightmap s_Map;
        try
        {
            var s_State = LevelTerrain.Load(p_Mounter, new TerrainRequest { Level = p_Level });
            s_Map = TerrainHeightmap.FromSurface(LevelTerrain.ReadSurface(p_Mounter, s_State), s_State.Name, null, 1.0);
        }
        catch (Exception s_Error)
        {
            p_Writer.WriteLine($"No ground: {s_Error.Message}");
            return null;
        }

        var s_Mesh = new SceneMesh("terrain", 2, [], [], [], [[1, 0, 0, 0, 1, 0, 0, 0, 1, 0, 0, 0]]);
        var s_Material = MaterialIndex("terrain", LevelTransform.Vector(p_Colour));

        // Flat ground needs few triangles. The gap at the side of a finer square is not higher than the error.
        const int c_LargestSquare = 64;
        const float c_LargestError = 0.03f;

        // The ground around the area with the objects only stands in the way of the light
        const float c_LargestErrorOutside = 0.5f;
        const float c_Margin = 64.0f;
        float[] Middle(IEnumerable<float> p_Values) => p_Values.Order().Skip(p_Objects.Length / 50).SkipLast(p_Objects.Length / 50).ToArray();
        var (s_ObjectsX, s_ObjectsZ) = (Middle(p_Objects.Select(p_Object => p_Object.trans.x)), Middle(p_Objects.Select(p_Object => p_Object.trans.z)));
        var s_Numbers = new Dictionary<int, int>();

        float Height(int p_X, int p_Z) => s_Map.Samples[p_Z * s_Map.Width + p_X] * s_Map.HeightScale;

        int Vertex(int p_X, int p_Z)
        {
            var s_Place = p_Z * s_Map.Width + p_X;
            if (!s_Numbers.TryGetValue(s_Place, out var s_Number))
            {
                s_Numbers.Add(s_Place, s_Number = s_Mesh.Vertices.Count);
                s_Mesh.Vertices.Add(new Vector3((float)(s_Map.MinX + p_X * s_Map.Spacing), Height(p_X, p_Z), (float)(s_Map.MinZ + p_Z * s_Map.Spacing)));
            }

            return s_Number;
        }

        bool IsFlat(int p_X, int p_Z, int p_Size)
        {
            var (a, b, c, d) = (Height(p_X, p_Z), Height(p_X + p_Size, p_Z), Height(p_X, p_Z + p_Size), Height(p_X + p_Size, p_Z + p_Size));
            var (s_WorldX, s_WorldZ) = (s_Map.MinX + p_X * s_Map.Spacing, s_Map.MinZ + p_Z * s_Map.Spacing);
            var s_IsInside = s_WorldX > s_ObjectsX[0] - c_Margin && s_WorldX < s_ObjectsX[^1] + c_Margin && s_WorldZ > s_ObjectsZ[0] - c_Margin && s_WorldZ < s_ObjectsZ[^1] + c_Margin;
            for (var z = 0; z <= p_Size; ++z)
            {
                for (var x = 0; x <= p_Size; ++x)
                {
                    var (u, v) = ((float)x / p_Size, (float)z / p_Size);
                    var s_Height = u + v <= 1.0f ? a + (b - a) * u + (c - a) * v : d + (c - d) * (1.0f - u) + (b - d) * (1.0f - v);
                    if (MathF.Abs(s_Height - Height(p_X + x, p_Z + z)) > (s_IsInside ? c_LargestError : c_LargestErrorOutside))
                        return false;
                }
            }

            return true;
        }

        void AddSquare(int p_X, int p_Z, int p_Size)
        {
            if (p_X + 1 >= s_Map.Width || p_Z + 1 >= s_Map.Height)
                return;

            if (p_Size > 1 && (p_X + p_Size >= s_Map.Width || p_Z + p_Size >= s_Map.Height || !IsFlat(p_X, p_Z, p_Size)))
            {
                var s_Half = p_Size / 2;
                AddSquare(p_X, p_Z, s_Half);
                AddSquare(p_X + s_Half, p_Z, s_Half);
                AddSquare(p_X, p_Z + s_Half, s_Half);
                AddSquare(p_X + s_Half, p_Z + s_Half, s_Half);
                return;
            }

            var (a, b, c, d) = (Vertex(p_X, p_Z), Vertex(p_X + p_Size, p_Z), Vertex(p_X, p_Z + p_Size), Vertex(p_X + p_Size, p_Z + p_Size));
            s_Mesh.Indices.AddRange([a, c, b, b, c, d]);
            s_Mesh.Materials.AddRange([s_Material, s_Material]);
        }

        for (var z = 0; z < s_Map.Height; z += c_LargestSquare)
            for (var x = 0; x < s_Map.Width; x += c_LargestSquare)
                AddSquare(x, z, c_LargestSquare);

        p_Writer.WriteLine($"Ground {s_Map.Width} x {s_Map.Height}, {s_Map.Spacing} m, from {s_Map.MinX} {s_Map.MinZ}, scale {s_Map.HeightScale}. {s_Map.Resampled} {s_Mesh.Materials.Count} triangles, fine from {s_ObjectsX[0]:F0} {s_ObjectsZ[0]:F0} to {s_ObjectsX[^1]:F0} {s_ObjectsZ[^1]:F0}.");
        return s_Mesh;
    }

    private void Write(string p_Destination, List<SceneMesh> p_Meshes, List<LevelMeshConverter.PlacedLamp> p_Lamps, Vector4 p_Borders, float p_Brightness, Vector3 p_ToSun, HashSet<int> p_Hidden, List<Wall> p_Walls)
    {
        using var s_Out = new BinaryWriter(File.Create(p_Destination));

        s_Out.Write(m_Materials.Count);
        foreach (var (s_Name, s_Albedo) in m_Materials)
        {
            s_Out.Write(s_Name);
            Write(s_Out, s_Albedo);
        }

        s_Out.Write(p_Meshes.Count);
        foreach (var s_Mesh in p_Meshes)
        {
            s_Out.Write(s_Mesh.Name);
            s_Out.Write(s_Mesh.EnlightenType);

            s_Out.Write(s_Mesh.Vertices.Count);
            foreach (var s_Vertex in s_Mesh.Vertices)
                Write(s_Out, s_Vertex);

            s_Out.Write(s_Mesh.Materials.Count);
            foreach (var s_Index in s_Mesh.Indices)
                s_Out.Write(s_Index);
            foreach (var s_Material in s_Mesh.Materials)
                s_Out.Write(s_Material);

            s_Out.Write(s_Mesh.Placements.Count);
            foreach (var s_Value in s_Mesh.Placements.SelectMany(p_Placement => p_Placement))
                s_Out.Write(s_Value);
        }

        s_Out.Write(p_Lamps.Count);
        foreach (var (s_Data, s_Transform, s_Loop, s_Holder) in p_Lamps)
        {
            var s_Colour = LevelTransform.Vector(s_Data.Color) * (s_Loop?.Mean ?? s_Data.Intensity);
            var s_Scale = LevelTransform.Vector(s_Data.EnlightenColorScale);
            var s_Spot = s_Data as ISpotLightEntityData;

            s_Out.Write((byte)(FindMarks(s_Data, s_Loop) | (s_Holder is null ? LampMarks.None : LampMarks.CanBreak)));
            Write(s_Out, s_Data.EnlightenColorMode == EnlightenColorMode.EnlightenColorMode_Multiply ? s_Scale * s_Colour : s_Scale);
            Write(s_Out, LevelTransform.Vector(s_Transform.trans));
            Write(s_Out, LevelTransform.Vector(s_Transform.forward));
            s_Out.Write(s_Data.Radius);
            s_Out.Write(s_Spot?.ConeInnerAngle ?? 0.0f);
            s_Out.Write(s_Spot?.ConeOuterAngle ?? 0.0f);

            if (s_Holder is not null)
            {
                s_Out.Write(s_Holder.Mesh);
                Write(s_Out, LevelTransform.Vector(s_Holder.Place));
                s_Out.Write(s_Holder.Part);
            }
        }

        s_Out.Write(p_Borders.X);
        s_Out.Write(p_Borders.Y);
        s_Out.Write(p_Borders.Z);
        s_Out.Write(p_Borders.W);
        s_Out.Write(p_Brightness);
        Write(s_Out, p_ToSun);

        Write(s_Out, p_Hidden.Order().ToArray());
        s_Out.Write(p_Walls.Count);
        foreach (var s_Wall in p_Walls)
        {
            Write(s_Out, s_Wall.Position);
            Write(s_Out, s_Wall.Gone);
            Write(s_Out, s_Wall.Shown);
            s_Out.Write(s_Wall.Mesh);
            Write(s_Out, s_Wall.Place);
            s_Out.Write(s_Wall.Part);
        }
    }

    private static void Write(BinaryWriter p_Out, int[] p_Numbers)
    {
        p_Out.Write(p_Numbers.Length);
        foreach (var s_Number in p_Numbers)
            p_Out.Write(s_Number);
    }

    private static LampMarks FindMarks(ILocalLightEntityData p_Lamp, LevelMeshConverter.LampLoop? p_Loop)
    {
        if (!p_Lamp.EnlightenEnable)
            return LampMarks.None;

        var s_Marks = LampMarks.IsInIndirectLight;
        if (p_Loop is { } s_Loop)
            s_Marks |= s_Loop.GoesOff ? LampMarks.Flickers | LampMarks.GoesOff : LampMarks.Flickers;
        return s_Marks;
    }

    private static void Write(BinaryWriter p_Out, Vector3 p_Value)
    {
        p_Out.Write(p_Value.X);
        p_Out.Write(p_Value.Y);
        p_Out.Write(p_Value.Z);
    }

    internal static float[] Flat(ILinearTransform p_Transform) =>
    [
        p_Transform.right.x, p_Transform.right.y, p_Transform.right.z,
        p_Transform.up.x, p_Transform.up.y, p_Transform.up.z,
        p_Transform.forward.x, p_Transform.forward.y, p_Transform.forward.z,
        p_Transform.trans.x, p_Transform.trans.y, p_Transform.trans.z,
    ];
}
