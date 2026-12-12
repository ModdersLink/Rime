using System.Collections.Generic;

namespace RimeLib.Shader
{
    /// <summary>A component of a vertex element, by the element's usage (fb::VertexElementUsage without its prefix).</summary>
    public sealed record VertexValue(string Usage, int Component);

    /// <summary>
    /// An interpolator a translated pixel shader reads besides its target's: the vertex values the source's vertex
    /// shader passes there, null for a component the pixel shader does not read.
    /// </summary>
    /// <param name="Index">Its TEXCOORD index.</param>
    /// <param name="Register">The register it is in.</param>
    public sealed record PassedInterpolator(int Index, int Register, IReadOnlyList<VertexValue?> Values);

    /// <summary>A translated pixel shader, and the interpolators the vertex shader drawn with it has to pass besides its own.</summary>
    public sealed record TranslatedPixelShader(byte[] Bytecode, IReadOnlyList<PassedInterpolator> Passed);
}
