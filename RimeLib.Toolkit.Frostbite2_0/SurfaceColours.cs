using System.Collections.Concurrent;
using System.Numerics;
using Rime.Serialization.Types;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Mesh.Sets;
using RimeLib.Serialization;
using RimeLib.Shader;
using RimeLib.Shader.Compilation;
using RimeLib.Shader.Frostbite2_0;
using RimeLib.Shader.Frostbite2_0.Frostbite;
using RimeLib.Shader.Frostbite2_0.Frostbite.Solutions;
using RimeLib.Shader.Generation;
using RimeLib.Shader.Inspection;
using RimeLib.Texture;
using RimeLib.Texture.Images;
using SharpDX.Direct3D11;
using ShaderGraph = RimeLib.Shader.Inspection.ShaderGraph;
using ShaderProgram = RimeLib.Shader.Compilation.ShaderProgram;
using Vector4 = System.Numerics.Vector4;
using ShaderRenderMode = Rime.Serialization.Frostbite2_0.ShaderRenderMode;

namespace RimeLib.Toolkit.Frostbite2_0;

/// <summary>The shader of a material, and the textures and values by the names that the shader has for them. The first of a name counts.</summary>
public sealed record MaterialValues(string? Shader, IReadOnlyList<ITextureShaderParameter> Textures, IReadOnlyList<IVectorShaderParameter> Vectors, IReadOnlyList<IBoolShaderParameter> Bools);

/// <summary>
/// The colours that surfaces give back. It runs the programs of the deferred pass on random points of each triangle, with the
/// textures and values of the material, so tints, masks and several layers count as in the game.
/// </summary>
public class SurfaceColours(IEngineMounter p_Mounter)
{
    private const float c_PointsPerSquareMeter = 10.0f;
    private const int c_MostPoints = 64;
    private const float c_ViewDistance = 3.0f;

    private readonly Dictionary<string, StoredTexture?> m_Textures = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<byte[], (ShaderProgram Interface, ShaderGraph Graph)> m_Programs = [];

    /// <summary>Why the last material has no colours.</summary>
    public string? Problem { get; private set; }

    /// <summary>The linear colour of each triangle and the share of the surface that is holes, or null if the game does not draw it as a solid surface.</summary>
    /// <param name="p_Places">Where the mesh stands in the level.</param>
    public (Vector3[] Colours, float OpenShare)? Find(SurfaceShaderInfo p_Shader, MaterialValues p_Material, MeshSubsetData p_Subset, IReadOnlyList<Matrix4x4> p_Places)
    {
        var s_Mask = 0;
        for (var i = 0; i < p_Shader.BoolParameterCount; ++i)
        {
            var s_Given = p_Material.Bools.FirstOrDefault(p_Bool => RimeLib.Frostbite.Utils.HashQuickLowerCase(p_Bool.ParameterName) == p_Shader.BoolParameterIds[i]);
            if (s_Given?.Value ?? (p_Shader.BoolParameterDefaultMask >> i & 1) != 0)
                s_Mask |= 1 << i;
        }

        Problem = "not in the deferred pass";
        foreach (var s_Solution in p_Shader.Solutions
                     .Where(p_Solution => p_Solution.State.Mode is ShaderRenderMode.ShaderRenderMode_DeferredShadingGBufferLayout0 or ShaderRenderMode.ShaderRenderMode_DeferredShadingGBufferLayout1)
                     .Where(p_Solution => p_Solution is { VertexPermutation: not null, PixelPermutation: not null })
                     .OrderBy(p_Solution => p_Solution.State.BoolPermutation != s_Mask).ThenBy(p_Solution => p_Solution.State.InstancingMethod).ThenBy(p_Solution => p_Solution.State.Mode))
        {
            if (Run(s_Solution, p_Material, p_Subset, p_Places) is { } s_Found)
                return s_Found;
        }

        return null;
    }

    private (ShaderProgram Interface, ShaderGraph Graph) Program(byte[] p_Bytecode)
    {
        if (!m_Programs.TryGetValue(p_Bytecode, out var s_Program))
            m_Programs.Add(p_Bytecode, s_Program = (ShaderProgram.Read(p_Bytecode), ShaderGraphRecovery.Recover(DxbcInstructions.Read(p_Bytecode))));
        return s_Program;
    }

