using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Serialization;
using RimeLib.Serialization.Conversion;
using RimeLib.Terrain.Resources;

namespace RimeLib.Cmd
{
    /// <summary>
    /// Works out how a level is ported from the two games: the bundles it is made of, the game mode, what its loading
    /// screen shows and plays, and what its effects throw. What the source has no counterpart of is the template level's.
    /// </summary>
    internal sealed class LevelPortReader
    {
        private readonly IEngineMounter m_Source;
        private readonly IEngineMounter m_Target;
        private readonly IPartitionConverter m_SourceReader;
        private readonly IPartitionConverter m_TargetReader;

        public LevelPortReader(IEngineMounter p_Source, IPartitionConverter p_SourceReader, IEngineMounter p_Target, IPartitionConverter p_TargetReader)
        {
            (m_Source, m_SourceReader, m_Target, m_TargetReader) = (p_Source, p_SourceReader, p_Target, p_TargetReader);
        }

        /// <summary>Throws <see cref="InvalidDataException"/> when a level or the game mode is not there.</summary>
        public LevelPort Read(string p_Source, string p_Template, string p_Mode, TextWriter p_Log)
        {
            var s_Port = new LevelPort { Source = p_Source.ToLowerInvariant(), Template = p_Template.ToLowerInvariant() };
            var s_Folder = Folder(s_Port.Source);
            var s_Level = Source(s_Port.Source);
            var s_Template = Target(s_Port.Template);

            // The source keeps its levels in a folder per kind (Levels/MP/), the target does not.
            var s_Path = PrimaryName(s_Level).Split('/');
            s_Port.Target = string.Join("/", s_Path.Length > 3 ? s_Path.Where((_, i) => i != 1) : s_Path);
            ReadTemplate(s_Port, s_Template);

            // Its content, but not what only the consoles load.
            foreach (var s_World in WorldReferences(s_Level).Where(p_W => Field(p_W, "IsWin32SubLevel") is not false))
                s_Port.Bundles.Add(new LevelPort.BundlePort { Name = Last((string)Field(s_World, "BundleName")!) });

            ReadMode(s_Port, s_Level, p_Mode);
            ReadTerrain(s_Port, s_Folder);
            if (Description(s_Level) is { } s_Ours && Description(s_Template) is { } s_Theirs)
            {
                ReadLoadingMusic(s_Port, s_Folder, s_Ours, s_Theirs);
                ReadLoadingPicture(s_Port, p_Mode, s_Ours, s_Theirs);
            }

            ReadContent(s_Port, s_Folder);
            p_Log.WriteLine($"{s_Port.Target}: {string.Join(", ", s_Port.Bundles.Select(p_B => p_B.Name))}; {string.Join(", ", s_Port.Modes.Select(p_M => p_M.Name))}; "
                + $"terrain {s_Port.Terrain?.Name ?? "none"}; {s_Port.Roots.Count} mesh(es) its effects throw; "
                + $"loading music {s_Port.LoadingMusic?.Convert ?? "of the template"}, picture {s_Port.LoadingPicture?.Convert ?? "of the template"}.");
            return s_Port;
        }

        /// <summary>What the port takes from the template as it is: the game's assets it names, its weapons' shaders and its bundles for the UI and settings.</summary>
        private void ReadTemplate(LevelPort p_Port, DatabasePartitionBase p_Template)
        {
            var s_Data = p_Template.PrimaryInstance;
            string? Named(string p_Field) => Field(s_Data, p_Field) is CtrRefBase s_Ref ? Name(m_Target, s_Ref) : null;
            if (Field(s_Data, "AnimatedSkeletonDatabase") is CtrRefBase s_Skeletons && !s_Skeletons.IsNull())
                p_Port.SkeletonDatabase = s_Skeletons.InstanceId.ToString();
            p_Port.SoundStates = Named("SoundStates");
            p_Port.VoiceOverSystem = Named("VoiceOverSystem");
            p_Port.Animations = Items(s_Data, "AntProjectAssets").OfType<CtrRefBase>().Select(p_R => Name(m_Target, p_R)).FirstOrDefault(p_N => p_N != null);

            // A shader variation database that is not the level's is that of a weapon.
            p_Port.WeaponShaders = HeldByTemplate(p_Port)
                .Where(p_N => Last(p_N) == "meshvariationdb_win32" && !p_N.StartsWith(p_Port.Template, StringComparison.Ordinal))
                .Select(p_N => p_N[..(p_N.IndexOf('/') + 1)]).Distinct().Order(StringComparer.Ordinal).ToList();

            var s_Own = $"win32/{p_Port.Template}_";
            p_Port.Clone = m_Target.GetAvailableBundles().Where(p_B => p_B.StartsWith(s_Own, StringComparison.OrdinalIgnoreCase))
                .Select(p_B => p_B[s_Own.Length..].ToLowerInvariant()).Distinct().Order(StringComparer.Ordinal).ToList();
        }

