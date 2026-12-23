using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite.Core;
using RimeLib.IO;
using RimeLib.Serialization;
using RimeLib.Shader;

namespace RimeLib.Cmd
{
    /// <summary>The g-buffer pixel shaders of a source and a target game's shaders, and which of the one translate onto the other.</summary>
    internal sealed class GBufferShaders
    {
        // The render path translations are made in.
        public const string RenderPath = "ShaderRenderPath_Dx11";

        private readonly ShaderDatabaseIndex m_Source, m_Target;
        private readonly string? m_SourceLevel;
        // The databases read before, and the last few of them in memory: together they are gigabytes.
        private const int c_InMemory = 3;
        private readonly Dictionary<(ShaderDatabaseIndex, string), SpooledBytes> m_Loaded = new();
        private readonly LinkedList<((ShaderDatabaseIndex, string) Key, byte[] Data)> m_InMemory = new();
        private readonly Dictionary<(bool Source, uint Key), (string Database, List<ShaderSolutionPixel> Pixels)?> m_Read = new();
        private readonly Dictionary<(uint Source, uint Template), bool> m_Translates = new();
        private readonly KeptResults m_KeptTranslates, m_KeptPixels;
        // Part of what a kept answer is found by: raise it with a change to how Translate or Pick decide.
        private const int c_TranslatesVersion = 3;

        /// <summary>The source engine's converter, which translates its g-buffer pixel shaders.</summary>
        public IShaderDatabaseConverter Converter { get; }

        /// <param name="p_SourceLevel">The source level's partition prefix, whose own databases come first.</param>
        public GBufferShaders(IEngineMounter p_Source, IEngineMounter p_Target, string? p_SourceLevel)
        {
            m_Source = ShaderDatabaseIndex.Get(p_Source);
            m_Target = ShaderDatabaseIndex.Get(p_Target);
            Converter = EngineInterfaceRegistry.Create<IShaderDatabaseConverter>(p_Source.GetEngineType());
            m_SourceLevel = p_SourceLevel?.ToLowerInvariant();
            m_KeptTranslates = new("translates", Converter.GetType());
            m_KeptPixels = new("shader-solutions", Converter.GetType());
        }

        public static bool Supports(IEngineMounter p_Source, IEngineMounter p_Target) =>
            EngineInterfaceRegistry.IsSupported<IShaderDatabaseBuilder>(p_Source.GetEngineType()) &&
            EngineInterfaceRegistry.IsSupported<IShaderDatabaseBuilder>(p_Target.GetEngineType()) &&
            EngineInterfaceRegistry.IsSupported<IShaderDatabaseConverter>(p_Source.GetEngineType());

        public uint SourceKey(string p_Name) => m_Source.Builder.GetShaderKey(p_Name);

        public uint TargetKey(string p_Name) => m_Target.Builder.GetShaderKey(p_Name);

        /// <summary>A source shader's solutions that write the g-buffer, and the database they are in.</summary>
        public (string Database, List<ShaderSolutionPixel> Pixels)? Source(uint p_Key) => Read(true, p_Key);

        /// <summary>A target shader's solutions that write the g-buffer, and the database they are in.</summary>
        public (string Database, List<ShaderSolutionPixel> Pixels)? Target(uint p_Key) => Read(false, p_Key);

        /// <summary>The lightmapped g-buffer solutions each of the target shaders has in any database, one per pixel shader, as a level's database holds them only for what it lights so.</summary>
        public IReadOnlyDictionary<uint, List<ShaderSolutionPixel>> Lightmapped(IReadOnlySet<uint> p_Keys)
        {
            var s_Found = m_Target.Databases.AsParallel().AsOrdered().WithDegreeOfParallelism(4).SelectMany(p_D =>
            {
                var s_Keys = p_D.Keys.Where(p_Keys.Contains).ToList();
                if (s_Keys.Count == 0)
                    return [];

                var s_Data = new Lazy<byte[]>(p_D.Load);
                return s_Keys.SelectMany(p_K => Kept(m_Target, p_D.Name, p_K, "lightmapped", () => m_Target.Builder.GetPixelShaders(s_Data.Value, p_K)
                        .Where(p_P => p_P.RenderPath == RenderPath).DistinctBy(p_P => Convert.ToBase64String(p_P.Bytecode))
                        .Where(p_P => p_P.Outputs == 4 && ShaderTranslation.ReadsLightmap(p_P.Bytecode))).Select(p_P => (Key: p_K, Pixel: p_P)))
                    .ToList();
            }).ToList();
            return s_Found.GroupBy(p_F => p_F.Key).ToDictionary(p_G => p_G.Key, p_G => p_G.Select(p_F => p_F.Pixel).DistinctBy(p_P => Convert.ToBase64String(p_P.Bytecode)).ToList());
        }

