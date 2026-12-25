using System;
using System.Collections.Generic;
using System.Linq;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Mesh.Sets;
using RimeLib.Serialization.Conversion;
using RimeLib.Shader;
using RimeLib.Toolkit.Conversion;
using Xunit;

namespace RimeLib.Tests.Mesh;

/// <summary>
/// A tree whose trunk a variation draws with another shader than the trunk's own. The target's shaders have solutions for these layouts of it:
/// Bark for 1, Snow, the most alike to the variation's shader, for 2, and Wood for 1 and 2.
/// </summary>
public class ShaderSelectionTest
{
    private static readonly InstanceRef s_Trunk = Shader(1), s_Varied = Shader(2), s_Bark = Shader(11), s_Snow = Shader(12), s_Wood = Shader(13);

    private static readonly VertexElement s_Position = new(VertexUsage.Pos, VertexFormat.Half4, 0, 0), s_Normal = new(VertexUsage.Normal, VertexFormat.Half4, 8, 0);

    /// <summary>By the hash of its declaration: 0 is the source's, which the target has no solutions for.</summary>
    private static readonly VertexLayout[] s_Layouts =
    [
        new([s_Position, s_Normal], 24),
        new([s_Position, s_Normal], 16),
        new([s_Position, s_Normal with { Offset = 12 }], 20),
    ];

    [Fact]
    public void StandsInAgainWhereAVariationWouldNotBeDrawn()
    {
        var s_Choices = ShaderSelection.Choose(Candidates([]));

        Assert.Equal(s_Bark, s_Choices.Picks[s_Trunk].Shader);
        Assert.Equal(s_Wood, s_Choices.Picks[s_Varied].Shader);
        Assert.Empty(s_Choices.Undrawn);
        Assert.Equal(1, s_Choices.VariationDrawn);
        Assert.All(s_Choices.Written.Where(p_S => p_S.Mesh == "tree"), p_S => Assert.Equal(1u, p_S.Declaration));
        // What the shader draws beside it is still drawn.
        Assert.Contains(s_Choices.Written.Single(p_S => p_S.Mesh == "log").Declaration, new[] { 1u, 2u });
    }

    /// <summary>With the shader most alike to it, a variation that shares the trunk's layout stays as it is.</summary>
    [Fact]
    public void KeepsAStandInThatDrawsAll()
    {
        var s_Choices = ShaderSelection.Choose(Candidates([(s_Snow, 1u)]));

        Assert.Equal(s_Snow, s_Choices.Picks[s_Varied].Shader);
        Assert.Empty(s_Choices.Undrawn);
        Assert.Empty(s_Choices.Repicks);
    }

    private static InstanceRef Shader(int p_Number) => new(new GUID(new Guid(p_Number, 0, 0, new byte[8])), new GUID(new Guid(p_Number, 1, 0, new byte[8])));

    private static ShaderCandidates Candidates((InstanceRef Shader, uint Declaration)[] p_Further)
    {
        var s_Codec = new Codec();
        (InstanceRef Shader, uint Declaration)[] s_Solutions = [(s_Bark, 1), (s_Snow, 2), (s_Wood, 1), (s_Wood, 2), .. p_Further];
        var s_Keys = new[] { s_Bark, s_Snow, s_Wood }.ToDictionary(p_S => p_S.Partition, p_S => (uint)Array.IndexOf([s_Bark, s_Snow, s_Wood], p_S));
        var s_Declarations = ShaderDeclarations.Of(
            s_Solutions.GroupBy(p_S => s_Keys[p_S.Shader.Partition]).ToDictionary(p_G => p_G.Key, p_G => p_G.Select(p_S => p_S.Declaration).ToHashSet()),
            s_Solutions.ToDictionary(p_S => (s_Keys[p_S.Shader.Partition], p_S.Declaration), _ => new HashSet<ShaderSolutionMethods> { new(0, 0) }),
            new Dictionary<uint, byte[]> { [1] = [1], [2] = [2] }, [], 0);

        ConvertedSubset Subset(string p_Mesh, InstanceRef p_Shader, bool p_Variation) => new(p_Mesh, 0, 0, p_Shader, new MeshSubsetModel
        {
            MaterialName = "Stem", Elements = s_Layouts[0].Elements, VertexStride = s_Layouts[0].Stride, Streams = [new VertexStream(s_Layouts[0].Stride, VertexClassification.PerVertex)],
            TexCoordRatios = [],
        }, 0, !p_Variation, 0, p_Variation);

        static ShaderParameters Takes(params string[] p_Textures) => ShaderParameters.Of(p_Textures, [], []);
        var s_All = new ShaderStandIns(new Dictionary<InstanceRef, (ShaderParameters, int)>
            { [s_Bark] = (Takes("Diffuse", "Bark"), 1), [s_Snow] = (Takes("Diffuse", "Snow"), 1), [s_Wood] = (Takes("Diffuse", "Wood", "Moss"), 1) });
        return new ShaderCandidates(new SolutionLayouts(() => s_Declarations, p_S => s_Keys.TryGetValue(p_S.Partition, out var s_Key) ? s_Key : null, s_Codec), s_Codec,
            [Subset("tree", s_Trunk, false), Subset("tree", s_Varied, true), Subset("log", s_Varied, false)],
            new Dictionary<InstanceRef, (ShaderParameters, int)> { [s_Trunk] = (Takes("Diffuse", "Bark"), 1), [s_Varied] = (Takes("Diffuse", "Snow"), 1) },
            s_All, _ => s_All, _ => false, s_All.Where(_ => false), _ => false, (_, _) => null, new HashSet<InstanceRef>(), null,
            new Dictionary<string, Dictionary<(int, int), VertexLayout>>());
    }

    /// <summary>A declaration is one byte, the index of its layout and its hash.</summary>
    private sealed class Codec : IMeshSetCodec
    {
        public EngineType[] GetSupportedEngines() => [];
        public int MaxLodCount => 5;
        public IReadOnlyCollection<VertexUsage> Usages => [VertexUsage.Pos, VertexUsage.Normal];
        public int PartMaskSize => 0;
        public (VertexLayout Layout, int MaxPaletteBones)? AuthoredFormat(MeshKind p_Kind, bool p_IsReticle, bool p_HasCover) => null;
        public VertexLayout? DepthFormat(MeshKind p_Kind) => null;
        public MeshSetModel Decode(MeshSetPayload p_Payload) => throw new NotSupportedException();
        public MeshSetPayload Encode(MeshSetModel p_Model, MeshSetPayload? p_Template) => throw new NotSupportedException();
        public uint DeclarationHash(MeshSubsetModel p_Subset) => (uint)Array.IndexOf(s_Layouts, VertexLayout.Of(p_Subset));
        public (IReadOnlyList<VertexElement> Elements, IReadOnlyList<VertexStream> Streams) ReadDeclaration(byte[] p_Declaration) =>
            (s_Layouts[p_Declaration[0]].Elements, [new VertexStream(s_Layouts[p_Declaration[0]].Stride, VertexClassification.PerVertex)]);
    }
}
