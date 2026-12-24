using System.Numerics;
using RimeLib.Shader.Frostbite1_5;

namespace RimeLib.Toolkit.Frostbite1_5;

/// <summary>What the shader of a road lays along it.</summary>
internal static class RoadShader
{
    /// <summary>
    /// The texture that repeats most often along the road, and how often for each step of the road's coordinate. Found by a step
    /// of each input of the pixel shader and how far the reads of the textures move.
    /// </summary>
    public static (string Texture, float Repeat)? Along(ShaderDatabase p_Shaders, string p_Shader, Func<string, bool> p_IsColor)
    {
        const int c_Along = 1;
        (string Texture, float Repeat)? s_Best = null;
        foreach (var s_Pass in p_Shaders.Passes(p_Shader))
        {
            var s_Start = Reads(s_Pass, null);
            foreach (var (s_Input, _) in s_Pass.PixelShader.Inputs.Where(p_I => p_I.Value.Usage == ShaderSemantic.TexCoord))
            {
                foreach (var ((s_Sampler, s_From), (_, s_To)) in s_Start.Zip(Reads(s_Pass, (s_Input, c_Along))))
                {
                    var s_Step = s_To - s_From;
                    if (s_Step is { X: 0, Y: > 0 } && s_Step.Y > (s_Best?.Repeat ?? 0) && s_Pass.Textures.TryGetValue(s_Sampler, out var s_Texture) && p_IsColor(s_Texture))
                        s_Best = (s_Texture, s_Step.Y);
                }
            }
        }

        return s_Best;
    }

    private static List<(int Sampler, Vector2 At)> Reads(MaterialPass p_Pass, (int Input, int Part)? p_Step)
    {
        var s_State = p_Pass.PixelShader.CreateState();
        foreach (var (s_Register, s_Value) in p_Pass.Constants)
            s_State.Constants[s_Register] = s_Value;
        if (p_Step is var (s_Input, s_Part))
            s_State.Inputs[s_Input][s_Part] = 1;

        var s_Reads = new List<(int, Vector2)>();
        p_Pass.PixelShader.Run(s_State, (p_Sampler, p_At) =>
        {
            s_Reads.Add((p_Sampler, new Vector2(p_At.X, p_At.Y)));
            return Vector4.One;
        });
        return s_Reads;
    }
}
