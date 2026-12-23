using System.Collections.Generic;

namespace RimeLib.Shader
{
    /// <summary>A shader to carry over whole: its name in the target, and its key in the source.</summary>
    /// <param name="Scattered">Whether it draws what is scattered on the terrain, by its solutions for that into the g-buffer and the shadows.</param>
    public sealed record CarriedShader(string Name, uint SourceKey, bool Scattered = false);

    /// <summary>The reflection the source's engine gives its shaders as one of its own values, where the target's engine has no such value.</summary>
    /// <param name="Texture">The level's reflection cube, as named in the target.</param>
    /// <param name="MipCount">Its mips.</param>
    /// <param name="Scale">What it is multiplied by.</param>
    /// <param name="Ambient">The light it reflects where there is none.</param>
    public sealed record SceneReflection(string Texture, int MipCount, float Scale, float Ambient);

    /// <summary>
    /// Shaders carried over whole: the target's shaderdb resource holding them, the states each draws in, by its name in
    /// the target, and the vertex declarations of those states, by hash.
    /// </summary>
    public sealed record CarriedShaders(byte[] Database, IReadOnlyDictionary<string, IReadOnlySet<CarriedState>> States, IReadOnlyDictionary<uint, byte[]> Declarations);

    /// <summary>What a mesh has to match to be drawn: its vertex declaration's hash, and the target's skinning and instancing methods.</summary>
    public readonly record struct CarriedState(uint Declaration, int Skinning, int Instancing);
}