        /// <summary>The partitions of the template's main bundle, in lower case.</summary>
        private HashSet<string> HeldByTemplate(LevelPort p_Port) =>
            m_Target.GetPartitionsInBundle("win32/" + p_Port.Template).Select(p_N => p_N.ToLowerInvariant()).ToHashSet();

        /// <summary>What walking the bundles' content shows: what of it is the game's, the meshes effects throw and the picture of the map.</summary>
        private void ReadContent(LevelPort p_Port, string p_Folder)
        {
            var s_Left = new SortedSet<string>(StringComparer.Ordinal);
            Dictionary<string, AssetReferenceScanner.References> From(string p_Root, List<string> p_Skip) =>
                Reached([p_Root, p_Root + "/meshvariationdb_win32"], p_Skip.Append(p_Port.Source + "/enlighten").ToList(), p_Folder, s_Left);

            var s_Main = From(p_Port.Source, []);
            var s_Reached = p_Port.Bundles.SelectMany(p_B => From(p_Folder + p_B.Name.ToLowerInvariant(), p_B.Skip).Values)
                .Concat(p_Port.Modes.SelectMany(p_M => From(p_Folder + p_M.Layer, []).Values))
                .Concat(s_Main.Values).ToList();

            var (s_ByEmitters, s_Others) = Thrown(s_Reached, p_N => m_Source.TryGetPartition(p_N, out _)
                && Source(p_N).PrimaryInstance.GetType().Name.EndsWith("MeshAsset", StringComparison.Ordinal));
            // They have to be in the main bundle, as the emitter system is.
            p_Port.Roots = s_ByEmitters.Where(p_N => !s_Main.ContainsKey(p_N)).ToList();
            p_Port.Thrown = s_ByEmitters.Concat(s_Others).Where(p_N => !s_Left.Contains(p_N)).Order(StringComparer.Ordinal).ToList();

            // The whole map; patches show a floor or what an event changes.
            p_Port.Minimap = s_Reached.SelectMany(p_R => p_R.Parsed!.Instances).Where(p_I => p_I.GetType().Name == "Minimap2DEntityData" && Field(p_I, "IsPatch") is false)
                .Select(p_I => Field(p_I, "Minimap2DTextureAsset") is CtrRefBase s_Ref ? Name(m_Source, s_Ref) : null).FirstOrDefault(p_N => p_N != null);

            // What the template level holds of the game's by the same name, what is converted refers to.
            p_Port.Skip = s_Left.ToList();
            p_Port.TargetRoots = s_Left.Where(HeldByTemplate(p_Port).Contains).ToList();
        }

