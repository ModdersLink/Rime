using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RimeLib.Cmd.Commands.BundleBuilding;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;
using RimeLib.Serialization.Conversion;
using RimeLib.Terrain.Resources;
using RimeLib.Toolkit.Building;

namespace RimeLib.Cmd
{
    /// <summary>
    /// Works out how a level is ported from what the two games' own readers (<see cref="ILevelSource"/>,
    /// <see cref="ILevelReader"/>) say of it and of the template level, which has what the source has no counterpart of.
    /// </summary>
    internal sealed class LevelPortReader
    {
        /// <summary>A mounted game with what reads its partitions and levels.</summary>
        private sealed class Game<T>(IEngineMounter p_Mounter, IPartitionConverter p_Reader) where T : ILevelReader
        {
            public IEngineMounter Mounter => p_Mounter;
            public IPartitionConverter Reader => p_Reader;
            public T Levels { get; } = EngineInterfaceRegistry.Create<T>(p_Mounter.GetEngineType());

            public bool Has(string p_Name) => p_Mounter.TryGetPartition(p_Name, out _);

            public DatabasePartitionBase Open(string p_Name) => p_Mounter.TryGetPartition(p_Name, out var s_Partition)
                ? p_Reader.FromPartitionObject(p_Name, s_Partition.FirstVariant)
                : throw new InvalidDataException($"There is no partition '{p_Name}'; mount its superbundle.");

            public DatabasePartitionBase? Open(GUID p_Partition) => Name(p_Partition) is { } s_Name ? Open(s_Name) : null;

            public LevelContent ContentOf(string p_Name) => Levels.ContentOf(Open(p_Name));

            /// <summary>The partition a reference is to, in lower case; null for none.</summary>
            public string? Name(CtrRefBase? p_Ref) => p_Ref == null || p_Ref.IsNull() ? null : Name(p_Ref.PartitionGuid);

            public string? Name(GUID p_Partition) => p_Mounter.TryGetPartitionByGuid(p_Partition, out var s_Name, out _) ? s_Name.ToLowerInvariant() : null;

            /// <summary>The partitions one refers to.</summary>
            public IEnumerable<string> Named(string p_Name) => PartitionReferences.Of(Open(p_Name)).Select(Name).OfType<string>().Distinct();

            public HashSet<string> Held(string p_Bundle) => p_Mounter.GetPartitionsInBundle(p_Bundle).Select(p_N => p_N.ToLowerInvariant()).ToHashSet();
        }

        private readonly Game<ILevelSource> m_Source;
        private readonly Game<ILevelReader> m_Target;

        public LevelPortReader(IEngineMounter p_Source, IPartitionConverter p_SourceReader, IEngineMounter p_Target, IPartitionConverter p_TargetReader)
        {
            (m_Source, m_Target) = (new(p_Source, p_SourceReader), new(p_Target, p_TargetReader));
        }