    private (Vector3[] Colours, float OpenShare)? Run(ShaderSolution p_Solution, MaterialValues p_Material, MeshSubsetData p_Subset, IReadOnlyList<Matrix4x4> p_Places)
    {
        var (s_VertexInterface, s_VertexGraph) = Program(p_Solution.VertexPermutation!.ShaderBytecode);
        var (s_PixelInterface, s_PixelGraph) = Program(p_Solution.PixelPermutation!.ShaderBytecode);

        var s_Inputs = VertexShaderInputs.Read(p_Solution);
        var s_Positions = p_Subset.Positions;

        var s_Colours = new Vector3?[p_Subset.Indices.Length / 3];
        var s_Sizes = new float[s_Colours.Length];
        var s_Solids = new float[s_Colours.Length];
        string? s_Problem = null;

        // Each thread keeps its own, because they remember what does not change from point to point
        (Leaves Vertex, Leaves Pixel, GraphEvaluator.Evaluation VertexRun, GraphEvaluator.Evaluation PixelRun) Start()
        {
            var s_Vertex = new Leaves(this, s_VertexInterface, p_Solution.VertexConstants, p_Solution.VertexPermutation.Constant, p_Material, p_Solution) { Inputs = s_Inputs };
            var s_Pixel = new Leaves(this, s_PixelInterface, p_Solution.PixelConstants, p_Solution.PixelPermutation.Constant, p_Material, p_Solution);
            return (s_Vertex, s_Pixel, new GraphEvaluator.Evaluation(s_VertexInterface, s_VertexGraph, s_Vertex), new GraphEvaluator.Evaluation(s_PixelInterface, s_PixelGraph, s_Pixel));
        }

        Parallel.ForEach(Partitioner.Create(0, System.Math.Max(s_Colours.Length, 1)), Start, (p_Range, p_Loop, _, p_Programs) =>
        {
            var (s_Vertex, s_Pixel, s_VertexRun, s_PixelRun) = p_Programs;
            for (var i = p_Range.Item1; i < System.Math.Min(p_Range.Item2, s_Colours.Length) && !p_Loop.IsStopped; ++i)
            {
                var s_Corners = p_Subset.Indices.AsSpan(i * 3, 3).ToArray();
                var (a, b, c) = (s_Positions[s_Corners[0]], s_Positions[s_Corners[1]], s_Positions[s_Corners[2]]);
                s_Sizes[i] = Vector3.Cross(b - a, c - a).Length() / 2.0f;

                var s_Random = new Random(i);
                var s_Points = (int)System.Math.Clamp(s_Sizes[i] * c_PointsPerSquareMeter, 1.0f, c_MostPoints);
                var (s_Sum, s_Count) = (Vector3.Zero, 0);
                for (var j = 0; j < s_Points; ++j)
                {
                    var (u, v) = (s_Random.NextSingle(), s_Random.NextSingle());
                    if (u + v > 1.0f)
                        (u, v) = (1.0f - u, 1.0f - v);

                    s_Vertex.At = p_Usage => p_Subset.Attributes.TryGetValue(p_Usage, out var s_Values)
                        ? s_Values[s_Corners[0]] * (1.0f - u - v) + s_Values[s_Corners[1]] * u + s_Values[s_Corners[2]] * v
                        : null;

                    // Some shaders look at the place in the world, and some at the angle
                    var s_Place = p_Places[(i + j) % p_Places.Count];
                    var s_Normal = Vector3.TransformNormal((s_Vertex.At(VertexUsage.Normal) ?? Vector4.UnitY).AsVector3(), s_Place);
                    s_Vertex.World = s_Pixel.World = Matrix4x4.Transpose(s_Place);
                    s_Vertex.Camera = s_Pixel.Camera = Vector3.Transform(a * (1.0f - u - v) + b * u + c * v, s_Place) + s_Normal * c_ViewDistance;

                    var s_Passed = s_VertexRun.Run(j, out var s_Failure);
                    s_Pixel.Passed = s_Passed?.Lanes ?? s_Pixel.Passed;
                    var s_Result = s_Passed is null ? null : s_PixelRun.Run(j, out s_Failure);
                    if (s_Result is null || s_Pixel.Missing is not null)
                    {
                        s_Problem = s_Pixel.Missing ?? s_Failure;
                        p_Loop.Stop();
                        return p_Programs;
                    }

                    if (s_Result.Discarded)
                        continue;

                    // The pass writes the square root of the colour. The card makes 0 of a value that is not a number
                    float Channel(char p_Lane)
                    {
                        var s_Root = s_Result.Lanes.TryGetValue($"SV_TARGET1.{p_Lane}", out var s_Value) ? BitConverter.UInt32BitsToSingle(s_Value) : 0.0f;
                        return float.IsNaN(s_Root) ? 0.0f : MathF.Pow(System.Math.Clamp(s_Root, 0.0f, 1.0f), 2.0f);
                    }

                    s_Sum += new Vector3(Channel('x'), Channel('y'), Channel('z'));
                    ++s_Count;
                }

                s_Solids[i] = s_Sizes[i] * s_Count / s_Points;
                s_Colours[i] = s_Count == 0 ? null : s_Sum / s_Count;
            }

            return p_Programs;
        }, _ => { });

        Problem = s_Problem;
        if (s_Problem is not null)
            return null;

        // A triangle of which only holes were met gets the mean of the others
        var s_Solid = s_Solids.Sum();
        var s_Mean = s_Colours.Select((p_Colour, i) => (p_Colour ?? Vector3.Zero) * s_Solids[i]).Aggregate(Vector3.Zero, Vector3.Add) / MathF.Max(s_Solid, float.Epsilon);
        return (Array.ConvertAll(s_Colours, p_Colour => p_Colour ?? s_Mean), 1.0f - s_Solid / MathF.Max(s_Sizes.Sum(), float.Epsilon));
    }