        /// <summary>
        /// The meshes effects throw, in lower case: those emitters name, and those nothing but a shader variation database
        /// does. The second is a guess: an effect of a weapon or of another level throws most of them, but the variations of
        /// something else that is not in the level look the same.
        /// </summary>
        private static (List<string> ByEmitters, List<string> Others) Thrown(IEnumerable<AssetReferenceScanner.References> p_Reached, Func<string, bool> p_IsMesh)
        {
            var s_ByEmitters = new HashSet<string>();
            var s_ByVariations = new HashSet<string>();
            var s_ByObjects = new HashSet<string>();
            foreach (var s_References in p_Reached)
            {
                var s_Type = s_References.Parsed!.PrimaryInstance.GetType().Name;
                var s_Named = s_Type == "MeshVariationDatabase" ? s_ByVariations : s_Type.Contains("Emitter", StringComparison.Ordinal) ? s_ByEmitters : s_ByObjects;
                s_Named.UnionWith(s_References.Partitions.Select(p_N => p_N.ToLowerInvariant()).Where(p_N => !p_N.Equals(s_References.Parsed.Name, StringComparison.OrdinalIgnoreCase)));
            }

            List<string> Meshes(IEnumerable<string> p_Names) => p_Names.Where(p_IsMesh).Order(StringComparer.Ordinal).ToList();
            return (Meshes(s_ByEmitters), Meshes(s_ByVariations.Except(s_ByObjects).Except(s_ByEmitters)));
        }

        /// <summary>
        /// The mode, named as the template names it: the source's sub-world that holds the sub-worlds of the modes played
        /// on the same ground, this one among them, links it the objects of one of its layers.
        /// </summary>
        private void ReadMode(LevelPort p_Port, DatabasePartitionBase p_Level, string p_Mode)
        {
            var s_Folder = Folder(p_Port.Source);
            var s_Queue = new Queue<string>(SubWorlds(p_Level));
            var s_Seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            while (s_Queue.TryDequeue(out var s_Name))
            {
                if (!s_Seen.Add(s_Name) || !m_Source.TryGetPartition(s_Name.ToLowerInvariant(), out _))
                    continue;

                var s_World = Source(s_Name.ToLowerInvariant());
                var s_Modes = SubWorlds(s_World).ToList();
                if (s_Modes.Find(p_M => Last(p_M).TrimEnd('0').Equals(p_Mode, StringComparison.OrdinalIgnoreCase)) is not { } s_Found)
                {
                    s_Modes.ForEach(s_Queue.Enqueue);
                    continue;
                }

                var s_Mode = s_World.Instances.First(p_I => Field(p_I, "BundleName") as string == s_Found);
                var s_Layer = Items(s_World.PrimaryInstance, "LinkConnections")
                    .Where(p_L => Field(p_L, "Source") is CtrRefBase s_Ref && s_Ref.InstanceId.Equals(s_Mode.InstanceId))
                    .Select(p_L => Name(m_Source, (CtrRefBase)Field(p_L, "Target")!)).OfType<string>()
                    .GroupBy(p_N => p_N).MaxBy(p_G => p_G.Count())?.Key
                    ?? throw new InvalidDataException($"'{s_Name}' links nothing to '{s_Found}'.");

                var s_Setup = m_Target.TryGetPartition(Folder(p_Port.Template) + p_Mode.ToLowerInvariant(), out _) ? Setup(p_Port.Template, p_Mode) : null;
                if (s_Setup == null)
                    throw new InvalidDataException($"'{p_Port.Template}' has no {p_Mode} to build it from.");

                // The modes' own sub-worlds are not converted, nor their logic; the layer goes into the mode's bundle.
                var s_Logic = s_World.Instances.Where(p_I => p_I.GetType().Name == "WorldPartReferenceObjectData")
                    .Select(p_I => Field(p_I, "Blueprint") is CtrRefBase s_Ref ? Name(m_Source, s_Ref) : null).OfType<string>()
                    .Where(p_N => p_N.EndsWith("_schematic", StringComparison.Ordinal));
                p_Port.Bundles.Add(new LevelPort.BundlePort
                {
                    Name = Last(PrimaryName(s_World)),
                    IncludedLike = p_Mode,
                    Skip = s_Modes.Select(p_M => p_M.ToLowerInvariant()).Append(s_Layer).Concat(s_Logic).ToList(),
                });
                p_Port.Modes.Add(new LevelPort.ModePort
                {
                    Name = p_Mode,
                    Source = s_Name.ToLowerInvariant()[s_Folder.Length..],
                    Layer = s_Layer[s_Folder.Length..],
                    Mode = Last(s_Found),
                    Setup = s_Setup,
                });
                return;
            }

            throw new InvalidDataException($"'{p_Port.Source}' has no {p_Mode}.");
        }

