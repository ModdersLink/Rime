using System.Numerics;
using fb;
using RimeLib.Content.Building;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Havok;
using RimeLib.Havok.Authoring;
using RimeLib.Havok.Frostbite2_0.Packfile;
using RimeLib.Math;
using RimeLib.Mesh.Authoring;
using RimeLib.Mesh.Frostbite2_0;
using RimeLib.Mesh.Sets;
using RimeLib.Serialization;
using RimeLib.Serialization.Frostbite2_0;
using RimeLib.Serialization.Frostbite2_0.Ebx;
using RimeLib.Texture.Images;
using RimeLib.Toolkit.Authoring;
using RimeLib.Toolkit.Building;
using ResourceType = RimeLib.Content.Frostbite.ResourceType;

namespace RimeLib.Toolkit.Frostbite2_0.Authoring;

/// <summary>
/// The models of another engine's level as static models of Battlefield 3, drawn with surfaces that the game has. They have
/// compiled shaders for the vertices that <see cref="MeshBuilder"/> writes.
/// </summary>
public class LevelImport : ILevelImport
{
    /// <summary>Its colour is twice the product of two textures at the same place.</summary>
    const string c_Opaque = "architecture/shaders/facadepreset1uv";

    /// <summary>The same with the first texture at the second coordinates of the vertices.</summary>
    const string c_Covered = "architecture/shaders/facadepreset2uvs";

    /// <summary>Cuts out what has an alpha of less than a half.</summary>
    const string c_AlphaTested = "objects/shaders/proppreset_alphatest";

    /// <summary>The same seen from both sides.</summary>
    const string c_TwoSided = "objects/vegetation/shaders/vegetationalphapreset";

    /// <summary>The specular texel of what is cut out.</summary>
    const float c_Specular = 0.1f;

    /// <summary>Glass that takes nothing from the material.</summary>
    const string c_Glass = "objects/shaders/proppreset_glass";

    /// <summary>Metres and pixels of a side of the picture for the map, as most levels of the game have it.</summary>
    const int c_MapSize = 2048;