    private StoredTexture? Texture(string p_Name)
    {
        lock (m_Textures)
        {
            if (m_Textures.TryGetValue(p_Name, out var s_Texture))
                return s_Texture;

            s_Texture = p_Mounter.TryGetResource(p_Name, out var s_Resource) && s_Resource.FirstVariant.GetResourceType() == RimeLib.Content.Frostbite.ResourceType.DxTexture
                ? EngineInterfaceRegistry.Create<ITextureConverter>(p_Mounter.GetEngineType()).GetStoredTexture(s_Resource.FirstVariant, p_Mounter)
                : null;
            m_Textures.Add(p_Name, s_Texture);
            return s_Texture;
        }
    }

    /// <summary>What a program reads: the vertex or what the vertex program passed on, its constants, and the textures.</summary>
    private sealed class Leaves(SurfaceColours p_Colours, ShaderProgram p_Interface, ShaderConstant? p_Constants, ShaderConstant p_Shared, MaterialValues p_Material, ShaderSolution p_Solution) : IGraphLeaves
    {
        public IReadOnlyDictionary<int, VertexValue?[]> Inputs = new Dictionary<int, VertexValue?[]>();
        public Func<VertexUsage, Vector4?> At = _ => null;
        public IReadOnlyDictionary<string, uint> Passed = new Dictionary<string, uint>();
        public string? Missing;
        public Matrix4x4 World;
        public Vector3 Camera;

        private readonly ShaderConstant[] m_Blocks = p_Constants is null ? [p_Shared] : [p_Constants, p_Shared];

        // What does not change from point to point, because each point reads it again
        private readonly Dictionary<(ShaderSignatureElement, int), string[]> m_PassedNames = [];
        private readonly Dictionary<(long, long, int), Func<uint>> m_Constants = [];
        private readonly Dictionary<string, Func<IReadOnlyList<float>, float[]>> m_Samples = [];