        /// <summary>
        /// The source's terrain and shaders, drawn in the states of the template's own terrain: each of a kind the engine
        /// makes (<see cref="s_TerrainShaders"/>) or a decal has like one of the same kind there, which all have the same.
        /// </summary>
        private void ReadTerrain(LevelPort p_Port, string p_Folder)
        {
            if (Terrain(m_Source, Source, p_Folder) is not { } s_Name)
                return;

            var s_Template = Terrain(m_Target, Target, Folder(p_Port.Template))
                ?? throw new InvalidDataException($"'{p_Port.Template}' has no terrain for '{s_Name}' to draw like.");
            var s_Databases = ShaderDatabaseIndex.Get(m_Target);
            var s_Shaders = new Dictionary<string, string>();
            foreach (var s_Kind in s_TerrainShaders)
            {
                if (m_Target.GetPartitions().Keys.Select(p_N => p_N.ToLowerInvariant()).Where(p_N => p_N.StartsWith(s_Template + "__", StringComparison.Ordinal) && p_N.Contains(s_Kind, StringComparison.Ordinal))
                    .Order(StringComparer.Ordinal).FirstOrDefault(s_Databases.IsShader) is { } s_Like)
                    s_Shaders[$"{s_Name}__*{s_Kind}*"] = s_Like;
            }

            var (s_Ours, s_Theirs) = (Decals(m_Source, s_Name), Decals(m_Target, s_Template));
            foreach (var (s_From, s_To) in new[] { (s_Ours.Geometry3d, s_Theirs.Geometry3d), (s_Ours.Geometry2d, s_Theirs.Geometry2d) })
            {
                foreach (var s_Shader in Shaders(s_From))
                    s_Shaders[s_Shader] = Shaders(s_To).FirstOrDefault(s_Databases.IsShader)
                        ?? throw new InvalidDataException($"'{s_Template}' has no decal for '{s_Shader}' to draw like.");
            }

            p_Port.Terrain = new LevelPort.TerrainPort { Name = PrimaryName(Source(s_Name))[p_Folder.Length..], Template = s_Template, Scatter = 1, Shaders = s_Shaders };
        }

        /// <summary>The shaders the engine makes of a terrain's layers: for the ground far away and close up, and for how much is scattered on it.</summary>
        private static readonly string[] s_TerrainShaders = ["__2d__", "__3d__", "__maskscale2d__"];

        private static string? Terrain(IEngineMounter p_Game, Func<string, DatabasePartitionBase> p_Partition, string p_Folder) =>
            p_Game.GetPartitions().Keys.Select(p_N => p_N.ToLowerInvariant()).Where(p_N => p_N.StartsWith(p_Folder, StringComparison.Ordinal) && p_N.Contains("terrain", StringComparison.Ordinal)
                && p_Game.TryGetResource(p_N + ".decals", out _)).Order(StringComparer.Ordinal).FirstOrDefault(p_N => p_Partition(p_N).PrimaryInstance.GetType().Name == "TerrainData");

        private static TerrainDecalsResource Decals(IEngineMounter p_Game, string p_Terrain)
        {
            p_Game.TryGetResource(p_Terrain + ".decals", out var s_Resource);
            using var s_Reader = s_Resource!.FirstVariant.GetReader();
            return EngineInterfaceRegistry.Create<ITerrainDecalsConverter>(p_Game.GetEngineType()).Read(s_Reader);
        }

        private static IEnumerable<string> Shaders(DecalGeometry p_Decals) =>
            p_Decals.Blocks.Select(p_B => p_B.SurfaceShaderName.ToLowerInvariant()).Where(p_N => p_N.Length > 0).Distinct().Order(StringComparer.Ordinal);