        /// <summary>Throws <see cref="InvalidDataException"/> when a level or the game mode is not there.</summary>
        /// <param name="p_Setup">The template game's prefab to set the mode up by or sub-world to build it from; null to find them.</param>
        public LevelPort Read(string p_Source, string p_Template, string p_Mode, string? p_Setup, TextWriter p_Log)
        {
            var s_Port = new LevelPort { Source = p_Source.ToLowerInvariant(), Template = p_Template.ToLowerInvariant() };
            var s_Folder = Folder(s_Port.Source);
            var s_Level = m_Source.Open(s_Port.Source);
            var s_Ours = m_Source.Levels.Outline(s_Level) ?? throw new InvalidDataException($"'{s_Port.Source}' is no level.");
            var s_Theirs = m_Target.Levels.Outline(m_Target.Open(s_Port.Template)) ?? throw new InvalidDataException($"'{s_Port.Template}' is no level.");

            // The source keeps its levels in folders by kind (Levels/MP/) and expansion (XP1/Levels/), the target only looks in one named after the level.
            var s_Name = PortedLevelName.For(m_Source.Levels.Game, Last(s_Ours.Name), p_Mode);
            s_Port.Target = $"Levels/{s_Name}/{s_Name}";
            ReadTemplate(s_Port, s_Theirs);

            var s_Worlds = m_Source.Levels.SubWorlds(s_Level);
            s_Port.Bundles.AddRange(s_Worlds.Select(p_W => new LevelPort.BundlePort { Name = Within(s_Folder, p_W.Bundle) }));
            ReadMode(s_Port, s_Worlds, p_Mode, p_Setup?.ToLowerInvariant(), p_Log);
            // One loaded in the mode may always load another, as the content one that has the light and the plants for the platform.
            var s_Always = s_Worlds.SelectMany(p_W => AlwaysWithin(p_W, p_Mode)).Select(p_W => Within(s_Folder, p_W.Bundle)).Where(p_N => !s_Port.Bundles.Exists(p_B => p_B.Name.Equals(p_N, StringComparison.OrdinalIgnoreCase))).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            s_Port.Bundles.AddRange(s_Always.Select(p_N => new LevelPort.BundlePort { Name = p_N }));
            // What a bundle's sub-world loads in turn is not converted, or a bundle of the level's own as the modes' is: the
            // game would wait for one that is not there. One that only its sub-world loads stays with it, or nothing would load it.
            foreach (var s_Bundle in s_Port.Bundles.Where(p_B => m_Source.Has(s_Folder + p_B.Name.ToLowerInvariant())))
                s_Bundle.Skip = m_Source.Levels.SubWorlds(m_Source.Open(s_Folder + s_Bundle.Name.ToLowerInvariant())).Where(p_W => !s_Always.Contains(Within(s_Folder, p_W.Bundle), StringComparer.OrdinalIgnoreCase))
                    .Select(p_W => p_W.Bundle.ToLowerInvariant()).Union(s_Bundle.Skip).ToList();
            ReadTerrain(s_Port, s_Folder);
            s_Port.TemplateLoading = new(s_Theirs.LoadingMusic, s_Theirs.LoadingPictures.Select(p_P => p_P.Picture).FirstOrDefault());
            ReadLoadingMusic(s_Port, s_Ours.LoadingMusic?.ToLowerInvariant(), s_Theirs.LoadingMusic?.ToLowerInvariant());
            ReadLoadingPicture(s_Port, s_Ours.LoadingPictures.OrderBy(p_P => p_Mode.Equals(p_P.Mode, StringComparison.OrdinalIgnoreCase) ? 0 : 1).Select(p_P => p_P.Picture.ToLowerInvariant()),
                s_Theirs.LoadingPictures.Select(p_P => p_P.Picture.ToLowerInvariant()).FirstOrDefault());
            ReadContent(s_Port, s_Folder);

            p_Log.WriteLine($"{s_Port.Target}: {string.Join(", ", s_Port.Bundles.Select(p_B => p_B.Name))}; "
                + $"{string.Join(", ", s_Port.Modes.Select(p_M => $"{p_M.Name} from {p_M.Blueprint ?? p_M.Template} set up by {string.Join(", ", p_M.Setups)}"))}; "
                + $"terrain {s_Port.Terrain?.Name ?? "none"}; {s_Port.Roots.Count} mesh(es) its effects throw; "
                + $"loading music {s_Port.LoadingMusic?.Convert ?? "of the template"}, picture {s_Port.LoadingPicture?.Convert ?? "of the template"}.");
            return s_Port;
        }

        /// <summary>The sub-worlds a sub-world loads in every mode it is there in, where the mode is one of these. One that only holds others is passed over.</summary>
        private IEnumerable<LevelWorld> AlwaysWithin(LevelWorld p_World, string p_Mode)
        {
            if (p_World.Modes.Count > 0 && !p_World.IsFor(p_Mode) || !m_Source.Has(p_World.Bundle.ToLowerInvariant()))
                yield break;

            foreach (var s_Inner in m_Source.Levels.SubWorlds(m_Source.Open(p_World.Bundle.ToLowerInvariant())).Where(p_W => p_W.Modes.Count == 0 && m_Source.Has(p_W.Bundle.ToLowerInvariant())))
            {
                if (m_Source.Levels.SubWorlds(m_Source.Open(s_Inner.Bundle.ToLowerInvariant())).Count == 0)
                    yield return s_Inner;
                foreach (var s_Deeper in AlwaysWithin(s_Inner, p_Mode))
                    yield return s_Deeper;
            }
        }