        public uint? Input(int p_Seed, ShaderSignatureElement p_Element, int p_Component)
        {
            if (p_Interface.Stage == ShaderStage.Pixel)
            {
                if (!m_PassedNames.TryGetValue((p_Element, p_Component), out var s_Names))
                    m_PassedNames.Add((p_Element, p_Component), s_Names = [.. new[] { BitOperations.TrailingZeroCount(p_Element.Mask) + p_Component, p_Component }.Select(p_Lane => $"{p_Element.SemanticName.ToUpperInvariant()}{p_Element.SemanticIndex}.{"xyzw"[p_Lane]}")]);
                return Passed.TryGetValue(s_Names[0], out var s_Passed) || Passed.TryGetValue(s_Names[1], out s_Passed) ? s_Passed
                    : p_Element.SemanticName.Contains("Front", StringComparison.OrdinalIgnoreCase) ? 0xffffffffu : 0u;
            }

            if (p_Element.SystemValue != 0 || Inputs.GetValueOrDefault(p_Element.SemanticIndex)?[BitOperations.TrailingZeroCount(p_Element.Mask) + p_Component] is not { } s_Value)
                return 0u;
            if (!Enum.TryParse<VertexUsage>(s_Value.Usage, out var s_Usage) || s_Usage is VertexUsage.BoneIndices)
                return 0u;

            var s_Number = At(s_Usage)?[s_Value.Component] ?? s_Usage switch
            {
                VertexUsage.WorldTrans1 or VertexUsage.WorldTrans2 or VertexUsage.WorldTrans3 => World[s_Usage - VertexUsage.WorldTrans1, s_Value.Component],
                VertexUsage.Color0 or VertexUsage.Color1 or VertexUsage.BinormalSign => 1.0f,
                VertexUsage.BoneWeights => s_Value.Component == 0 ? 1.0f : 0.0f,
                >= VertexUsage.TexCoord1 and <= VertexUsage.TexCoord7 => At(VertexUsage.TexCoord0)?[s_Value.Component] ?? 0.0f,
                _ => 0.0f,
            };
            return s_Value.Integer ? (uint)s_Number : BitConverter.SingleToUInt32Bits(s_Number);
        }

        public uint? Constant(int p_Seed, long p_Buffer, long p_Element, int p_Lane)
        {
            if (!m_Constants.TryGetValue((p_Buffer, p_Element, p_Lane), out var s_Read))
                m_Constants.Add((p_Buffer, p_Element, p_Lane), s_Read = FindConstant(p_Buffer, p_Element, p_Lane));
            return s_Read();
        }

        private Func<uint> FindConstant(long p_Buffer, long p_Element, int p_Lane)
        {
            static Func<uint> Always(float p_Value) => () => BitConverter.SingleToUInt32Bits(p_Value);
            var s_Name = p_Interface.Resources.FirstOrDefault(p_Resource => p_Resource.Kind == ShaderResourceKind.ConstantBuffer && p_Resource.Register == p_Buffer)?.Name;
            var s_Offset = (int)(16 * p_Element + 4 * p_Lane);
            var s_Buffer = p_Interface.ConstantBuffers.FirstOrDefault(p_Item => p_Item.Name == s_Name);
            var s_Variable = s_Buffer?.Variables.FirstOrDefault(p_Item => p_Item.Offset <= s_Offset && s_Offset < p_Item.Offset + p_Item.Size);
            if (s_Variable?.Name.StartsWith("external_", StringComparison.Ordinal) == true)
            {
                var s_External = s_Variable.Name["external_".Length..];
                var s_Given = p_Material.Vectors.FirstOrDefault(p_Vector => p_Vector.ParameterName.Equals(s_External, StringComparison.OrdinalIgnoreCase))?.Value
                              ?? m_Blocks.SelectMany(p_Block => p_Block.ExternalValues).FirstOrDefault(p_Value => p_Value.Name.Equals(s_External, StringComparison.OrdinalIgnoreCase))?.DefaultValue;
                return Always(s_Given is null ? 0.0f : new Vector4(s_Given.x, s_Given.y, s_Given.z, s_Given.w)[(s_Offset - s_Variable.Offset) / 4 % 4]);
            }

            if (m_Blocks.FirstOrDefault(p_Block => p_Element >= p_Block.ValueConstantsStart && p_Element < p_Block.ValueConstantsStart + p_Block.ValueConstants.Length) is { } s_Block)
            {
                var s_Value = s_Block.ValueConstants[p_Element - s_Block.ValueConstantsStart];
                return Always(new Vector4(s_Value.x, s_Value.y, s_Value.z, s_Value.w)[p_Lane]);
            }

            var s_Row = s_Variable is null ? 0 : (s_Offset - s_Variable.Offset) / 16;
            return s_Variable?.Name switch
            {
                "worldMatrix" => () => BitConverter.SingleToUInt32Bits(World[s_Row, p_Lane]),
                "cameraPos" when p_Lane < 3 => () => BitConverter.SingleToUInt32Bits(Camera[p_Lane]),
                "boneVectors" when s_Row % 3 == p_Lane => Always(1.0f),
                _ => Always(0.0f),
            };
        }