        /// <summary>The source's loading music in place of the template's, played by a copy of the template's configuration.</summary>
        private void ReadLoadingMusic(LevelPort p_Port, string p_Folder, DataContainerBase p_Ours, DataContainerBase p_Theirs)
        {
            var (s_Own, s_Template) = (Path(p_Ours, "LoadingMusicPath"), Path(p_Theirs, "LoadingMusicPath"));
            if (s_Own == null || !m_Source.TryGetPartition(s_Own, out _) || s_Template == null
                || Bundle(p_Port, p_B => m_Target.GetPartitionsInBundle(p_B).Contains(s_Template, StringComparer.OrdinalIgnoreCase)) is not { } s_Rest)
                return;

            static bool IsWave(DatabasePartitionBase p_Partition) => p_Partition.PrimaryInstance.GetType().Name == "SoundWaveAsset";
            var s_Wave = PartitionReferences.Of(Source(s_Own)).Select(p_R => Name(m_Source, p_R)).OfType<string>().Distinct().FirstOrDefault(p_N => IsWave(Source(p_N)));
            if (s_Wave == null)
                return;

            var s_Bundle = $"win32/{p_Port.Template}_{s_Rest}";
            var s_Held = m_Target.GetPartitionsInBundle(s_Bundle).ToHashSet(StringComparer.OrdinalIgnoreCase);
            var s_Theirs = PartitionReferences.Of(Target(s_Template)).Select(p_R => Name(m_Target, p_R)).OfType<string>().Distinct()
                .Where(p_N => s_Held.Contains(p_N) && IsWave(Target(p_N))).Append(s_Template).Order(StringComparer.Ordinal).ToList();
            var s_Left = new SortedSet<string>(StringComparer.Ordinal);
            Reached([s_Wave], [], p_Folder, s_Left);
            p_Port.Clone.Remove(s_Rest);
            p_Port.LoadingMusic = new LevelPort.LoadingPort
            {
                Bundle = s_Rest,
                RemovePartitions = s_Theirs,
                RemoveChunks = ChunksOf(s_Bundle, s_Theirs.SelectMany(p_N => m_Target.TryGetPartition(p_N, out var s_Partition) ? new[] { Bytes(s_Partition.FirstVariant) } : [])),
                Convert = s_Wave,
                Skip = s_Left.ToList(),
                Configuration = (s_Own, s_Template),
            };
        }

        /// <summary>The source's loading picture of the mode in place of the template's, under the name the level's description has, which is the source's moved.</summary>
        private void ReadLoadingPicture(LevelPort p_Port, string p_Mode, DataContainerBase p_Ours, DataContainerBase p_Theirs)
        {
            var s_Template = Path(p_Theirs, "LoadingImagePath");
            var s_Loads = Field(p_Ours, "LevelLoadData") is CtrRefBase s_Ref && !s_Ref.IsNull() ? Source(p_Port.Source).FindInstance(s_Ref.InstanceId) : null;
            var s_Own = s_Loads == null ? null : Items(s_Loads, "GameModeData")
                .OrderBy(p_M => (Field(p_M, "GameModeIdentifier") as string)?.TrimEnd('0').Equals(p_Mode, StringComparison.OrdinalIgnoreCase) == true ? 0 : 1)
                .SelectMany(p_M => Items(p_M, "BackgroundImagesPath")).OfType<string>().Select(p_N => p_N.ToLowerInvariant()).FirstOrDefault(p_N => m_Source.TryGetPartition(p_N, out _));
            if (s_Own == null || s_Template == null
                || Bundle(p_Port, p_B => m_Target.GetResourcesInBundle(p_B).Any(p_R => p_R.Name.Equals(s_Template, StringComparison.OrdinalIgnoreCase))) is not { } s_Rest)
                return;

            p_Port.Clone.Remove(s_Rest);
            p_Port.LoadingPicture = new LevelPort.LoadingPort
            {
                Bundle = s_Rest,
                RemoveResources = [s_Template],
                RemoveChunks = ChunksOf($"win32/{p_Port.Template}_{s_Rest}", m_Target.TryGetResource(s_Template, out var s_Resource) ? [Bytes(s_Resource.FirstVariant)] : []),
                Convert = s_Own,
                Move = true,
            };
        }

        /// <summary>What a level tells the loading screen.</summary>
        private static DataContainerBase? Description(DatabasePartitionBase p_Level) => p_Level.Instances.FirstOrDefault(p_I => p_I.GetType().Name == "UILevelDescriptionComponent");