        private readonly Dictionary<(uint, uint), ShaderSolutionPixel> m_Picked = new();

        /// <summary>
        /// The solution of a source shader to translate onto a target's: where most of the target's do not take the usual
        /// one, the one with the same material textures most of them take. A solution lit by probes or drawn instanced
        /// reads values from its vertex shader the target's does not pass, and another of the same surface does not. Where
        /// none of the same textures translates, one with fewer, as a distant one drawn without its normal map, is better
        /// than the target's own material.
        /// </summary>
        public ShaderSolutionPixel Pick(uint p_Source, uint p_Target)
        {
            if (m_Picked.TryGetValue((p_Source, p_Target), out var s_Known))
                return s_Known;

            var s_Sources = Source(p_Source)!.Value.Pixels;
            var s_Templates = Target(p_Target)?.Pixels ?? [];
            var s_Usual = s_Sources[ShaderTranslation.PickSource(s_Sources.Select(p_P => p_P.Bytecode).ToList())];
            var (s_Picked, s_Most) = (s_Usual, Taking(s_Usual, s_Templates));
            if (2 * s_Most <= s_Templates.Count)
            {
                foreach (var s_Alike in s_Sources.DistinctBy(p_P => Convert.ToBase64String(p_P.Bytecode))
                             .Select(p_P => (Pixel: p_P, Left: ShaderTranslation.TexturesLeft(p_P.Bytecode, s_Usual.Bytecode))).Where(p_P => p_P.Left != null)
                             .GroupBy(p_P => p_P.Left, p_P => p_P.Pixel).OrderBy(p_G => p_G.Key).TakeWhile(_ => s_Most == 0 || s_Picked == s_Usual))
                {
                    foreach (var s_Other in s_Alike.TakeWhile(_ => s_Most < s_Templates.Count))
                    {
                        if (Taking(s_Other, s_Templates) is var s_Taking && s_Taking > s_Most)
                            (s_Picked, s_Most) = (s_Other, s_Taking);
                    }

                    if (s_Most > 0)
                        break;
                }
            }

            return m_Picked[(p_Source, p_Target)] = s_Picked;
        }

        /// <summary>How many of the target's solutions take the source's translation.</summary>
        private int Taking(ShaderSolutionPixel p_Source, List<ShaderSolutionPixel> p_Targets) =>
            p_Targets.AsParallel().Count(p_T => Converter.Translate(p_Source, p_T, out _) != null);

        /// <summary>
        /// Whether most of a target shader's g-buffer solutions take the source shader's translation; so does a source that
        /// writes none, which is not translated. The ones that do not draw as the target's own: a diffuse-only shader has a
        /// few solutions that pass the tangents a normal map needs, and drew a flight of stairs white with all the others.
        /// </summary>
        public bool Translates(string p_Source, string p_Target)
        {
            var s_Key = (SourceKey(p_Source), TargetKey(p_Target));
            if (m_Translates.TryGetValue(s_Key, out var s_Known))
                return s_Known;

            // Asked of the two databases as installed, so a kept answer needs neither read.
            var s_Source = DatabaseOf(true, s_Key.Item1)?.Name ?? "";
            var s_Target = DatabaseOf(false, s_Key.Item2)?.Name ?? "";
            var s_Kept = m_KeptTranslates.Get(KeptResults.Inputs(p_Writer =>
            {
                p_Writer.Write(c_TranslatesVersion);
                p_Writer.Write(m_Source.Identity(s_Source));
                p_Writer.Write(s_Source);
                p_Writer.Write(s_Key.Item1);
                p_Writer.Write(m_Target.Identity(s_Target));
                p_Writer.Write(s_Target);
                p_Writer.Write(s_Key.Item2);
            }), () => [(byte)(Translate(s_Key.Item1, s_Key.Item2) ? 1 : 0)]);
            return m_Translates[s_Key] = s_Kept[0] != 0;
        }

