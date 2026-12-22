using System;
using System.Collections.Generic;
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

        /// <summary>The source engine's converter, which translates its g-buffer pixel shaders.</summary>
        public IShaderDatabaseConverter Converter { get; }

        /// <param name="p_SourceLevel">The source level's partition prefix, whose own databases come first.</param>
        public GBufferShaders(IEngineMounter p_Source, IEngineMounter p_Target, string? p_SourceLevel)
        {
            m_Source = ShaderDatabaseIndex.Get(p_Source);
            m_Target = ShaderDatabaseIndex.Get(p_Target);
            Converter = EngineInterfaceRegistry.Create<IShaderDatabaseConverter>(p_Source.GetEngineType());
            m_SourceLevel = p_SourceLevel?.ToLowerInvariant();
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

                var s_Data = p_D.Load();
                return s_Keys.SelectMany(p_K => m_Target.Builder.GetPixelShaders(s_Data, p_K).Where(p_P => p_P.RenderPath == RenderPath)
                        .DistinctBy(p_P => Convert.ToBase64String(p_P.Bytecode))
                        .Where(p_P => p_P.Outputs == 4 && ShaderTranslation.ReadsLightmap(p_P.Bytecode)).Select(p_P => (Key: p_K, Pixel: p_P)))
                    .ToList();
            }).ToList();
            return s_Found.GroupBy(p_F => p_F.Key).ToDictionary(p_G => p_G.Key, p_G => p_G.Select(p_F => p_F.Pixel).DistinctBy(p_P => Convert.ToBase64String(p_P.Bytecode)).ToList());
        }

        /// <summary>The solution of a source shader to translate onto a target's.</summary>
        public static ShaderSolutionPixel Pick(List<ShaderSolutionPixel> p_Sources) =>
            p_Sources[ShaderTranslation.PickSource(p_Sources.Select(p_P => p_P.Bytecode).ToList())];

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

            if (Source(s_Key.Item1) is not var (_, s_Sources) || s_Sources.Count == 0)
                return m_Translates[s_Key] = true;
            if (Target(s_Key.Item2) is not var (_, s_Templates) || s_Templates.Count == 0)
                return m_Translates[s_Key] = false;

            var s_Source = Pick(s_Sources);
            var s_Taking = s_Templates.AsParallel().Count(p_T => Converter.Translate(s_Source, p_T, out _) != null);
            return m_Translates[s_Key] = 2 * s_Taking > s_Templates.Count;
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

        // The source level's own databases first: another level's holds the shader compiled for its own use, and that
        // compile is not the one this level's materials draw with.
        private (string Database, List<ShaderSolutionPixel> Pixels)? Read(bool p_Source, uint p_Key)
        {
            if (m_Read.TryGetValue((p_Source, p_Key), out var s_Known))
                return s_Known;

            var s_Index = p_Source ? m_Source : m_Target;
            var s_Databases = p_Source && m_SourceLevel != null
                ? s_Index.Databases.OrderBy(p_D => p_D.Name.StartsWith(m_SourceLevel, StringComparison.Ordinal) ? 0 : 1)
                : s_Index.Databases.AsEnumerable();
            foreach (var (s_Name, s_Load, s_Keys, _) in s_Databases)
            {
                if (!s_Keys.Contains(p_Key))
                    continue;

                return m_Read[(p_Source, p_Key)] = (s_Name, s_Index.Builder.GetPixelShaders(Data((s_Index, s_Name), s_Load), p_Key)
                    .Where(p_P => p_P.RenderPath == RenderPath && p_P.Outputs == 4).ToList());
            }

            return m_Read[(p_Source, p_Key)] = null;
        }
    }
}