        private static string? Path(object p_Object, string p_Field) => Field(p_Object, p_Field) is string { Length: > 0 } s_Path ? s_Path.ToLowerInvariant() : null;

        /// <summary>The first of the template's bundles that has something, by how its name ends.</summary>
        private static string? Bundle(LevelPort p_Port, Func<string, bool> p_Has) => p_Port.Clone.Find(p_B => p_Has($"win32/{p_Port.Template}_{p_B}"));

        /// <summary>
        /// The prefab a mode of the template level is set up by: of those that are the game's, not the level's, the one that
        /// holds the most of the others. Nothing marks it as the setup, so this is a guess: a mode that names a larger prefab
        /// for something else would be set up by that.
        /// </summary>
        private string? Setup(string p_Template, string p_Mode)
        {
            var s_Prefabs = PartitionReferences.Of(Target(Folder(p_Template) + p_Mode.ToLowerInvariant())).Select(p_R => Name(m_Target, p_R)).OfType<string>().Distinct()
                .Where(p_N => !p_N.StartsWith(Folder(p_Template), StringComparison.Ordinal))
                .Select(p_N => (Name: p_N, Partition: Target(p_N))).Where(p_P => p_P.Partition.PrimaryInstance.GetType().Name.EndsWith("PrefabBlueprint", StringComparison.Ordinal))
                .ToDictionary(p_P => p_P.Name, p_P => PartitionReferences.Of(p_P.Partition).Select(p_R => Name(m_Target, p_R)).OfType<string>().ToHashSet());
            int Holds(string p_Name)
            {
                var (s_Seen, s_Queue) = (new HashSet<string> { p_Name }, new Queue<string>([p_Name]));
                while (s_Queue.TryDequeue(out var s_Next))
                {
                    foreach (var s_Inner in s_Prefabs[s_Next].Where(p_N => s_Prefabs.ContainsKey(p_N) && s_Seen.Add(p_N)))
                        s_Queue.Enqueue(s_Inner);
                }
                return s_Seen.Count;
            }

            return s_Prefabs.Keys.OrderByDescending(Holds).ThenBy(p_N => p_N, StringComparer.Ordinal).FirstOrDefault();
        }

        /// <summary>The bundle's chunks that some data names.</summary>
        private List<string> ChunksOf(string p_Bundle, IEnumerable<byte[]> p_Data)
        {
            var s_Data = p_Data.ToList();
            return m_Target.GetChunksInBundle(p_Bundle).Where(p_C => s_Data.Exists(p_D => p_D.AsSpan().IndexOf(p_C.Id) >= 0)).Select(p_C => p_C.ToString("D")).ToList();
        }

        /// <summary>
        /// The kinds of partition the target game has its own of for every level: what runs its sound, voices and animations,
        /// its soldiers, weapons and vehicles, and what is built for the target anew (its material grid and minimap).
        /// </summary>
        private static readonly HashSet<string> s_Games =
        [
            "AudioSystemAsset", "SoundMasterPatchAsset", "MixerSystemAsset", "MixerAsset", "StreamPoolAsset", "VoiceOverSystemAsset", "VoiceOverLogicAsset", "AntProjectAsset",
            "SoldierBlueprint", "SoldierWeaponBlueprint", "SoldierWeaponUnlockAsset", "VehicleBlueprint", "WorldPartInclusion", "MaterialGridData", "Minimap2DTextureAsset",
        ];

        /// <summary>
        /// Whether a partition is the game's rather than the level's: one of a kind the target has its own of, something to pick
        /// a weapon up from, or another level's light, as the menu's for the map is, which would light this one.
        /// </summary>
        private static bool IsGames(string p_Name, DatabasePartitionBase p_Partition, string p_Folder) =>
            s_Games.Contains(p_Partition.PrimaryInstance.GetType().Name) || p_Partition.Instances.Any(p_I => p_I.GetType().Name == "WeaponUnlockPickupEntityData")
            || p_Partition.PrimaryInstance.GetType().Name == "VisualEnvironmentBlueprint" && p_Name.StartsWith("levels/", StringComparison.OrdinalIgnoreCase)
                && !p_Name.StartsWith(p_Folder, StringComparison.OrdinalIgnoreCase);