        private bool Translate(uint p_Source, uint p_Target)
        {
            if (Source(p_Source) is not var (_, s_Sources) || s_Sources.Count == 0)
                return true;
            if (Target(p_Target) is not var (_, s_Templates) || s_Templates.Count == 0)
                return false;

            return 2 * Taking(Pick(p_Source, p_Target), s_Templates) > s_Templates.Count;
        }

        private byte[] Data((ShaderDatabaseIndex, string) p_Key, Func<byte[]> p_Load)
        {
            var s_Node = m_InMemory.First;
            while (s_Node != null && s_Node.Value.Key != p_Key)
                s_Node = s_Node.Next;

            if (s_Node != null)
            {
                m_InMemory.Remove(s_Node);
            }
            else
            {
                byte[] s_Data;
                if (m_Loaded.TryGetValue(p_Key, out var s_Loaded))
                    s_Data = s_Loaded.ToArray();
                else
                    m_Loaded[p_Key] = new SpooledBytes(s_Data = p_Load());
                s_Node = new((p_Key, s_Data));
                if (m_InMemory.Count == c_InMemory)
                    m_InMemory.RemoveLast();
            }

            m_InMemory.AddFirst(s_Node);
            return s_Node.Value.Data;
        }

        private (string Database, List<ShaderSolutionPixel> Pixels)? Read(bool p_Source, uint p_Key)
        {
            if (m_Read.TryGetValue((p_Source, p_Key), out var s_Known))
                return s_Known;
            if (DatabaseOf(p_Source, p_Key) is not var (s_Name, s_Load))
                return m_Read[(p_Source, p_Key)] = null;

            var s_Index = p_Source ? m_Source : m_Target;
            return m_Read[(p_Source, p_Key)] = (s_Name, Kept(s_Index, s_Name, p_Key, p_Source ? "g-buffer, first targets" : "g-buffer", () => s_Index.Builder.GetPixelShaders(Data((s_Index, s_Name), s_Load), p_Key)
                .Where(p_P => p_P.RenderPath == RenderPath && (p_Source ? Converter.WritesGBuffer(p_P) : p_P.Outputs == 4))));
        }

        private List<ShaderSolutionPixel> Kept(ShaderDatabaseIndex p_Index, string p_Database, uint p_Key, string p_What, Func<IEnumerable<ShaderSolutionPixel>> p_Read)
        {
            using var s_Reader = new BinaryReader(new MemoryStream(m_KeptPixels.Get(KeptResults.Inputs(p_Writer =>
            {
                p_Writer.Write(p_Index.Identity(p_Database));
                p_Writer.Write(p_Database);
                p_Writer.Write(p_Key);
                p_Writer.Write(p_What);
            }), () => KeptResults.Inputs(p_Writer =>
            {
                var s_Pixels = p_Read().ToList();
                p_Writer.Write(s_Pixels.Count);
                foreach (var s_Pixel in s_Pixels)
                    s_Pixel.Write(p_Writer);
            }))));
            return Enumerable.Range(0, s_Reader.ReadInt32()).Select(_ => ShaderSolutionPixel.Read(s_Reader)).ToList();
        }

        // The source level's own databases first: another level's holds the shader compiled for its own use, and that
        // compile is not the one this level's materials draw with.
        private (string Name, Func<byte[]> Load)? DatabaseOf(bool p_Source, uint p_Key)
        {
            var s_Holding = (p_Source ? m_Source : m_Target).Databases.Where(p_D => p_D.Keys.Contains(p_Key));
            if (p_Source && m_SourceLevel != null)
                s_Holding = s_Holding.OrderBy(p_D => p_D.Name.StartsWith(m_SourceLevel, StringComparison.Ordinal) ? 0 : 1);
            return s_Holding.Select(p_D => ((string, Func<byte[]>)?)(p_D.Name, p_D.Load)).FirstOrDefault();
        }
    }
}