        /// <summary>What the port takes from the template as it is: the game's assets it names, its weapons' shaders and its bundles for the UI and settings.</summary>
        private void ReadTemplate(LevelPort p_Port, LevelOutline p_Template)
        {
            p_Port.SoundStates = m_Target.Name(p_Template.SoundStates);
            p_Port.VoiceOverSystem = m_Target.Name(p_Template.VoiceOverSystem);
            p_Port.Animations = m_Target.Name(p_Template.Animations);
            if (p_Template.AnimatedSkeletons is { } s_Skeletons && !s_Skeletons.IsNull())
                p_Port.SkeletonDatabase = s_Skeletons.InstanceId.ToString();

            // A shader variation database that is not the level's is that of a weapon.
            p_Port.WeaponShaders = m_Target.Held("win32/" + p_Port.Template)
                .Where(p_N => Last(p_N) == "meshvariationdb_win32" && !p_N.StartsWith(p_Port.Template, StringComparison.Ordinal))
                .Select(p_N => p_N[..(p_N.IndexOf('/') + 1)]).Distinct().Order(StringComparer.Ordinal).ToList();

            var s_Own = $"win32/{p_Port.Template}_";
            p_Port.Clone = m_Target.Mounter.GetAvailableBundles().Where(p_B => p_B.StartsWith(s_Own, StringComparison.OrdinalIgnoreCase))
                .Select(p_B => p_B[s_Own.Length..].ToLowerInvariant()).Distinct().Order(StringComparer.Ordinal).ToList();
        }

        /// <summary>
        /// The mode: the source's sub-world that holds the sub-worlds of the modes played on the same ground, this one among
        /// them, links it the objects of one of its layers. A mode of flags and bases has layers of its own as well.
        /// </summary>
        private void ReadMode(LevelPort p_Port, IEnumerable<LevelWorld> p_Worlds, string p_Mode, string? p_Setup, TextWriter p_Log)
        {
            if (p_Setup != null && !m_Target.Has(p_Setup))
                throw new InvalidDataException($"There is no '{p_Setup}' to set {p_Mode} up by.");

            var s_Folder = Folder(p_Port.Source);
            var s_Worlds = p_Worlds.ToList();
            var s_Around = new Dictionary<string, DatabasePartitionBase>();
            for (var i = 0; i < s_Worlds.Count; ++i)
            {
                var s_Name = s_Worlds[i].Bundle.ToLowerInvariant();
                if (!m_Source.Has(s_Name))
                    continue;

                var s_World = m_Source.Open(s_Name);
                var s_Modes = m_Source.Levels.SubWorlds(s_World);
                // Some are named a little differently (ConquestLarge2), but are for that mode alone.
                if ((s_Modes.FirstOrDefault(p_M => Last(p_M.Bundle).TrimEnd('0').Equals(p_Mode, StringComparison.OrdinalIgnoreCase)) ?? s_Modes.FirstOrDefault(p_M => p_M.Modes.Count == 1 && p_M.IsFor(p_Mode)))?.Bundle is not { } s_Found)
                {
                    foreach (var s_Inner in s_Modes)
                        s_Around.TryAdd(s_Inner.Bundle.ToLowerInvariant(), s_World);
                    s_Worlds.AddRange(s_Modes.Where(p_M => !s_Worlds.Exists(p_W => p_W.Bundle.Equals(p_M.Bundle, StringComparison.OrdinalIgnoreCase))));
                    continue;
                }

                var s_Own = m_Source.Has(s_Found.ToLowerInvariant()) ? m_Source.Open(s_Found.ToLowerInvariant()) : null;
                if (m_Source.Levels.Mode(s_World, s_Found, s_Own, s_Around.GetValueOrDefault(s_Name)) is not { } s_Mode || s_Mode.Objects.Select(m_Source.Name).OfType<string>().ToList() is not { Count: > 0 } s_Layers)
                    throw new InvalidDataException($"'{s_Name}' links nothing to '{s_Found}'.");

                var s_Port = new LevelPort.ModePort { Name = p_Mode, Source = s_Name[s_Folder.Length..], Layers = s_Layers.Select(p_L => p_L[s_Folder.Length..]).ToList(), Mode = Within(s_Folder, s_Found) };
                static bool HasMany(ModeSetups? p_Setups) => p_Setups?.Fields.Values.Any(p_C => p_C > 1) == true;
                var s_Needs = s_Own == null ? null : m_Source.Levels.Setups(s_Own, m_Source.Open);
                if (!HasMany(s_Needs) && m_Source.Levels.Setups(s_World, m_Source.Open) is var s_Shared && HasMany(s_Shared))
                    s_Needs = s_Shared;
                if (p_Setup != null || !HasMany(s_Needs) || !Compose(p_Port, s_Port, s_World, s_Found, p_Log))
                    FindTemplate(p_Port, s_Port, s_Needs, p_Setup);
                // The target game's setups take the place of those the source places among a mode's own objects.
                if (s_Layers.Count > 1)
                    s_Port.Skip = s_Layers.SelectMany(m_Source.Named).Distinct().Where(p_N => m_Source.ContentOf(p_N) == LevelContent.Prefab).Order(StringComparer.Ordinal).ToList();
                p_Port.Modes.Add(s_Port);

                // The modes' logic is not converted; the layers go into the mode's bundle.
                var s_Logic = s_Mode.WorldParts.Select(m_Source.Name).OfType<string>().Where(p_N => p_N.EndsWith("_schematic", StringComparison.Ordinal));
                var s_Skip = s_Layers.Concat(s_Logic).ToList();
                // The level may load it itself, then it is one of its bundles already.
                if (p_Port.Bundles.Find(p_B => p_B.Name.Equals(Within(s_Folder, s_Name), StringComparison.OrdinalIgnoreCase)) is { } s_Loaded)
                    s_Loaded.Skip.AddRange(s_Skip);
                else
                    p_Port.Bundles.Add(new LevelPort.BundlePort { Name = Within(s_Folder, m_Source.Levels.NameOf(s_World)), Mode = s_Port, Skip = s_Skip });
                // What else is there in this mode but not in every one; what only holds other worlds is passed over, as they are added.
                p_Port.Bundles.AddRange(s_Worlds.Where((p_W, p_At) => p_At != i && p_W.IsFor(p_Mode) && m_Source.Has(p_W.Bundle.ToLowerInvariant())
                        && m_Source.Levels.SubWorlds(m_Source.Open(p_W.Bundle.ToLowerInvariant())).Count == 0 && !p_Port.Bundles.Exists(p_B => p_B.Name == Within(s_Folder, p_W.Bundle)))
                    .Select(p_W => new LevelPort.BundlePort { Name = Within(s_Folder, p_W.Bundle), Mode = s_Port }).ToList());
                return;
            }

            throw new InvalidDataException($"'{p_Port.Source}' has no {p_Mode}.");
        }

