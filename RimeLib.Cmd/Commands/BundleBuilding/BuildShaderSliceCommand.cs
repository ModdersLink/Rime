using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Content.Frostbite;

namespace RimeLib.Cmd.Commands.BundleBuilding
{
    /// <summary>
    /// Builds a shader database holding exactly the named shaders, copied with their solutions from the mounted
    /// databases, and adds the shader partitions it names with their closure. For content loaded next to a level
    /// that lacks a few of its shaders: unlike build_shader_database (a whole level's database, with the engine's and
    /// the terrain's own shaders) a slice carries nothing the level already has. Databases stack and the one
    /// registered last answers a lookup, so a second copy of the engine's or terrain shaders would override the
    /// level's own; a client that loaded a whole other level's database next to MP_007 died during the load.
    /// </summary>
    [CommandDescription("Builds a shader database with exactly the named shaders (a slice), for content next to a level that lacks them.")]
    public class BuildShaderSliceCommand : Command
    {
        [CommandArgument(Description = "The shader database resource to write, e.g. allvehicles/shaderdb.")]
        public string? Name { get; set; }
        [CommandArgument(Description = "The shaders: a comma-separated list, or @<file> with one shader name per line.")]
        public string? Shaders { get; set; }
        [CommandArgument(Description = "Give each shader the solutions of every database that has it, not just the first.", Optional = true)]
        public bool AllSolutions { get; set; }
        [CommandArgument(Description = "The id of the mounted game.", Optional = true)]
        public int Id { get; set; } = 1;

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
            if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Shaders))
            {
                p_Writer.WriteLine("usage: build_shader_slice <name> <shader,shader,...|@file> [all_solutions] [id]");
                return false;
            }

            IEnumerable<string> s_Listed;
            if (Shaders.StartsWith('@'))
            {
                var s_File = Shaders[1..];
                if (!File.Exists(s_File))
                {
                    p_Writer.WriteLine($"No file {s_File}.");
                    return false;
                }
                s_Listed = File.ReadAllLines(s_File);
            }
            else
            {
                s_Listed = Shaders.Split(',');
            }
            var s_Wanted = s_Listed.Select(p_S => p_S.Trim()).Where(p_S => p_S.Length > 0).ToHashSet(StringComparer.OrdinalIgnoreCase);
            if (s_Wanted.Count == 0)
            {
                p_Writer.WriteLine("No shaders named.");
                return false;
            }

            var s_Index = ShaderDatabaseIndex.Get(s_Mounter);
            if (s_Index.Databases.Count == 0)
            {
                p_Writer.WriteLine("No shader databases are mounted.");
                return false;
            }

            // The index's own spelling of each name; a name it does not know is reported, not guessed.
            var s_Known = s_Index.Names.Values.ToHashSet(StringComparer.OrdinalIgnoreCase);
            var s_Spelled = s_Index.Names.Values.Where(s_Wanted.Contains).Distinct(StringComparer.Ordinal)
                .OrderBy(p_N => p_N, StringComparer.Ordinal).ToList();
            foreach (var s_Unknown in s_Wanted.Where(p_W => !s_Known.Contains(p_W)).OrderBy(p_W => p_W, StringComparer.Ordinal))
                p_Writer.WriteLine($"  UNKNOWN {s_Unknown} (no mounted database names it)");
            if (s_Spelled.Count == 0)
                return false;

            var s_Name = Name.ToLowerInvariant();
            var s_Data = s_Index.Builder.Build(s_Index.Databases.Select(p_S => p_S.Load), s_Spelled, AllSolutions, p_Writer, out var s_Missing);
            foreach (var s_Shader in s_Missing)
                p_Writer.WriteLine($"  NO SOURCE {s_Shader}");

            // A mounted shader database's resource meta (the format the engine expects next to the data).
            byte[]? s_Meta = null;
            foreach (var s_Source in s_Index.Databases)
            {
                if (s_Mounter.TryGetResource(s_Source.Name, out var s_Resource) && s_Resource.FirstVariant.TryGetMeta(out s_Meta))
                    break;
            }

            s_BundleContext.RemoveResource(s_Name);
            s_BundleContext.AddGeneratedResource(s_Name, s_Data, ResourceType.IShaderDatabase, s_Meta);

            var s_Partitions = s_BundleContext.GetPartitions().Keys.Select(p_N => p_N.ToLowerInvariant()).ToHashSet();
            var s_ToAdd = s_Spelled.Except(s_Missing).Where(p_N => !s_Partitions.Contains(p_N.ToLowerInvariant())).ToList();
            if (PartitionClosure.Create(s_BundleContext, Id, [], TextWriter.Null) is not { } s_Adder)
            {
                p_Writer.WriteLine($"No game {Id} of this bundle's engine is mounted to add their closure from.");
                return false;
            }
            s_Adder.AddAll(s_ToAdd, p_Writer);

            // The textures the slice's shaders bind (the database names them, not only the shader partitions): the
            // client creates them for every shader it registers, so the slice carries each one no dependency bundle
            // does, the way add_shader_textures does for a level's database.
            var s_Resolver = EngineInterfaceRegistry.Create<RimeLib.Shader.IShaderResolver>(s_Mounter.GetEngineType());
            s_Resolver.Initialize(s_BundleContext.GetResources()[s_Name], s_Mounter);
            var s_Sliced = s_Spelled.Except(s_Missing).ToHashSet(StringComparer.OrdinalIgnoreCase);
            var s_Textures = s_Resolver.GetTexturesByShader()
                .Where(p_S => s_Sliced.Contains(p_S.Key)).SelectMany(p_S => p_S.Value).Select(p_T => p_T.ToLowerInvariant())
                .Where(p_T => !s_BundleContext.GetPartitions().ContainsKey(p_T) && s_Mounter.TryGetPartition(p_T, out _))
                .Distinct().OrderBy(p_T => p_T, StringComparer.Ordinal).ToList();
            s_Adder.AddAll(s_Textures, p_Writer);

            p_Writer.WriteLine($"Built slice '{s_Name}' ({s_Data.Length} bytes): {s_Spelled.Count - s_Missing.Count()} of {s_Wanted.Count} shader(s); " +
                $"added {s_ToAdd.Count} shader partition(s) and {s_Textures.Count} texture(s) they bind with their closure.");
            return s_Missing.Count() == 0 && s_Spelled.Count == s_Wanted.Count;
        }
    }
}
