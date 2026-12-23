using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RimeLib.Shader;
using RimeLib.Shader.Compilation;

namespace RimeLib.Cmd
{
    /// <summary>
    /// Translates a converted shader's g-buffer pixel shader onto solutions of its stand-in, with the source engine's
    /// <see cref="IShaderDatabaseConverter"/>: each comes back as the converted shader's maths for the stand-in's
    /// interpolators and g-buffer, or as nothing where it did not translate.
    /// </summary>
    internal static class ShaderTranslation
    {
        /// <summary>A pair to translate: the source solution, the target solution it is translated for.</summary>
        public sealed record Job(ShaderSolutionPixel Source, ShaderSolutionPixel Target);

        /// <summary>Whether a pixel shader samples the engine's lightmaps.</summary>
        public static bool ReadsLightmap(byte[] p_Pixel) => Textures(p_Pixel).Any(Lightmap);

        /// <summary>
        /// Which of a shader's g-buffer pixel shaders to translate: the first, or where that one samples the lightmap,
        /// the one with the same material textures that does not. Translated, a lightmap's textures would be taken for the
        /// material's and the light read from them for its glow, which the surface then shows instead of its lighting.
        /// </summary>
        public static int PickSource(IReadOnlyList<byte[]> p_Pixels)
        {
            var s_Textures = p_Pixels.Select(p_P => Textures(p_P).ToList()).ToList();
            if (s_Textures.Count == 0 || !s_Textures[0].Any(Lightmap))
                return 0;

            var s_Material = s_Textures[0].Where(p_N => !Lightmap(p_N)).ToHashSet();
            var s_Same = s_Textures.FindIndex(s_Material.SetEquals);
            return System.Math.Max(0, s_Same >= 0 ? s_Same : s_Textures.FindIndex(p_T => !p_T.Any(Lightmap)));
        }

        /// <summary>How many of the material's textures another pixel shader of it leaves out; null for one that samples others, a lightmap or none.</summary>
        public static int? TexturesLeft(byte[] p_Pixel, byte[] p_Material)
        {
            var s_Textures = Textures(p_Pixel).ToHashSet();
            var s_Material = Textures(p_Material).Where(p_N => !Lightmap(p_N)).ToHashSet();
            return s_Textures.IsSubsetOf(s_Material) && (s_Textures.Count > 0 || s_Material.Count == 0) ? s_Material.Count - s_Textures.Count : null;
        }

        private static IEnumerable<string> Textures(byte[] p_Pixel) =>
            ShaderProgram.Read(p_Pixel).Resources.Where(p_R => p_R.Kind == ShaderResourceKind.Texture).Select(p_R => p_R.Name ?? "");

        private static bool Lightmap(string p_Name) => p_Name.Contains("lightMap", StringComparison.OrdinalIgnoreCase);

        /// <summary>Each job's translation, null where it did not translate; logs how many did and why the others did not.</summary>
        public static IReadOnlyList<TranslatedPixelShader?> Run(IShaderDatabaseConverter p_Converter, IReadOnlyList<Job> p_Jobs, TextWriter p_Log)
        {
            var s_Results = new TranslatedPixelShader?[p_Jobs.Count];
            if (p_Jobs.Count == 0)
                return s_Results;

            var s_Failures = new string?[p_Jobs.Count];
            System.Threading.Tasks.Parallel.For(0, p_Jobs.Count, i =>
            {
                s_Results[i] = p_Converter.Translate(p_Jobs[i].Source, p_Jobs[i].Target, out s_Failures[i]);
            });

            p_Log.WriteLine($"Shader translator: {s_Results.Count(p_R => p_R != null)} of {p_Jobs.Count} pixel shader(s) translated.");
            foreach (var s_Failure in s_Failures.OfType<string>().GroupBy(p_F => p_F).OrderByDescending(p_G => p_G.Count()).Take(10))
                p_Log.WriteLine($"  {s_Failure.Count()} {s_Failure.Key}");
            return s_Results;
        }
    }
}
