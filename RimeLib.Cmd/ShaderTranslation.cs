using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using RimeLib.Shader;
using RimeShaderEditor;
using RimeShaderEditor.Emit;

namespace RimeLib.Cmd
{
    /// <summary>
    /// Runs the shader translator (RimeLib.ShaderTranslator) over pairs of a converted shader's g-buffer
    /// pixel shader and a pixel shader of its stand-in: each comes back as the converted shader's maths re-emitted
    /// for the stand-in's contract, compiled, or as nothing where it did not translate.
    /// </summary>
    internal static class ShaderTranslation
    {
        /// <summary>A pair to translate: the source solution, the target pixel shader it is re-emitted for.</summary>
        public sealed record Job(ShaderSolutionPixel Source, byte[] Target);

        /// <summary>A translated pixel shader; LightmapTermMissing when the target binds a lightmap its translation does not write.</summary>
        public sealed record Result(TranslatedPixelShader Shader, bool LightmapTermMissing);

        /// <summary>The elements of a pixel shader's output signature - four for the g-buffer - or -1 where it has none.</summary>
        public static int Outputs(byte[] p_Dxbc)
        {
            if (p_Dxbc.Length < 32 || Encoding.ASCII.GetString(p_Dxbc, 0, 4) != "DXBC")
                return -1;

            var s_Chunks = BitConverter.ToInt32(p_Dxbc, 28);
            for (var i = 0; i < s_Chunks && 32 + 4 * i + 4 <= p_Dxbc.Length; i++)
            {
                var s_Offset = BitConverter.ToInt32(p_Dxbc, 32 + 4 * i);
                if (s_Offset < 0 || s_Offset + 12 > p_Dxbc.Length)
                    continue;

                var s_Tag = Encoding.ASCII.GetString(p_Dxbc, s_Offset, 4);
                if (s_Tag is "OSGN" or "OSG5" or "OSG1")
                    return BitConverter.ToInt32(p_Dxbc, s_Offset + 8);
            }

            return -1;
        }

        /// <summary>Whether a pixel shader samples the engine's lightmaps.</summary>
        public static bool ReadsLightmap(byte[] p_Pixel) =>
            DxbcSignature.ReadResources(p_Pixel).Any(p_R => p_R.IsTexture && p_R.Name.Contains("lightMap", StringComparison.OrdinalIgnoreCase));

        /// <summary>
        /// Which of a shader's g-buffer pixel shaders to translate: the first, or where that one samples the lightmap,
        /// the one with the same material textures that does not. Translated, a lightmap's textures would be taken for the
        /// material's and the light read from them for its glow, which the surface then shows instead of its lighting.
        /// </summary>
        public static int PickSource(IReadOnlyList<byte[]> p_Pixels)
        {
            var s_Textures = p_Pixels.Select(p_P => DxbcSignature.ReadResources(p_P).Where(p_R => p_R.IsTexture).Select(p_R => p_R.Name).ToList()).ToList();
            static bool Lightmap(string p_Name) => p_Name.Contains("lightMap", StringComparison.OrdinalIgnoreCase);
            if (s_Textures.Count == 0 || !s_Textures[0].Any(Lightmap))
                return 0;

            var s_Material = s_Textures[0].Where(p_N => !Lightmap(p_N)).ToHashSet();
            var s_Same = s_Textures.FindIndex(s_Material.SetEquals);
            return System.Math.Max(0, s_Same >= 0 ? s_Same : s_Textures.FindIndex(p_T => !p_T.Any(Lightmap)));
        }

        // Frostbite 2013's materials are authored for its own lighting, on a larger scale than Frostbite 2's:
        // the median SpecularScale of a level's materials is 2.5 against 0.3 over Frostbite 2's own, and
        // SmoothnessScale 2.0 against 1.0. Taken as they are, every surface reflects the sky about eight
        // times as strongly as the target's own do, and the level reads milky white.
        private static readonly ShaderRetargeter.Scales s_Scales = new(Specular: (float)(0.3 / 2.5), Smoothness: (float)(1.0 / 2.0));

        /// <summary>How the reason starts for a shader the translator declines whatever the target is.</summary>
        public const string NotModelled = "not modelled";

        /// <summary>A job's translation, null with the reason where it did not translate.</summary>
        public static Result? Translate(Job p_Job, out string? p_Failure)
        {
            var s_Result = ShaderRetargeter.Retarget(p_Job.Source.Bytecode, p_Job.Source.Vertex,
                p_Job.Source.VertexInputs.ToDictionary(p_I => p_I.Key, p_I => p_I.Value.Select((string, int, bool)? (p_V) => p_V == null ? null : (p_V.Usage, p_V.Component, p_V.Integer)).ToArray()),
                p_Job.Target, s_Scales);
            p_Failure = s_Result.Failure;
            return s_Result.Bytecode == null ? null : new Result(new TranslatedPixelShader(s_Result.Bytecode, s_Result.Passed
                .Select(p_P => new PassedInterpolator(p_P.Index, p_P.Register, p_P.Values.Select(p_V => p_V is var (s_Usage, s_Component, s_Integer) ? new VertexValue(s_Usage, s_Component, s_Integer) : null).ToList()))
                .ToList(), s_Result.Textures, s_Result.Samplers), s_Result.LightmapTermMissing);
        }

        /// <summary>Each job's translation, null where it did not translate; logs how many did and why the others did not.</summary>
        public static IReadOnlyList<Result?> Run(IReadOnlyList<Job> p_Jobs, TextWriter p_Log)
        {
            var s_Results = new Result?[p_Jobs.Count];
            if (p_Jobs.Count == 0)
                return s_Results;

            var s_Failures = new string?[p_Jobs.Count];
            System.Threading.Tasks.Parallel.For(0, p_Jobs.Count, i =>
            {
                s_Results[i] = Translate(p_Jobs[i], out s_Failures[i]);
            });

            p_Log.WriteLine($"Shader translator: {s_Results.Count(p_R => p_R != null)} of {p_Jobs.Count} pixel shader(s) translated.");
            foreach (var s_Failure in s_Failures.OfType<string>().GroupBy(p_F => p_F).OrderByDescending(p_G => p_G.Count()).Take(10))
                p_Log.WriteLine($"  {s_Failure.Count()} {s_Failure.Key}");
            return s_Results;
        }
    }
}
