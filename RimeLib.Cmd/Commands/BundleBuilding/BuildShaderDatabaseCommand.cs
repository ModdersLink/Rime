using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Content.Building;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Shader;
using RimeLib.Shader.Authoring;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Cmd.Commands.BundleBuilding
{
    /// <summary>
    /// Builds a level's shader database from the mounted ones. It holds the shaders the bundle's
    /// content draws with and those of the bundles built before it (see collect_drawn_shaders), the
    /// engine's own, and the shaders named after one of the bundle's partitions (the terrain's
    /// permutations and default surface shader). Each shader is copied with its solutions, and the
    /// ones this bundle is first to need are added to it as partitions.
    /// </summary>
    [CommandDescription("Builds the bundle's shader database from the mounted ones, for the shaders its content uses plus the engine's and terrain's.")]
    public class BuildShaderDatabaseCommand : Command
    {
        [CommandArgument(Description = "The shader database resource, e.g. levels/mp_subway/mp_subway/shaderdb.")]
        public string? Name { get; set; }

        [CommandArgument(Description = "Give each shader the solutions of every database that has it, not just the first; covers more vertex layouts.", Optional = true)]
        public bool AllSolutions { get; set; }

        [CommandArgument(Description = "The id of the mounted game.", Optional = true)]
        public int Id { get; set; } = 1;

        [CommandArgument(Description = "Comma-separated shader name prefixes to hold however the content draws, for shaders the engine asks for by name, e.g. systems/emitter/.", Optional = true)]
        public string? Always { get; set; }

        [CommandArgument(Description = "Leave out the engine's own shaders, for a bundle that a level with a database of its own loads.", Optional = true)]
        public bool DrawnOnly { get; set; }

        [CommandArgument(Description = "The level's visual terrain, e.g. levels/my_map/terrain/my_map.visual. Adds its shaders for the near ground that the game does not have, joined from the game's.", Optional = true)]
        public string? Ground { get; set; }

        [CommandArgument(Description = "A folder of textures. A shader that uses a texture of the same last name in another folder gets the one in this folder instead.", Optional = true)]
        public string? Textures { get; set; }

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            var s_BundleContext = (BundleBuildingContext)p_Context;
            var s_SbContext = (SbBuildingContext)s_BundleContext.Parent!;
            var s_BaseContext = (BaseContext)s_SbContext.Parent!;
            if (!s_BaseContext.GetMounters().TryGetValue(Id, out var s_Mounter) || s_Mounter.GetEngineType() != s_SbContext.EngineType)
            {
                p_Writer.WriteLine($"Id ({Id}) is not a mounted game of this engine.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(Name))
            {
                p_Writer.WriteLine("usage: build_shader_database <name> [all_solutions] [id] [always] [drawn_only] [ground] [textures]");
                return false;
            }

            var s_Name = Name.ToLowerInvariant();

            var s_Replacements = Replacements(s_Mounter);

            // A cached build for the same inputs: this bundle's partitions, the meshes the mesh variation databases cover
            // (what is drawn through them changes with those, not with the partitions' names) and what the others draw.
            // "drawn-v2": a shaderless material counts the default mesh shader (DrawnShaders); "v3": pixel programs are regenerated;
            // "v4": a variation without a shader counts its material's
            var s_CacheKey = BuildCache.Key("shaderdb", new[] { "drawn-v4", s_Name, AllSolutions.ToString(), Always ?? "", DrawnOnly.ToString(), Ground ?? "" }
                .Concat(s_Replacements.Values.OrderBy(p_N => p_N, StringComparer.Ordinal))
                .Concat(s_BundleContext.GetPartitions().Keys.Select(p_N => p_N.ToLowerInvariant()).OrderBy(p_N => p_N, StringComparer.Ordinal))
                .Append("--")
                .Concat(s_SbContext.DerivedMeshes.SelectMany(p_D => p_D.Value.Select(p_M => p_D.Key.ToLowerInvariant() + "|" + p_M)).OrderBy(p_N => p_N, StringComparer.Ordinal))
                .Append("--")
                .Concat(s_SbContext.DrawnShaders.OrderBy(p_N => p_N, StringComparer.Ordinal)));
            if (BuildCache.Has(s_CacheKey, "toadd", "meta", "data", "textures"))
            {
                var s_CachedData = BuildCache.ReadBytes(s_CacheKey!, "data");
                var s_CachedMeta = BuildCache.ReadBytes(s_CacheKey!, "meta");
                s_BundleContext.RemoveResource(s_Name);
                s_BundleContext.AddGeneratedResource(s_Name, s_CachedData, ResourceType.IShaderDatabase, s_CachedMeta.Length > 0 ? s_CachedMeta : null);
                var s_CachedToAdd = BuildCache.ReadLines(s_CacheKey!, "toadd").ToList();
                if (PartitionClosure.Create((BundleBuildingContext)p_Context, Id, [], TextWriter.Null) is not { } s_CachedAdder)
                {
                    p_Writer.WriteLine($"No game {Id} of this bundle's engine is mounted to add their closure from.");
                    return false;
                }
                s_CachedAdder.AddAll(s_CachedToAdd, p_Writer);
                p_Writer.WriteLine($"'{s_Name}' from the build cache ({s_CachedData.Length} bytes); added {s_CachedToAdd.Count} shader partition(s) it names, with their closure.");
                var s_CachedTextures = BuildCache.ReadLines(s_CacheKey!, "textures").ToList();
                s_CachedAdder.AddAll(s_CachedTextures, p_Writer);
                p_Writer.WriteLine($"{s_CachedTextures.Count} texture(s) its solutions bind for the shaders this bundle ships, with their closure.");
                return true;
            }

            var s_Index = ShaderDatabaseIndex.Get(s_Mounter);
            var s_Builder = s_Index.Builder;
            if (s_Index.Databases.Count == 0)
            {
                p_Writer.WriteLine("No shader databases are mounted.");
                return false;
            }

            // The database of the same name first, so a rebuilt retail level gets its own solutions.
            var s_Sources = s_Index.Databases.OrderBy(p_D => p_D.Name == s_Name ? 0 : 1).ToList();
            var s_KeySets = s_Sources.Select(p_S => p_S.Keys).ToList();

            var s_Partitions = s_BundleContext.GetPartitions().Keys.Select(p_N => p_N.ToLowerInvariant()).ToHashSet();
            var s_Used = DrawnShaders.Of(s_BundleContext, s_Mounter, s_BaseContext.PartitionsOf(s_Mounter).Reader, s_Index.IsShader);
            var s_Others = s_SbContext.DrawnShaders.Where(p_N => !s_Used.Contains(p_N)).ToHashSet();
            s_Used.UnionWith(s_Others);

            // Generated shaders: the terrain's permutations and default surface shader, named after it.
            var s_Generated = s_Index.Names.Values.Where(p_N => !s_Used.Contains(p_N) && NamedAfter(p_N, s_Partitions)).ToHashSet();

            // The engine's own shaders: what nearly every database holds (for a level with terrain,
            // nearly every database with terrain shaders) and no partition imports.
            var s_Defaults = DrawnOnly ? new HashSet<string>() : Names(Common(s_KeySets, s_Index.AllKeys)).Where(p_N => !s_Index.Imported.Contains(p_N)).ToHashSet();
            if (!DrawnOnly && s_Generated.Any(p_N => p_N.Contains("__")))
            {
                // The terrain system's own: what no database without terrain shaders holds. Terrain decals
                // import some of them, so here an import doesn't make a shader content's.
                var s_WithTerrain = s_KeySets.Where(p_S => p_S.Any(p_K => s_Index.Names.TryGetValue(p_K, out var s_N) && s_N.Contains("__"))).ToList();
                var s_NoTerrain = s_KeySets.Except(s_WithTerrain).ToList();
                s_Defaults.UnionWith(Names(Common(s_WithTerrain, s_Index.AllKeys).Where(p_K => !s_NoTerrain.Any(p_S => p_S.Contains(p_K)))));
            }

            IEnumerable<string> Names(IEnumerable<uint> p_Keys) => p_Keys.Where(s_Index.Names.ContainsKey).Select(p_K => s_Index.Names[p_K]);

            // Shaders the engine asks for by name (the emitter renderer's), which content that does not
            // draw with them never brings: a converted level's effects are another engine's.
            var s_Prefixes = (Always ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            s_Defaults.UnionWith(s_Index.Names.Values.Where(p_N => s_Prefixes.Any(p_P => p_N.StartsWith(p_P, StringComparison.OrdinalIgnoreCase))));
            var s_DefaultNames = s_Defaults.Where(p_N => !s_Used.Contains(p_N) && !s_Generated.Contains(p_N)).ToHashSet();

            var s_Shaders = s_Used.Concat(s_DefaultNames).Concat(s_Generated).OrderBy(p_N => p_N, StringComparer.Ordinal).ToList();
            p_Writer.WriteLine($"{s_Shaders.Count} shader(s): {s_Used.Count - s_Others.Count} the bundle's content draws with, {s_Others.Count} other bundles' content draws with, " +
                $"{s_DefaultNames.Count} the engine's, {s_Generated.Count} named after a bundle partition.");

            // The merge reads only what it is given: the sources in order, the shaders, the options. A database holding
            // none of the shaders adds nothing, except the empty database of a render path it is the first to have
            // (the merge starts each render path's output from the first source with it), so only those are read.
            var s_WantedKeys = s_Shaders.Select(s_Builder.GetShaderKey).ToHashSet();
            var s_Paths = new HashSet<string>();
            var s_Read = s_Sources.Where(p_S =>
            {
                var s_NewPath = p_S.RenderPaths.Any(p_P => !s_Paths.Contains(p_P));
                s_Paths.UnionWith(p_S.RenderPaths);
                return s_NewPath || p_S.Keys.Overlaps(s_WantedKeys);
            }).ToList();
            p_Writer.WriteLine($"{s_Read.Count} of {s_Sources.Count} mounted database(s) hold a shader it needs or start a render path.");
            var s_Inputs = s_Read.Select(p_S => KeptShaderDatabases.Source.Of(s_Index, p_S.Name, p_S.Data)).ToList();
            var s_Names = s_Shaders;
            var s_Near = LevelTerrain.ReadVisual(s_Mounter, Ground)?.Draws.Where(p_D => p_D.Kind == "3d").Select(p_D => p_D.Shader).Distinct().ToLookup(p_S => s_Index.AllKeys.Contains(s_Builder.GetShaderKey(p_S)));
            if (s_Near?[false].ToList() is { Count: > 0 } s_NotInGame)
            {
                var s_Key = s_Builder.GetShaderKey(s_Near[true].First());
                var s_Database = s_Sources.First(p_S => p_S.Keys.Contains(s_Key));
                s_Inputs.Add(KeptShaderDatabases.Source.Of(KeptShaderDatabases.JoinGround(EngineInterfaceRegistry.Create<ISurfaceCodec>(s_SbContext.EngineType),
                    KeptShaderDatabases.Source.Of(s_Index, s_Database.Name, s_Database.Data), s_NotInGame, p_Writer)));
                s_Names = [.. s_Shaders, .. s_NotInGame];
                p_Writer.WriteLine($"{s_NotInGame.Count} shader(s) for the near ground joined from those of '{s_Database.Name}'.");
            }

            var s_Data = KeptShaderDatabases.Build(s_Builder, s_Inputs, s_Names, AllSolutions, p_Writer, out var s_Missing);
            foreach (var s_Shader in s_Missing)
                p_Writer.WriteLine($"  NO SOURCE {s_Shader}");
            if (s_Replacements.Count > 0)
            {
                s_Data = s_Builder.RenameTextures(new MemoryObject(s_Data), p_N => s_Replacements.GetValueOrDefault(p_N[(p_N.LastIndexOf('/') + 1)..]));
                p_Writer.WriteLine($"{s_Replacements.Count} texture(s) of '{Textures}' take the place of others.");
            }

            // The resource meta of a mounted shader database, the same name's preferred.
            byte[]? s_Meta = null;
            foreach (var s_Source in s_Sources)
            {
                if (s_Mounter.TryGetResource(s_Source.Name, out var s_Resource) && s_Resource.FirstVariant.TryGetMeta(out s_Meta))
                    break;
            }

            s_BundleContext.RemoveResource(s_Name);
            s_BundleContext.AddGeneratedResource(s_Name, s_Data, ResourceType.IShaderDatabase, s_Meta);

            // The database names its shaders, so they ship with it; other bundles' shaders ship with
            // those, unless the engine keeps every shader with the database.
            var s_ToAdd = s_Shaders.Except(s_Missing).Except(s_Builder.ShipsEveryShader ? Enumerable.Empty<string>() : s_Others)
                .Where(p_N => !s_Partitions.Contains(p_N)).ToList();
            if (PartitionClosure.Create((BundleBuildingContext)p_Context, Id, [], TextWriter.Null) is not { } s_Adder)
            {
                p_Writer.WriteLine($"No game {Id} of this bundle's engine is mounted to add their closure from.");
                return false;
            }

            s_Adder.AddAll(s_ToAdd, p_Writer);

            // The textures the solutions bind, for the shaders this bundle ships. A solution names its
            // textures by resource name (a material's default textures, e.g. a door's fence-net
            // material binding T_Fence_Net_01_D), not from any EBX or MVDB entry, so no closure finds
            // them; drawn without one the renderer binds a null texture and crashes.
            var s_Shipped = s_Shaders.Except(s_Missing).Except(s_Builder.ShipsEveryShader ? Enumerable.Empty<string>() : s_Others)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
            var s_Textures = BoundTextures(s_BundleContext, s_SbContext.EngineType, s_Name, s_Mounter, s_Shipped, p_Writer);
            s_Adder.AddAll(s_Textures, p_Writer);

            BuildCache.Write(s_CacheKey, "toadd", s_ToAdd);
            BuildCache.Write(s_CacheKey, "textures", s_Textures);
            BuildCache.Write(s_CacheKey, "meta", s_Meta ?? Array.Empty<byte>());
            BuildCache.Write(s_CacheKey, "data", s_Data);

            p_Writer.WriteLine($"Built '{s_Name}' ({s_Data.Length} bytes); added {s_ToAdd.Count} shader partition(s) it names, with their closure; " +
                $"{s_Textures.Count} texture(s) their solutions bind, with their closure.");

            if (s_Sources[0].Name == s_Name)
            {
                p_Writer.WriteLine($"Against the game's '{s_Name}':");
                s_Builder.Compare(new MemoryObject(s_Data), s_Sources[0].Data, s_Index.Names, p_Writer);
            }

            return true;
        }

        /// <summary>The textures of the folder by their last names.</summary>
        private Dictionary<string, string> Replacements(IEngineMounter p_Mounter)
        {
            var s_Folder = Textures?.TrimEnd('/').ToLowerInvariant() + "/";
            return string.IsNullOrWhiteSpace(Textures)
                ? []
                : p_Mounter.GetResources().Where(p_R => p_R.Key.StartsWith(s_Folder, StringComparison.Ordinal) && p_R.Value.FirstVariant?.GetResourceType() == ResourceType.DxTexture)
                    .ToDictionary(p_R => p_R.Key[(p_R.Key.LastIndexOf('/') + 1)..], p_R => p_R.Key, StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>
        /// The texture partitions the built database's solutions bind for the given shaders, by the
        /// resource name they carry. Ones the game has no partition for are left out (reported).
        /// </summary>
        private static List<string> BoundTextures(BundleBuildingContext p_Context, EngineType p_Engine, string p_Name, IEngineMounter p_Mounter,
            ISet<string> p_Shaders, TextWriter p_Writer)
        {
            var s_Result = new List<string>();
            if (!p_Context.GetResources().TryGetValue(p_Name, out var s_Database))
                return s_Result;

            var s_Resolver = EngineInterfaceRegistry.Create<IShaderResolver>(p_Engine);
            s_Resolver.Initialize(s_Database, p_Mounter);

            var s_Names = new SortedSet<string>(StringComparer.Ordinal);
            foreach (var (s_Shader, s_Textures) in s_Resolver.GetTexturesByShader())
            {
                if (!p_Shaders.Contains(s_Shader))
                    continue;

                foreach (var s_Texture in s_Textures)
                {
                    var s_Lower = s_Texture.ToLowerInvariant();
                    if (p_Mounter.TryGetPartition(s_Lower, out _))
                        s_Names.Add(s_Lower);
                    else
                        p_Writer.WriteLine($"  NO PARTITION for texture {s_Texture} bound by {s_Shader}");
                }
            }

            s_Result.AddRange(s_Names);
            return s_Result;
        }

        /// <summary>The keys nearly all of the databases hold (one in twenty may lack them).</summary>
        private static HashSet<uint> Common(List<IReadOnlySet<uint>> p_Databases, IEnumerable<uint> p_Keys) =>
            p_Keys.Where(p_K => p_Databases.Count(p_D => p_D.Contains(p_K)) * 20 >= p_Databases.Count * 19).ToHashSet();

        /// <summary>Whether a name extends a partition's name, as generated shaders' names do.</summary>
        private static bool NamedAfter(string p_Name, HashSet<string> p_Partitions)
        {
            for (var i = p_Name.IndexOf('/'); i > 0; i = p_Name.IndexOf('/', i + 1))
            {
                if (p_Partitions.Contains(p_Name[..i]))
                    return true;
            }

            for (var i = p_Name.IndexOf("__", StringComparison.Ordinal); i > 0; i = p_Name.IndexOf("__", i + 2, StringComparison.Ordinal))
            {
                if (p_Partitions.Contains(p_Name[..i]))
                    return true;
            }

            return false;
        }
    }
}