        /// <summary>What the source's partitions reach, but for the names with the prefixes given and what is the game's, which goes into <paramref name="p_Left"/>.</summary>
        private Dictionary<string, AssetReferenceScanner.References> Reached(IEnumerable<string> p_Roots, List<string> p_Skip, string p_Folder, ISet<string> p_Left)
        {
            var s_Scanner = new AssetReferenceScanner(m_Source, m_SourceReader, null, null) { BindMeshVariationTextures = false };
            var s_Found = new Dictionary<string, AssetReferenceScanner.References>(StringComparer.OrdinalIgnoreCase);
            var s_Queue = new Queue<string>(p_Roots);
            while (s_Queue.TryDequeue(out var s_Name))
            {
                if (s_Found.ContainsKey(s_Name) || p_Skip.Exists(p_S => s_Name.StartsWith(p_S, StringComparison.OrdinalIgnoreCase))
                    || !m_Source.TryGetPartition(s_Name.ToLowerInvariant(), out var s_Partition)
                    || m_Scans.GetValueOrDefault(s_Name) is not { Parsed: not null } s_References
                        && (s_References = m_Scans[s_Name] = s_Scanner.ScanPartition(s_Name, s_Partition.FirstVariant)).Parsed == null)
                    continue;

                if (IsGames(s_Name, s_References.Parsed!, p_Folder))
                {
                    p_Left.Add(s_Name.ToLowerInvariant());
                    continue;
                }

                s_Found[s_Name] = s_References;
                s_References.Partitions.ForEach(s_Queue.Enqueue);
            }

            return s_Found;
        }

        private readonly Dictionary<string, AssetReferenceScanner.References> m_Scans = new(StringComparer.OrdinalIgnoreCase);

        private DatabasePartitionBase Source(string p_Name) => Parse(m_Source, m_SourceReader, p_Name);
        private DatabasePartitionBase Target(string p_Name) => Parse(m_Target, m_TargetReader, p_Name);

        private static DatabasePartitionBase Parse(IEngineMounter p_Game, IPartitionConverter p_Reader, string p_Name) =>
            p_Game.TryGetPartition(p_Name, out var s_Partition)
                ? p_Reader.FromPartitionObject(p_Name, s_Partition.FirstVariant)
                : throw new InvalidDataException($"There is no partition '{p_Name}'; mount its superbundle.");

        private static string? Name(IEngineMounter p_Game, CtrRefBase p_Ref) =>
            !p_Ref.IsNull() && p_Game.TryGetPartitionByGuid(p_Ref.PartitionGuid, out var s_Name, out _) ? s_Name.ToLowerInvariant() : null;

        /// <summary>The bundles of the sub-worlds a world has.</summary>
        private static IEnumerable<string> SubWorlds(DatabasePartitionBase p_World) =>
            WorldReferences(p_World).Select(p_I => (string)Field(p_I, "BundleName")!);

        private static IEnumerable<DataContainerBase> WorldReferences(DatabasePartitionBase p_World) =>
            p_World.Instances.Where(p_I => p_I.GetType().Name == "SubWorldReferenceObjectData" && Field(p_I, "BundleName") is string { Length: > 0 });

        private static byte[] Bytes(IObjectVariant p_Object)
        {
            using var s_Reader = p_Object.GetReader();
            return s_Reader.ReadBytes((int)s_Reader.Length);
        }

        private static string PrimaryName(DatabasePartitionBase p_Partition) => (string)Field(p_Partition.PrimaryInstance, "Name")!;
        private static object? Field(object p_Object, string p_Name) => p_Object.GetType().GetProperty(p_Name)?.GetValue(p_Object);
        private static IEnumerable<object> Items(object p_Object, string p_Name) => (Field(p_Object, p_Name) as IEnumerable ?? Array.Empty<object>()).Cast<object>();
        private static string Folder(string p_Name) => p_Name[..(p_Name.LastIndexOf('/') + 1)];
        private static string Last(string p_Name) => p_Name[(p_Name.LastIndexOf('/') + 1)..];
    }
}