        /// <summary>The texel at a coordinate, or null for the border.</summary>
        private static int? Place(float p_At, int p_Size, TextureAddressMode p_Mode)
        {
            var s_At = p_Mode switch
            {
                TextureAddressMode.Clamp or TextureAddressMode.Border => p_At,
                TextureAddressMode.Mirror => 1.0f - MathF.Abs(p_At - 2.0f * MathF.Floor(p_At / 2.0f) - 1.0f),
                TextureAddressMode.MirrorOnce => MathF.Abs(p_At),
                _ => p_At - MathF.Floor(p_At),
            };
            return p_Mode == TextureAddressMode.Border && (s_At < 0.0f || s_At > 1.0f) ? null : System.Math.Clamp((int)(s_At * p_Size), 0, p_Size - 1);
        }

        public float[]? Load(int p_Seed, GraphNode p_Read, IReadOnlyList<int> p_Address) => [1.0f, 1.0f, 1.0f, 1.0f];

        public float[]? Sample(int p_Seed, GraphNode p_Read, IReadOnlyList<float> p_Coordinate)
        {
            if (!m_Samples.TryGetValue(p_Read.Id, out var s_Sample))
                m_Samples.Add(p_Read.Id, s_Sample = FindSample(p_Read));
            return s_Sample(p_Coordinate);
        }

        private Func<IReadOnlyList<float>, float[]> FindSample(GraphNode p_Read)
        {
            var s_Slot = int.Parse(p_Read.Arguments.First(p_Argument => p_Argument.Pin == "texture").Register![1..]);
            var s_External = m_Blocks.SelectMany(p_Block => p_Block.ExternalTextures).FirstOrDefault(p_Texture => p_Texture.Index == s_Slot);
            var s_Name = m_Blocks.SelectMany(p_Block => p_Block.Textures).FirstOrDefault(p_Texture => p_Texture.Index == s_Slot)?.Name
                         ?? p_Material.Textures.FirstOrDefault(p_Texture => p_Texture.ParameterName.Equals(s_External?.Name, StringComparison.OrdinalIgnoreCase))?.Value.Get()?.Name;
            if (s_Name is null)
            {
                if (s_External is { Required: true })
                    Missing = $"parameter {s_External.Name} has no texture";
                return _ => [1.0f, 1.0f, 1.0f, 1.0f];
            }

            if (p_Colours.Texture(s_Name) is not { } s_Texture)
            {
                if (p_Read.Dimension != "texture2d")
                    return _ => [0.5f, 0.5f, 0.5f, 1.0f];

                Missing = $"cannot read {s_Name}";
                return _ => [1.0f, 1.0f, 1.0f, 1.0f];
            }

            var s_SamplerSlot = p_Read.Arguments.First(p_Argument => p_Argument.Pin == "sampler").Register is { } s_Register ? int.Parse(s_Register[1..]) : -1;
            var s_Sampler = m_Blocks.SelectMany(p_Block => p_Block.Samplers).FirstOrDefault(p_Sampler => p_Sampler.Index == s_SamplerSlot)?.Desc ?? SamplerStateDescription.Default();
            var s_IsSrgb = s_Texture.IsSrgb && (p_Solution.Flags & 2) != 0;
            float Channel(byte p_Value) => s_IsSrgb ? ImageImport.Linear(p_Value / 255.0f) : p_Value / 255.0f;
            return p_Coordinate =>
            {
                if (Place(p_Coordinate[0], s_Texture.Width, s_Sampler.AddressU) is not { } s_X || Place(p_Coordinate[1], s_Texture.Height, s_Sampler.AddressV) is not { } s_Y)
                    return [s_Sampler.BorderColor.R, s_Sampler.BorderColor.G, s_Sampler.BorderColor.B, s_Sampler.BorderColor.A];

                var (s_Blue, s_Green, s_Red, s_Alpha) = s_Texture.ReadTexel(s_X, s_Y);
                return [Channel(s_Red), Channel(s_Green), Channel(s_Blue), s_Alpha / 255.0f];
            };
        }
    }
}