        /// <summary>Whether a mode is one of flags and bases, which is made from the target game's own blueprint of it.</summary>
        private bool Compose(LevelPort p_Port, LevelPort.ModePort p_Mode, DatabasePartitionBase p_World, string p_Bundle, TextWriter p_Log)
        {
            if (!EngineInterfaceRegistry.IsSupported<ILevelComposer>(m_Target.Mounter.GetEngineType()))
                return false;

            var s_Worlds = BuildGameModeCommand.ModeWorlds(m_Target.Mounter, m_Target.Reader, m_Target.Levels, p_Mode.Name);
            if (EngineInterfaceRegistry.Create<ILevelComposer>(m_Target.Mounter.GetEngineType()).PlanGameMode(m_Target.Mounter, s_Worlds, m_Source.Mounter, p_World, p_Bundle, p_Log) is not { } s_Plan)
                return false;

            (p_Mode.Blueprint, p_Mode.Template, p_Mode.TemplateLevel, p_Mode.Setups) = (s_Plan.Blueprint, m_Target.Levels.NameOf(s_Plan.Like.World), s_Plan.Like.Level, s_Plan.Content.ToList());
            p_Mode.Variations = s_Plan.VehicleWorlds.SelectMany(p_W => new[] { p_W.World.Name, p_W.Level }).Select(p_N => p_N.ToLowerInvariant() + "/meshvariationdb_win32").Distinct()
                .Where(p_N => p_N != s_Plan.Like.Level + "/meshvariationdb_win32" && m_Target.Has(p_N)).ToList();
            if (p_Port.Animations != null)
                p_Mode.VehicleAnimations = s_Plan.VehicleWorlds.Prepend(s_Plan.Like).Select(p_W => "win32/" + p_W.World.Name.ToLowerInvariant()).Distinct()
                    .Where(p_B => m_Target.Held(p_B).Any(p_N => p_N.StartsWith(p_Port.Animations + "/", StringComparison.OrdinalIgnoreCase))).ToList();
            return true;
        }

