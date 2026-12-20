using System.Collections.Generic;

namespace RimeLib.Shader
{
    /// <summary>A component of a vertex element, by the element's usage (fb::VertexElementUsage without its prefix).</summary>
    /// <param name="Integer">Whether it is an integer, which an interpolator holds converted to a float.</param>
    public sealed record VertexValue(string Usage, int Component, bool Integer = false);

    /// <summary>
    /// An interpolator a translated pixel shader reads besides its target's: the vertex values the source's vertex
    /// shader passes there, null for a component the pixel shader does not read.
    /// </summary>
    /// <param name="Index">Its TEXCOORD index.</param>
    /// <param name="Register">The register it is in.</param>
    public sealed record PassedInterpolator(int Index, int Register, IReadOnlyList<VertexValue?> Values);

    /// <summary>A translated pixel shader, and the interpolators the vertex shader drawn with it has to pass besides its own.</summary>
    /// <param name="Textures">The slots it reads the target's lightmaps at, by the slots the target binds them to.</param>
    /// <param name="Samplers">The slot it reads them through, by the target's own.</param>
    public sealed record TranslatedPixelShader(byte[] Bytecode, IReadOnlyList<PassedInterpolator> Passed,
        IReadOnlyDictionary<int, int> Textures, IReadOnlyDictionary<int, int> Samplers);
}
