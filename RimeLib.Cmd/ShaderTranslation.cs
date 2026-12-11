using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using RimeShaderEditor;

namespace RimeLib.Cmd
{
    /// <summary>
    /// Runs the shader translator (RimeLib.ShaderTranslator) over pairs of a converted shader's g-buffer
    /// pixel shader and a pixel shader of its stand-in: each comes back as the converted shader's maths re-emitted
    /// for the stand-in's contract, compiled, or as nothing where it did not translate.
    /// </summary>
    internal static class ShaderTranslation
    {
        /// <summary>A pair to translate: the source pixel shader, the target pixel shader it is re-emitted for.</summary>
        public sealed record Job(byte[] Source, byte[] Target);

        /// <summary>A translated pixel shader; LightmapTermMissing when the target binds a lightmap its translation does not write.</summary>
        public sealed record Result(byte[] Bytecode, bool LightmapTermMissing);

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

        // Frostbite 2013's materials are authored for its own lighting, on a larger scale than Frostbite 2's:
        // the median SpecularScale of a level's materials is 2.5 against 0.3 over Frostbite 2's own, and
        // SmoothnessScale 2.0 against 1.0. Taken as they are, every surface reflects the sky about eight
        // times as strongly as the target's own do, and the level reads milky white.
        private static readonly ShaderRetargeter.Scales s_Scales = new(Specular: (float)(0.3 / 2.5), Smoothness: (float)(1.0 / 2.0));

        /// <summary>Each job's translation, null where it did not translate; logs how many did and why the others did not.</summary>
        public static IReadOnlyList<Result?> Run(IReadOnlyList<Job> p_Jobs, TextWriter p_Log)
        {
            var s_Results = new Result?[p_Jobs.Count];
            if (p_Jobs.Count == 0)
                return s_Results;

            var s_Failures = new string?[p_Jobs.Count];
            System.Threading.Tasks.Parallel.For(0, p_Jobs.Count, i =>
            {
                var s_Result = ShaderRetargeter.Retarget(p_Jobs[i].Source, p_Jobs[i].Target, s_Scales);
                if (s_Result.Bytecode != null)
                    s_Results[i] = new Result(s_Result.Bytecode, s_Result.LightmapTermMissing);
                else
                    s_Failures[i] = s_Result.Failure;
            });

            p_Log.WriteLine($"Shader translator: {s_Results.Count(p_R => p_R != null)} of {p_Jobs.Count} pixel shader(s) translated.");
            foreach (var s_Failure in s_Failures.OfType<string>().GroupBy(p_F => p_F).OrderByDescending(p_G => p_G.Count()).Take(10))
                p_Log.WriteLine($"  {s_Failure.Count()} {s_Failure.Key}");
            return s_Results;
        }
    }
}