        /// <summary>
        /// The target game's sub-world to build a mode from: the template level's, or where that has fewer flags or bases than
        /// the source, the other level's that has enough and the least beside.
        /// </summary>
        /// <param name="p_Given">A sub-world to build it from, or a prefab to set the template's up by; null to find both.</param>
        private void FindTemplate(LevelPort p_Port, LevelPort.ModePort p_Mode, ModeSetups? p_Needs, string? p_Given)
        {
            var s_Needs = (p_Needs?.Fields ?? new Dictionary<int, int>()).Where(p_F => p_F.Value > 1).ToList();
            var s_Prefab = p_Given != null && m_Target.ContentOf(p_Given) == LevelContent.Prefab;
            (string Level, string World, ModeSetups Setups)? In(string p_Level)
            {
                var s_Worlds = m_Target.Levels.SubWorlds(m_Target.Open(p_Level)).Where(p_W => p_W.IsFor(p_Mode.Name) && m_Target.Has(p_W.Bundle.ToLowerInvariant())).ToList();
                // Another level's may be in parts, of which one would lack the teams or tickets of the others.
                if (p_Level != p_Port.Template && p_Given == null && (s_Worlds.Count > 1 || s_Worlds.Exists(p_W => m_Target.Levels.SubWorlds(m_Target.Open(p_W.Bundle.ToLowerInvariant())).Count > 0)))
                    return null;

                var s_World = s_Worlds.Find(p_W => (p_Given == null || s_Prefab || p_W.Bundle.Equals(p_Given, StringComparison.OrdinalIgnoreCase)))?.Bundle;
                return s_World == null ? null : (p_Level, s_World, m_Target.Levels.Setups(m_Target.Open(s_World.ToLowerInvariant()), m_Target.Open));
            }

            bool Fits((string, string, ModeSetups Setups) p_Found) => p_Given != null || s_Needs.TrueForAll(p_N => p_Found.Setups.Fields.GetValueOrDefault(p_N.Key) >= p_N.Value);
            var s_Found = In(p_Port.Template);
            if (s_Found is not { } s_Own || !Fits(s_Own))
            {
                // A level is named as the folder it is in.
                s_Found = s_Needs.Count == 0 && p_Given == null ? null : Partitions(m_Target, "levels/")
                    .Where(p_N => p_N.Split('/') is [_, var s_In, var s_As] && s_In == s_As && p_N != p_Port.Template && m_Target.Levels.Outline(m_Target.Open(p_N)) != null)
                    .Select(In).Where(p_F => p_F is { } s_Other && Fits(s_Other))
                    .OrderBy(p_F => s_Needs.Sum(p_N => p_F!.Value.Setups.Fields.GetValueOrDefault(p_N.Key) - p_N.Value)).ThenBy(p_F => p_F!.Value.Setups.Connections).FirstOrDefault();
            }

            if (s_Found is not { } s_Template)
                throw new InvalidDataException($"No level has a {p_Mode.Name} to build it from, or none with as many flags and bases.");

            (p_Mode.Template, p_Mode.TemplateLevel) = (s_Template.World, s_Template.Level);
            var s_World = s_Template.World.ToLowerInvariant();
            p_Mode.Setups = s_Needs.Count > 0
                ? m_Target.Named(s_World).Where(p_N => p_N.StartsWith(s_World + "/", StringComparison.Ordinal)).SelectMany(m_Target.Named).Distinct()
                    .Where(p_N => !p_N.StartsWith(Folder(s_World), StringComparison.Ordinal) && m_Target.ContentOf(p_N) == LevelContent.Prefab).Order(StringComparer.Ordinal).ToList()
                : [s_Prefab ? p_Given! : FindSetup(s_World) ?? throw new InvalidDataException($"'{s_World}' has no setup.")];
        }

