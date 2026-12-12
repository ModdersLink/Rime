using System.Collections.Generic;

namespace RimeLib.Shader
{
    /// <summary>A solution of a shader: the render path it is in, its index among the shader's solutions there, its pixel shader and the vertex shader drawn with it.</summary>
    /// <param name="VertexInputs">What the inputs of the vertex shader hold, by their semantic index.</param>
    public sealed record ShaderSolutionPixel(string RenderPath, int Index, byte[] Bytecode, byte[]? Vertex,
        IReadOnlyDictionary<int, VertexValue?[]> VertexInputs);

    /// <summary>Reads the solutions of this engine's shader databases.</summary>
    public interface IShaderSolutionReader : IEngineInterface
    {
        /// <summary>The solutions of a shader with a pixel shader, in every render path of a shaderdb resource; none where it has no such shader.</summary>
        IReadOnlyList<ShaderSolutionPixel> GetPixelShaders(byte[] p_Database, uint p_Key);

        /// <summary>The shaders of a shaderdb resource with a pixel shader that reads the texture the engine or a material sets by this parameter, by key.</summary>
        IReadOnlySet<uint> GetShadersReading(byte[] p_Database, string p_Parameter);
    }
}