    /// <summary>The vehicle for each kind of the other game: that of the team whose base is next to it. The first kind that the name starts with counts.</summary>
    static readonly (string Kind, string Team1, string Team2)[] s_Vehicles =
    [
        ("quadbike", "vehicles/growleritv/growleritv", "vehicles/vdv_buggy/vdv_buggy"),
        ("cobra", "vehicles/humveearmored/humveearmored", "vehicles/gaz-3937_vodnik/gaz-3937_vodnik"),
        ("humvee", "vehicles/humveearmored/humveearmored", "vehicles/humveearmored/humveearmored"),
        ("vodnik", "vehicles/gaz-3937_vodnik/gaz-3937_vodnik", "vehicles/gaz-3937_vodnik/gaz-3937_vodnik"),
        ("m1a2", "vehicles/m1a2/m1abrams", "vehicles/m1a2/m1abrams"),
        ("t90", "vehicles/t90/t90", "vehicles/t90/t90"),
        ("m3a3", "vehicles/lav25/lav25", "vehicles/lav25/lav25"),
        ("aa-bmd", "vehicles/9k22_tunguska_m/9k22_tunguska_m", "vehicles/9k22_tunguska_m/9k22_tunguska_m"),
        ("bmdaa", "vehicles/9k22_tunguska_m/9k22_tunguska_m", "vehicles/9k22_tunguska_m/9k22_tunguska_m"),
        ("bmd", "vehicles/bmp2/bmp2", "vehicles/bmp2/bmp2"),
        ("bmp", "vehicles/bmp2/bmp2", "vehicles/bmp2/bmp2"),
        ("ah60", "vehicles/venom/venom", "vehicles/venom/venom"),
        ("uh60", "vehicles/venom/venom", "vehicles/venom/venom"),
        ("ah64", "vehicles/ah1z/ah1z", "vehicles/ah1z/ah1z"),
        ("mi28", "vehicles/mi28/mi28", "vehicles/mi28/mi28"),
        ("mi24", "vehicles/mi28/mi28", "vehicles/mi28/mi28"),
        ("hind", "vehicles/mi28/mi28", "vehicles/mi28/mi28"),
        ("ka", "vehicles/ka-60_kasatka/ka-60_kasatka", "vehicles/ka-60_kasatka/ka-60_kasatka"),
        ("pbl", "vehicles/rhib/rhib", "vehicles/rhib/rhib"),
        ("pwc", "vehicles/rhib/rhib", "vehicles/rhib/rhib"),
        ("ru_at_kornet", "vehicles/kornet/kornet", "vehicles/kornet/kornet"),
        ("us_at_tow", "vehicles/tow2/tow2", "vehicles/tow2/tow2"),
        ("tow2", "vehicles/tow2/tow2", "vehicles/tow2/tow2"),
        ("vads", "vehicles/centurion_c-ram/centurion_c-ram", "vehicles/centurion_c-ram/centurion_c-ram"),
        ("zu23", "vehicles/pantsir/pantsir-s1", "vehicles/pantsir/pantsir-s1"),
        ("huey", "vehicles/venom/venom", "vehicles/venom/venom"),
        ("pbr", "vehicles/rhib/rhib", "vehicles/rhib/rhib"),
        ("m48", "vehicles/m1a2/m1abrams", "vehicles/t90/t90"),
        ("t-54", "vehicles/t90/t90", "vehicles/t90/t90"),
        ("gaz69", "vehicles/gaz-3937_vodnik/gaz-3937_vodnik", "vehicles/gaz-3937_vodnik/gaz-3937_vodnik"),
        ("minitruck", "vehicles/growleritv/growleritv", "vehicles/vdv_buggy/vdv_buggy"),
        ("m151", "vehicles/growleritv/growleritv", "vehicles/vdv_buggy/vdv_buggy"),
    ];

    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite2_0];

    /// <summary>
    /// How much of its specular texel a cut out surface needs to be as shiny as in its source. The shader of the game mirrors a
    /// fifth of that texel seen from right above and all of it seen from the side, or where a normal faces away from the camera
    /// as those of leaves do: 0.305 of it over all angles. All of it makes dark leaves white with a low sun behind them.
    /// </summary>
    internal static float SpecularScale(float? p_Shine)
    {
        const float c_Mean = 0.305f;
        return p_Shine is { } s_Shine ? System.Math.Clamp(s_Shine / (c_Mean * c_Specular), 0, 1) : 1;
    }

    public IReadOnlyList<LevelPlacement> Write(IEngineMounter p_Mounter, ImportedLevel p_Level, string p_Folder, BundleBuilder p_Bundle, TextWriter p_Log, WorkProgress p_Progress)
    {
        var s_Writer = new Models(p_Mounter, p_Level, p_Folder + "/Models", p_Bundle);
        var s_Blueprints = p_Level.Models.Select((p_Model, i) =>
        {
            p_Progress.Report((double)i / p_Level.Models.Count, $"Converting model {i + 1} of {p_Level.Models.Count}");
            return s_Writer.Add(p_Model);
        }).ToList();
        s_Writer.Finish(p_Folder);

        var s_Placements = p_Level.Placements.Select(p_Placement => new LevelPlacement
        {
            Id = p_Placement.Id,
            Blueprint = s_Blueprints[p_Placement.Model],
            Transform = Rows(p_Placement.Transform),
        }).ToList();
        p_Log.WriteLine($"Wrote {s_Blueprints.Count} models with {s_Writer.Lods} LODs, {s_Writer.MeshBytes / 1e6:0.0} MB of vertices and indices, " +
                        $"{s_Writer.Textures} textures, {s_Writer.TextureBytes / 1e6:0.0} MB, and {s_Writer.Collisions} collisions, {s_Writer.CollisionBytes / 1e6:0.0} MB. " +
                        $"{s_Writer.Breakable} of them break, in {s_Writer.BreakableParts} parts. " +
                        $"{s_Placements.Count} are placed.");

        foreach (var s_Vehicle in p_Level.Vehicles)
        {
            var s_At = s_Vehicle.Transform.Translation;
            var s_Kind = s_Vehicles.FirstOrDefault(p_V => s_Vehicle.Kind.StartsWith(p_V.Kind, StringComparison.Ordinal));
            if (s_Kind.Kind == null || !LevelModeSetup.IsInside(p_Level.Setup.Area, s_At.X, s_At.Z))
            {
                p_Log.WriteLine($"Left out the vehicle {s_Vehicle.Kind} at {s_At:0}");
                continue;
            }

            var s_Bases = p_Level.Setup.Bases;
            var s_Team = s_Vehicle.Team ?? (s_Bases.Length == 0 ? 0 : Enumerable.Range(0, s_Bases.Length)
                .MinBy(i => Vector2.Distance(new Vector2((float)s_Bases[i].At[0], (float)s_Bases[i].At[1]), new Vector2(s_At.X, s_At.Z))));
            var s_Name = s_Team == 0 ? s_Kind.Team1 : s_Kind.Team2;
            var (s_Partition, s_Instance) = s_Writer.Reference(s_Name);
            p_Log.WriteLine($"{s_Name} takes the place of {s_Vehicle.Kind} at {s_At:0}");
            s_Placements.Add(new LevelPlacement
            {
                Id = s_Vehicle.Id,
                Blueprint = new LevelBlueprint { Partition = s_Partition.ToString(), Instance = s_Instance.ToString(), Type = nameof(VehicleBlueprint) },
                Transform = Rows(s_Vehicle.Transform),
                RespawnTime = s_Vehicle.RespawnTime,
            });
        }

        s_Placements.AddRange(Ambience.Place(p_Level, p_Folder, p_Bundle, s_Writer.Reference, p_Log));
        return s_Placements;
    }

    public LevelGround Ground(IEngineMounter p_Mounter, ImportedLevel p_Level, string p_Folder, BundleBuilder p_Bundle, TextWriter p_Log) =>
        new GroundImport(p_Mounter, p_Level, p_Folder, p_Bundle, p_Log).Write();

    public LevelGround Water(IEngineMounter p_Mounter, ImportedWater p_Water, string p_Folder, BundleBuilder p_Bundle, TextWriter p_Log) =>
        new GroundImport(p_Mounter, null, p_Folder, p_Bundle, p_Log).Watered(p_Water);

    public void Light(ImportedEnvironment p_Source, DatabasePartitionBase p_Environment, string p_Folder, BundleBuilder p_Bundle, TextWriter p_Log) =>
        LevelLight.Apply(p_Source, p_Environment, p_Folder, p_Bundle, p_Log);

    public void Map(ImportedLevel p_Source, DatabasePartitionBase p_Level, string p_Folder, BundleBuilder p_Bundle)
    {
        var s_Texture = AssetPartitions.NamedTexture(p_Folder.ToLowerInvariant(), p_Folder + "/Minimap/Satellite", new TextureImage
        {
            Kind = TextureKind.Texture2D,
            Format = TexturePixelFormat.L8,
            Group = "UI",
            Width = c_MapSize,
            Height = c_MapSize,
            Data = TacticalMap.Draw(p_Source, c_MapSize, c_MapSize),
        });
        p_Bundle.WithPartition(s_Texture.Partition).WithResource(s_Texture.Resource).WithChunk(s_Texture.Chunk);

        var s_Map = p_Level.Instances.OfType<UILevelDescriptionComponent>().Single().MinimapData;
        s_Map.DetailTexture = new CtrRef<TextureAsset>(s_Texture.Summary.Partition, s_Texture.Summary.Instance);
        s_Map.WorldCenter = new Vec2();
        s_Map.WorldSize = c_MapSize;
        s_Map.WorldRotation = 0;

        if (p_Source.MaxVehicleHeight is { } s_Highest)
            ((LevelData)p_Level.PrimaryInstance).MaxVehicleHeight = s_Highest;
    }

    internal static double[] Rows(Matrix4x4 p_M) => [p_M.M11, p_M.M12, p_M.M13, p_M.M21, p_M.M22, p_M.M23, p_M.M31, p_M.M32, p_M.M33, p_M.M41, p_M.M42, p_M.M43];

    /// <summary>Writes models into a bundle. They share their textures.</summary>
    sealed class Models(IEngineMounter p_Mounter, ImportedLevel p_Level, string p_Folder, BundleBuilder p_Bundle)
    {
        readonly MeshSetCodec m_MeshCodec = new();
        readonly HavokObjectModel m_Havok = new();
        readonly Surfaces m_Surfaces = new(p_Mounter);
        readonly Dictionary<string, (GUID, GUID)> m_References = new();
        readonly Dictionary<string, CtrRef<TextureBaseAsset>> m_Textures = new();
        readonly MeshVariationDatabase m_Variations = new();
        readonly List<(GUID Id, MeshVariationDatabaseEntry Entry)> m_Entries = [];

        public int Lods { get; private set; }
        public int Textures { get; private set; }
        public int Collisions { get; private set; }
        public int Breakable { get; private set; }
        public int BreakableParts { get; private set; }
        public long MeshBytes { get; private set; }
        public long TextureBytes { get; private set; }
        public long CollisionBytes { get; private set; }

        /// <summary>A partition of the game and its first instance.</summary>
        public (GUID Partition, GUID Instance) Reference(string p_Name)
        {
            if (m_References.TryGetValue(p_Name, out var s_Known))
                return s_Known;

            if (!p_Mounter.TryGetPartition(p_Name, out var s_Object))
                throw new BuildException(BuildError.DependencyMissing, $"The game has no partition '{p_Name}'.");

            using var s_Reader = new EbxReader();
            var s_Partition = s_Reader.ParsePartition(p_Name, s_Object.FirstVariant);
            return m_References[p_Name] = (s_Partition.PartitionGuid, s_Partition.PrimaryInstanceGuid);
        }

        public LevelBlueprint Add(ImportedModel p_Model)
        {
            var s_Name = $"{p_Folder}/{p_Model.Name}";
            var s_Asset = new AssetDocument(s_Name.ToLowerInvariant(), s_Name, [], [], null, [], [], [], null);
            Mesh(s_Asset, p_Model);

            var s_Blueprint = AssetPartitions.Blueprint(s_Asset, Physics(s_Asset, p_Model), null);
            if (p_Model.Destruction != null)
            {
                Authoring.BreakableParts.Apply(s_Blueprint, s_Asset, p_Model, Bounds(p_Model), Reference);
                Breakable++;
                BreakableParts += p_Model.Destruction.Parts.Count(p_P => p_P.States.Count > 1);
            }

            p_Bundle.WithPartition(AssetPartitions.Encode(s_Blueprint));
            return new LevelBlueprint
            {
                Partition = s_Blueprint.PartitionGuid.ToString(), Instance = s_Blueprint.PrimaryInstanceGuid.ToString(), Type = nameof(ObjectBlueprint)
            };
        }

        /// <summary>Writes the database that binds the textures to the materials of the meshes.</summary>
        public void Finish(string p_Owner)
        {
            m_Variations.Name = p_Folder.ToLowerInvariant() + "/meshvariationdb_win32";
            var s_Partition = AssetPartitions.Partition(p_Owner, "models/variations", m_Variations);
            foreach (var (s_Id, s_Entry) in m_Entries)
            {
                s_Partition.InstanceMap.Add(s_Id, s_Entry);
                m_Variations.Entries.Add(new CtrRef<MeshVariationDatabaseEntry>(s_Partition.PartitionGuid, s_Id));
            }

            p_Bundle.WithPartition(AssetPartitions.Encode(s_Partition));
        }

        void Mesh(AssetDocument p_Asset, ImportedModel p_Model)
        {
            var s_Set = Lodded(p_Asset.MeshName, p_Model);
            var s_Payload = m_MeshCodec.Encode(s_Set);
            var s_Name = p_Asset.MeshName.ToLowerInvariant();
            p_Bundle.WithResource(new ResourceData(s_Name, ResourceType.MeshSet, s_Payload.Data, s_Payload.Meta));
            Lods += s_Set.Lods.Count;
            MeshBytes += s_Set.EmbeddedData.Length;

            var s_Partition = new DatabasePartition { Name = s_Name, PartitionGuid = AssetIds.For(p_Asset.Id, "mesh"), PrimaryInstanceGuid = AssetIds.For(p_Asset.Id, "rigid") };
            var (s_LodGroup, s_LodGroupRoot) = Reference(AssetPartitions.c_PropLodGroup);
            MeshAsset s_Mesh = p_Model.Destruction == null ? new RigidMeshAsset() : new CompositeMeshAsset();
            s_Mesh.Name = p_Asset.MeshName;
            s_Mesh.NameHash = RimeLib.Frostbite.Utils.HashQuickLowerCase(p_Asset.MeshName);
            s_Mesh.LodGroup = new(s_LodGroup, s_LodGroupRoot);
            s_Mesh.LodScale = 1;
            s_Mesh.CullScale = 1;
            s_Partition.InstanceMap.Add(s_Partition.PrimaryInstanceGuid, s_Mesh);

            var s_Entry = new MeshVariationDatabaseEntry { Mesh = new(s_Partition.PartitionGuid, s_Partition.PrimaryInstanceGuid) };
            for (var i = 0; i < p_Model.Materials.Count; i++)
            {
                var s_Id = (GUID)AssetIds.For(p_Asset.Id, $"material/{i}");
                var s_Material = new MeshMaterial();
                var (s_Surface, s_Values, s_Textures) = Surface(p_Model.Materials[i]);
                var (s_SurfacePartition, s_SurfaceRoot) = Reference(s_Surface);
                s_Material.Shader.Shader = new(s_SurfacePartition, s_SurfaceRoot);
                s_Material.Shader.VectorParameters.AddRange(s_Values);
                s_Material.Shader.TextureParameters.AddRange(Parameters(s_Textures));
                s_Partition.InstanceMap.Add(s_Id, s_Material);
                s_Mesh.Materials.Add(new CtrRef<MeshMaterial>(s_Partition.PartitionGuid, s_Id));

                var s_Row = new MeshVariationDatabaseMaterial { Material = new(s_Partition.PartitionGuid, s_Id) };
                s_Row.TextureParameters.AddRange(Parameters(s_Textures));
                s_Entry.Materials.Add(s_Row);
            }

            m_Entries.Add((AssetIds.For(p_Asset.Id, "variations/entry"), s_Entry));
            p_Bundle.WithPartition(AssetPartitions.Encode(s_Partition));
        }

        static IEnumerable<TextureShaderParameter> Parameters((string Name, CtrRef<TextureBaseAsset> Texture)[] p_Textures) =>
            p_Textures.Select(p_T => new TextureShaderParameter { ParameterName = p_T.Name, Value = p_T.Texture });

        /// <summary>The mesh with all its LODs, whose data is one after another in the resource.</summary>
        MeshSetModel Lodded(string p_Name, ImportedModel p_Model)
        {
            const int c_Alignment = 16;
            var s_Slots = p_Model.Materials.Select(p_M => p_M.Name).ToArray();
            var s_Glass = p_Model.Materials.Index().Where(p_M => p_M.Item.IsGlass).Select(p_M => p_M.Index).ToHashSet();
            var s_Covered = p_Model.Materials.Index().Where(p_M => p_M.Item.Cover != null).Select(p_M => p_M.Index).ToHashSet();
            var s_Whole = p_Model.Materials.Index().Where(p_M => Surface(p_M.Item).Surface is c_Opaque or c_Covered).Select(p_M => p_M.Index).ToHashSet();
            var s_Lods = new List<MeshLodModel>();
            var s_Data = new MemoryStream();
            MeshSetModel? s_First = null;
            foreach (var s_Subsets in p_Model.Lods.Take(m_MeshCodec.MaxLodCount))
            {
                // A composite mesh numbers its parts, so there is one for each piece.
                var s_Parts = p_Model.Destruction == null
                    ? s_Subsets.Select((p_S, i) => Part($"{i}", [p_S])).ToList()
                    : p_Model.Pieces.Select((p_Piece, i) => Part(p_Piece.Name, s_Subsets.Where(p_S => p_S.Piece == i).ToList())).ToList();
                var s_Built = MeshBuilder.Build(new MeshInput(p_Name, s_Parts, s_Slots, p_Model.Destruction == null ? MeshKind.Rigid : MeshKind.Composite, TransparentSlots: s_Glass, CoverSlots: s_Covered, DepthSlots: s_Whole), m_MeshCodec);
                s_First ??= s_Built;
                var s_LodName = $"{p_Name}_lod{s_Lods.Count}";
                s_Lods.Add(s_Built.Lods[0] with
                {
                    Name = s_LodName,
                    ShortName = s_LodName[(s_LodName.LastIndexOf('/') + 1)..],
                    NameHash = RimeLib.Frostbite.Utils.HashQuickLowerCase(s_LodName),
                    ShaderDebugName = "Mesh:" + s_LodName,
                    AuxVertexIndexDataOffset = (uint)s_Data.Length,
                });
                s_Data.Write(s_Built.EmbeddedData);
                s_Data.Write(new byte[(c_Alignment - s_Data.Length % c_Alignment) % c_Alignment]);
            }

            return s_First! with { Lods = s_Lods, EmbeddedData = s_Data.ToArray() };
        }

        static MeshPart Part(string p_Name, IReadOnlyList<ImportedSubset> p_Subsets)
        {
            var s_Indices = new List<int>();
            var s_First = 0;
            foreach (var s_Subset in p_Subsets)
            {
                s_Indices.AddRange(s_Subset.Indices.Select(p_I => p_I + s_First));
                s_First += s_Subset.Positions.Length;
            }

            return new MeshPart(p_Name, Floats(p_Subsets.SelectMany(p_S => p_S.Positions).ToArray()), Floats(p_Subsets.SelectMany(p_S => p_S.Normals.Select(Facing)).ToArray()),
                Floats(p_Subsets.SelectMany(p_S => p_S.TexCoords).ToArray()), s_Indices.ToArray(), p_Subsets.SelectMany(p_S => Enumerable.Repeat(p_S.Material, p_S.Indices.Length / 3)).ToArray())
            {
                CoverUv = p_Subsets.Any(p_S => p_S.Cover != null) ? Floats(p_Subsets.SelectMany(p_S => p_S.Cover ?? p_S.TexCoords).ToArray()) : null,
            };
        }

        /// <summary>The box around each piece as it is seen, or as it is collided with if that is all it is.</summary>
        static List<(Vector3 Min, Vector3 Max)> Bounds(ImportedModel p_Model)
        {
            var s_Seen = p_Model.Lods[0].ToLookup(p_S => p_S.Piece);
            var s_Solid = p_Model.Collision.ToLookup(p_S => (int)p_S.UserData);
            return p_Model.Pieces.Select((_, i) =>
            {
                var s_Points = s_Seen[i].SelectMany(p_S => p_S.Positions).ToList();
                return s_Points.Count > 0 ? (s_Points.Aggregate(Vector3.Min), s_Points.Aggregate(Vector3.Max)) : s_Solid[i].Any() ? Bounds(s_Solid[i].ToList()) : default;
            }).ToList();
        }

        /// <summary>A few vertices of thin triangles have no normal.</summary>
        static Vector3 Facing(Vector3 p_Normal) => p_Normal.LengthSquared() > 1e-8f ? p_Normal : Vector3.UnitY;

        static float[] Floats<T>(T[] p_Vectors) where T : unmanaged => System.Runtime.InteropServices.MemoryMarshal.Cast<T, float>(p_Vectors).ToArray();

        PhysicsSummary? Physics(AssetDocument p_Asset, ImportedModel p_Model)
        {
            if (p_Model.Collision.Count == 0)
                return null;

            var s_Collision = p_Model.Collision.Select(Solid).Where(p_S => p_S.Kind != "mesh" || p_S.Indices.Count > 0).ToList();
            if (s_Collision.Count == 0)
                return null;

            // How a part breaks is a matter of the piece, how it sounds one of the shape.
            var s_Breaks = (p_Model.Destruction?.Parts.Where(p_P => p_P.States.Count > 1).SelectMany(p_P => p_P.States.Select(p_S => p_S.Piece)).OfType<int>() ?? []).ToHashSet();
            var s_Words = new List<uint>();
            byte Material(SurfaceKind p_Surface, int p_Piece)
            {
                var s_Own = p_Model.Pieces[p_Piece].Surface;
                var s_Word = m_Surfaces.Material(p_Surface == SurfaceKind.Unknown ? s_Own : p_Surface, s_Breaks.Contains(p_Piece) ? s_Own : null);
                if (!s_Words.Contains(s_Word))
                    s_Words.Add(s_Word);
                return checked((byte)s_Words.IndexOf(s_Word));
            }

            foreach (var s_Shape in s_Collision)
                s_Shape.Material = Material((SurfaceKind)s_Shape.Material, (int)s_Shape.UserData);
            var s_Shapes = s_Collision.ToLookup(p_S => (int)p_S.UserData);
            var s_Parts = p_Model.Pieces.Select((p_Piece, i) =>
            {
                var (s_Min, s_Max) = s_Shapes[i].Any() ? Bounds(s_Shapes[i].ToList()) : default;
                // The part has the material of most of its solids, as only triangles have their own.
                var s_Own = s_Shapes[i].GroupBy(p_S => p_S.Material).OrderByDescending(p_G => p_G.Count()).Select(p_G => (byte?)p_G.Key).FirstOrDefault();
                return (s_Min, s_Max, s_Own ?? Material(p_Piece.Surface, i));
            }).ToList();
            var s_Data = m_Havok.Write(s_Collision, s_Parts, s_Words);
            var (s_Count, s_Leaves) = (Count(s_Collision), Count(m_Havok.Leaves(s_Data)));
            if (s_Count != s_Leaves)
                throw new BuildException(BuildError.ReadbackFailed, $"The collision of {p_Asset.Name} has {s_Count} but reads back with {s_Leaves}.");

            var s_Name = m_Havok.ResourceName(p_Asset.Name);
            p_Bundle.WithResource(new ResourceData(s_Name.ToLowerInvariant(), ResourceType.HavokPhysicsData, s_Data, m_Havok.Meta(s_Data)));
            Collisions++;
            CollisionBytes += s_Data.Length;
            return new PhysicsSummary(s_Name, nameof(ResourceType.HavokPhysicsData), p_Model.Pieces.Count, 1, [], null);
        }

        static (int Solids, int Triangles) Count(IReadOnlyList<hkpCollisionShape> p_Shapes) =>
            (p_Shapes.Count(p_S => p_S.Kind != "mesh"), p_Shapes.Where(p_S => p_S.Kind == "mesh").Sum(p_S => p_S.Indices.Count / 3));

        /// <summary>A copy of the shape without the triangles that have no area. The engine does not number them.</summary>
        static hkpCollisionShape Solid(hkpCollisionShape p_Shape)
        {
            var s_Copy = p_Shape.Copy();
            if (p_Shape.Kind != "mesh")
                return s_Copy;

            Vector3 Point(int p_Index) => p_Shape.Placement.Apply(p_Shape.Vertices[p_Index]);
            s_Copy.Indices = p_Shape.Indices.Chunk(3).Where(p_T => !Collider.IsDegenerate(Point(p_T[0]), Point(p_T[1]), Point(p_T[2]))).SelectMany(p_T => p_T).ToList();
            return s_Copy;
        }

        static (Vector3 Min, Vector3 Max) Bounds(IReadOnlyList<hkpCollisionShape> p_Shapes)
        {
            var (s_Min, s_Max) = (new Vector3(float.MaxValue), new Vector3(float.MinValue));
            foreach (var s_Shape in p_Shapes)
            {
                IEnumerable<Vector3> s_Points = s_Shape.Kind switch
                {
                    "box" => from x in new[] { -1, 1 } from y in new[] { -1, 1 } from z in new[] { -1, 1 } select s_Shape.HalfExtents * new Vector3(x, y, z),
                    "cylinder" or "capsule" => [s_Shape.VertexA, s_Shape.VertexB],
                    "sphere" => [Vector3.Zero],
                    _ => s_Shape.Vertices,
                };
                var s_Radius = new Vector3(System.Math.Max(s_Shape.Radius, s_Shape.CylinderRadius));
                foreach (var s_Point in s_Points.Select(s_Shape.Placement.Apply))
                    (s_Min, s_Max) = (Vector3.Min(s_Min, s_Point - s_Radius), Vector3.Max(s_Max, s_Point + s_Radius));
            }

            return (s_Min, s_Max);
        }

        (string Surface, VectorShaderParameter[] Values, (string, CtrRef<TextureBaseAsset>)[] Textures) Surface(ImportedMaterial p_Material)
        {
            VectorShaderParameter Value(string p_Name, float p_Value) => new()
            {
                ParameterName = p_Name, ParameterType = ShaderParameterType.ShaderParameterType_Scalar, Value = new Vec4 { x = p_Value }
            };

            if (p_Material.IsGlass)
                return (c_Glass, [], []);
            if (p_Material is { IsAlphaTested: true, IsTwoSided: true })
                return (c_TwoSided, [Value("SpecularMultiplier", 0.05f)], [("Diffuse", Imported(p_Material.Diffuse!, true))]);

            var s_Normal = p_Material.Normal is { } s_Name ? Imported(s_Name, false) : Solid(new Vector3(0.5f, 0.5f, 1), false);
            if (p_Material.IsAlphaTested)
                return (c_AlphaTested, [Value("SpecularScale", SpecularScale(p_Material.Shine))], [("Diffuse", Imported(p_Material.Diffuse!, true)), ("Specular", Solid(new Vector3(c_Specular), true)), ("Normal", s_Normal)]);

            if (p_Material.Cover is { } s_Cover)
            {
                // The numbers make it as shiny as the other one is.
                return (c_Covered, [Value("TileValue", 1), Value("SpecularMultiplier", 0.1f), Value("SpecularPower", 1), Value("Smoothness2", 3.5f)],
                    [
                        ("MainDiffuse", Imported(s_Cover, true)), ("TileDiffuse", p_Material.Diffuse is { } s_Fine ? Imported(s_Fine, true) : Solid(new Vector3(0.5f), true)),
                        ("TileNormal", s_Normal)
                    ]);
            }

            return (c_Opaque,
                [
                    new VectorShaderParameter { ParameterName = "TileValue", ParameterType = ShaderParameterType.ShaderParameterType_Vec2, Value = new Vec4 { x = 1, y = 1 } },
                    Value("SpecularMultiplier", 0.1f)
                ],
                [
                    ("MainDiffuse", Solid(Vector3.Clamp(p_Material.Tint / 2, Vector3.Zero, Vector3.One), true)),
                    ("TileDiffuse", p_Material.Diffuse is { } s_Diffuse ? Imported(s_Diffuse, true) : Solid(Vector3.One, true)), ("TileNormal", s_Normal)
                ]);
        }

        CtrRef<TextureBaseAsset> Imported(string p_Name, bool p_IsColor)
        {
            var s_Key = $"{p_Name.ToLowerInvariant()}/{p_IsColor}";
            if (m_Textures.TryGetValue(s_Key, out var s_Known))
                return s_Known;

            var s_Image = p_Level.Texture(p_Name).Copy();
            s_Image.Options = TextureOptions.NoSkipMip | (p_IsColor ? TextureOptions.SrgbGamma : TextureOptions.None);
            return m_Textures[s_Key] = Add(s_Image);
        }

        /// <summary>A small texture of one colour, which is linear when it is read as a colour.</summary>
        CtrRef<TextureBaseAsset> Solid(Vector3 p_Color, bool p_IsColor)
        {
            byte Channel(float p_Value) => (byte)System.Math.Round(255 * (!p_IsColor ? p_Value : p_Value <= 0.0031308f ? p_Value * 12.92f : 1.055f * (float)StableMath.Pow(p_Value, 1 / 2.4f) - 0.055f));
            var (r, g, b) = (Channel(p_Color.X), Channel(p_Color.Y), Channel(p_Color.Z));
            var s_Key = $"{r},{g},{b}/{p_IsColor}";
            if (m_Textures.TryGetValue(s_Key, out var s_Known))
                return s_Known;

            const int c_Size = 4;
            var s_Image = new TextureImage
            {
                Kind = TextureKind.Texture2D,
                Format = TexturePixelFormat.Argb8888,
                Options = TextureOptions.NoSkipMip | (p_IsColor ? TextureOptions.SrgbGamma : TextureOptions.None),
                Width = c_Size,
                Height = c_Size,
                Data = Enumerable.Repeat(new byte[] { r, g, b, 255 }, c_Size * c_Size).SelectMany(p_T => p_T).ToArray(),
            };
            ImageImport.GenerateMips(s_Image);
            return m_Textures[s_Key] = Add(s_Image);
        }

        CtrRef<TextureBaseAsset> Add(TextureImage p_Image)
        {
            var s_Texture = AssetPartitions.Texture(p_Folder.ToLowerInvariant(), p_Folder.ToLowerInvariant(), p_Image);
            // Two textures of the source can have the same texels.
            if (!p_Bundle.GetPartitions().ContainsKey(s_Texture.Partition.Name))
            {
                p_Bundle.WithPartition(s_Texture.Partition).WithResource(s_Texture.Resource).WithChunk(s_Texture.Chunk);
                Textures++;
                TextureBytes += s_Texture.Chunk.Data.Length;
            }

            return new(s_Texture.Summary.Partition, s_Texture.Summary.Instance);
        }
    }
}