        /// <summary>
        /// The prefab a sub-world of a mode is set up by: of those that are the game's, not the level's, the one that holds the
        /// most of the others. Nothing marks it as the setup, so this is a guess: a mode that names a larger prefab for something
        /// else would be set up by that.
        /// </summary>
        private string? FindSetup(string p_World)
        {
            var s_Prefabs = m_Target.Named(p_World).Where(p_N => !p_N.StartsWith(Folder(p_World), StringComparison.Ordinal) && m_Target.ContentOf(p_N) == LevelContent.Prefab)
                .ToDictionary(p_N => p_N, p_N => m_Target.Named(p_N).ToList());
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

        /// <summary>
        /// The source's terrain and shaders, drawn in the states of the template's own terrain: each of a kind the engine
        /// makes (<see cref="s_TerrainShaders"/>) or a decal has like one of the same kind there, which all have the same.
        /// </summary>
        private void ReadTerrain(LevelPort p_Port, string p_Folder)
        {
            if (Terrain(m_Source, p_Folder) is not { } s_Name)
                return;

            var s_Template = Terrain(m_Target, Folder(p_Port.Template)) ?? throw new InvalidDataException($"'{p_Port.Template}' has no terrain for '{s_Name}' to draw like.");
            var s_Databases = ShaderDatabaseIndex.Get(m_Target.Mounter);
            var s_Generated = Partitions(m_Target, s_Template + "__").ToList();
            var s_Shaders = new Dictionary<string, string>();
            foreach (var s_Kind in s_TerrainShaders)
            {
                if (s_Generated.Where(p_N => p_N.Contains(s_Kind, StringComparison.Ordinal)).FirstOrDefault(s_Databases.IsShader) is { } s_Like)
                    s_Shaders[$"{s_Name}__*{s_Kind}*"] = s_Like;
            }

            var (s_Ours, s_Theirs) = (Decals(m_Source, s_Name), Decals(m_Target, s_Template));
            foreach (var (s_From, s_To) in new[] { (s_Ours.Geometry3d, s_Theirs.Geometry3d), (s_Ours.Geometry2d, s_Theirs.Geometry2d) })
            {
                foreach (var s_Shader in Shaders(s_From))
                    s_Shaders[s_Shader] = Shaders(s_To).FirstOrDefault(s_Databases.IsShader)
                        ?? throw new InvalidDataException($"'{s_Template}' has no decal for '{s_Shader}' to draw like.");
            }

            p_Port.Terrain = new LevelPort.TerrainPort { Name = m_Source.Levels.NameOf(m_Source.Open(s_Name))[p_Folder.Length..], Template = s_Template, Scatter = 1, Shaders = s_Shaders };
        }

        /// <summary>The shaders the engine makes of a terrain's layers: for the ground far away and close up, and for how much is scattered on it.</summary>
        private static readonly string[] s_TerrainShaders = ["__2d__", "__3d__", "__maskscale2d__"];

        private static string? Terrain<T>(Game<T> p_Game, string p_Folder) where T : ILevelReader =>
            Partitions(p_Game, p_Folder).FirstOrDefault(p_N => p_Game.Mounter.TryGetResource(p_N + ".decals", out _) && p_Game.ContentOf(p_N) == LevelContent.Terrain);

        private static IEnumerable<string> Partitions<T>(Game<T> p_Game, string p_Prefix) where T : ILevelReader =>
            p_Game.Mounter.GetPartitions().Keys.Select(p_N => p_N.ToLowerInvariant()).Where(p_N => p_N.StartsWith(p_Prefix, StringComparison.Ordinal)).Order(StringComparer.Ordinal);

        private static TerrainDecalsResource Decals<T>(Game<T> p_Game, string p_Terrain) where T : ILevelReader
        {
            p_Game.Mounter.TryGetResource(p_Terrain + ".decals", out var s_Resource);
            using var s_Reader = s_Resource!.FirstVariant.GetReader();
            return EngineInterfaceRegistry.Create<ITerrainDecalsConverter>(p_Game.Mounter.GetEngineType()).Read(s_Reader);
        }

        private static IEnumerable<string> Shaders(DecalGeometry p_Decals) =>
            p_Decals.Blocks.Select(p_B => p_B.SurfaceShaderName.ToLowerInvariant()).Where(p_N => p_N.Length > 0).Distinct().Order(StringComparer.Ordinal);

        /// <summary>The source's loading music in place of the template's, played by a copy of the template's configuration.</summary>
        private void ReadLoadingMusic(LevelPort p_Port, string? p_Ours, string? p_Theirs)
        {
            if (string.IsNullOrEmpty(p_Ours) || !m_Source.Has(p_Ours) || string.IsNullOrEmpty(p_Theirs) || Bundle(p_Port, p_B => m_Target.Held(p_B).Contains(p_Theirs)) is not { } s_Rest
                || m_Source.Named(p_Ours).FirstOrDefault(p_N => m_Source.ContentOf(p_N) == LevelContent.SoundWave) is not { } s_Wave)
                return;

            var s_Bundle = $"win32/{p_Port.Template}_{s_Rest}";
            var s_Held = m_Target.Held(s_Bundle);
            var s_Theirs = m_Target.Named(p_Theirs).Where(p_N => s_Held.Contains(p_N) && m_Target.ContentOf(p_N) == LevelContent.SoundWave)
                .Append(p_Theirs).Order(StringComparer.Ordinal).ToList();
            p_Port.Clone.Remove(s_Rest);
            p_Port.LoadingMusic = new LevelPort.LoadingPort
            {
                Bundle = s_Rest,
                RemovePartitions = s_Theirs,
                RemoveChunks = ChunksOf(s_Bundle, s_Theirs.SelectMany(p_N => m_Target.Mounter.TryGetPartition(p_N, out var s_Partition) ? new[] { s_Partition.FirstVariant.ReadAll() } : [])),
                Convert = s_Wave,
                Configuration = (p_Ours, p_Theirs),
            };
        }

        /// <summary>The source's loading picture in place of the template's, under the name the level's description has, which is the source's moved.</summary>
        /// <param name="p_Ours">The source's pictures, the best first.</param>
        private void ReadLoadingPicture(LevelPort p_Port, IEnumerable<string> p_Ours, string? p_Theirs)
        {
            if (p_Theirs == null || p_Ours.FirstOrDefault(m_Source.Has) is not { } s_Own
                || Bundle(p_Port, p_B => m_Target.Mounter.GetResourcesInBundle(p_B).Any(p_R => p_R.Name.Equals(p_Theirs, StringComparison.OrdinalIgnoreCase))) is not { } s_Rest)
                return;

            p_Port.Clone.Remove(s_Rest);
            p_Port.LoadingPicture = new LevelPort.LoadingPort
            {
                Bundle = s_Rest,
                RemoveResources = [p_Theirs],
                RemoveChunks = ChunksOf($"win32/{p_Port.Template}_{s_Rest}", m_Target.Mounter.TryGetResource(p_Theirs, out var s_Resource) ? [s_Resource.FirstVariant.ReadAll()] : []),
                Convert = s_Own,
                Move = true,
            };
        }

        /// <summary>The first of the template's bundles that has something, by how its name ends.</summary>
        private static string? Bundle(LevelPort p_Port, Func<string, bool> p_Has) => p_Port.Clone.Find(p_B => p_Has($"win32/{p_Port.Template}_{p_B}"));

        /// <summary>The bundle's chunks that some data names.</summary>
        private List<GUID> ChunksOf(string p_Bundle, IEnumerable<byte[]> p_Data)
        {
            var s_Data = p_Data.ToList();
            return m_Target.Mounter.GetChunksInBundle(p_Bundle).Where(p_C => s_Data.Exists(p_D => p_D.AsSpan().IndexOf(p_C.Id) >= 0)).ToList();
        }

        /// <summary>
        /// What walking the bundles' content shows: what of it is the game's, the meshes effects throw and the picture of the
        /// map. The main bundle holds some of that and is the first to be converted, so it takes a look ahead.
        /// </summary>
        private void ReadContent(LevelPort p_Port, string p_Folder)
        {
            var s_Left = new SortedSet<string>(StringComparer.Ordinal);
            Dictionary<string, AssetReferenceScanner.References> From(string p_Root, List<string> p_Skip) =>
                Reached([p_Root, p_Root + "/meshvariationdb_win32"], p_Skip.Append(p_Port.Source + "/enlighten").ToList(), s_Left);

            var s_Main = From(p_Port.Source, []);
            var s_Reached = p_Port.Bundles.SelectMany(p_B => From(p_Folder + p_B.Name.ToLowerInvariant(), p_B.Skip).Values)
                .Concat(p_Port.Modes.SelectMany(p_M => p_M.Layers.SelectMany(p_L => From(p_Folder + p_L, p_M.Skip).Values)))
                .Concat(s_Main.Values).ToList();

            var (s_ByEmitters, s_Others) = Thrown(s_Reached);
            // They have to be in the main bundle, as the emitter system is.
            p_Port.Roots = s_ByEmitters.Where(p_N => !s_Main.ContainsKey(p_N)).ToList();
            p_Port.Thrown = s_ByEmitters.Concat(s_Others).Where(p_N => !s_Left.Contains(p_N)).Order(StringComparer.Ordinal).ToList();
            p_Port.Minimap = s_Reached.Select(p_R => m_Source.Name(m_Source.Levels.Minimap(p_R.Parsed!))).FirstOrDefault(p_N => p_N != null);

            if (p_Port.Terrain != null && EngineInterfaceRegistry.IsSupported<IWaterSurfaces>(m_Source.Mounter.GetEngineType()))
            {
                var s_Reader = EngineInterfaceRegistry.Create<IWaterSurfaces>(m_Source.Mounter.GetEngineType());
                var s_Water = s_Reached.DistinctBy(p_R => p_R.Parsed!.PartitionGuid).SelectMany(p_R => s_Reader.Of(p_R.Parsed!)).Select(p_W => (p_W.Min, p_W.Max)).Distinct().ToList();
                if (s_Water.Count > 0)
                    p_Port.Terrain.Water = AddTemplateVisualTerrainCommand.WaterText(s_Water);
            }

            // What the template level holds of the game's by the same name, what is converted refers to.
            p_Port.Skip = s_Left.ToList();
            p_Port.TargetRoots = s_Left.Where(m_Target.Held("win32/" + p_Port.Template).Contains).ToList();
        }

        /// <summary>
        /// The meshes effects throw, in lower case: those emitters name, and those nothing but a shader variation database
        /// does. The second is a guess: an effect of a weapon or of another level throws most of them, but the variations of
        /// something else that is not in the level look the same.
        /// </summary>
        private (List<string> ByEmitters, List<string> Others) Thrown(IEnumerable<AssetReferenceScanner.References> p_Reached)
        {
            var (s_ByEmitters, s_ByVariations, s_ByObjects) = (new HashSet<string>(), new HashSet<string>(), new HashSet<string>());
            foreach (var s_References in p_Reached)
            {
                var s_Named = m_Source.Levels.ContentOf(s_References.Parsed!) switch
                {
                    LevelContent.MeshVariations => s_ByVariations,
                    LevelContent.Emitter => s_ByEmitters,
                    _ => s_ByObjects,
                };
                s_Named.UnionWith(s_References.Partitions.Select(p_N => p_N.ToLowerInvariant()).Where(p_N => !p_N.Equals(s_References.Parsed!.Name, StringComparison.OrdinalIgnoreCase)));
            }

            List<string> Meshes(IEnumerable<string> p_Names) =>
                p_Names.Where(p_N => m_Source.Has(p_N) && m_Source.ContentOf(p_N) == LevelContent.Mesh).Order(StringComparer.Ordinal).ToList();
            return (Meshes(s_ByEmitters), Meshes(s_ByVariations.Except(s_ByObjects).Except(s_ByEmitters)));
        }

        /// <summary>What the source's partitions reach, but for the names with the prefixes given and what is the game's, which goes into <paramref name="p_Left"/>.</summary>
        private Dictionary<string, AssetReferenceScanner.References> Reached(IEnumerable<string> p_Roots, List<string> p_Skip, ISet<string> p_Left)
        {
            var s_Scanner = new AssetReferenceScanner(m_Source.Mounter, m_Source.Reader, null, null) { BindMeshVariationTextures = false };
            var s_Found = new Dictionary<string, AssetReferenceScanner.References>(StringComparer.OrdinalIgnoreCase);
            AssetReferenceScanner.References? Scan(string p_Name) => m_Source.Mounter.TryGetPartition(p_Name.ToLowerInvariant(), out var s_Partition)
                ? m_Scans.GetOrAdd(p_Name, _ => s_Scanner.ScanPartition(p_Name, s_Partition.FirstVariant)) : null;

            var s_Seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var s_Next = p_Roots.ToList();
            while (s_Next.Count > 0)
            {
                var s_Names = s_Next.Where(p_N => s_Seen.Add(p_N) && !p_Skip.Exists(p_S => p_N.StartsWith(p_S, StringComparison.OrdinalIgnoreCase))).ToList();
                s_Next.Clear();
                foreach (var (s_Name, s_References) in s_Names.AsParallel().AsOrdered().Select(p_N => (p_N, Scan(p_N))))
                {
                    if (s_References?.Parsed == null)
                        continue;

                    if (m_Source.Levels.IsGames(s_References.Parsed))
                    {
                        p_Left.Add(s_Name.ToLowerInvariant());
                        continue;
                    }

                    s_Found[s_Name] = s_References;
                    s_Next.AddRange(s_References.Partitions);
                }
            }

            return s_Found;
        }

        private readonly ConcurrentDictionary<string, AssetReferenceScanner.References> m_Scans = new(StringComparer.OrdinalIgnoreCase);

        private static string Folder(string p_Name) => p_Name[..(p_Name.LastIndexOf('/') + 1)];
        /// <summary>A sub-world's name in the level's folder, which some levels have in a folder of their own in that.</summary>
        private static string Within(string p_Folder, string p_Name) =>
            p_Name.StartsWith(p_Folder, StringComparison.OrdinalIgnoreCase) ? p_Name[p_Folder.Length..] : Last(p_Name);

        private static string Last(string p_Name) => p_Name[(p_Name.LastIndexOf('/') + 1)..];
    }
}
