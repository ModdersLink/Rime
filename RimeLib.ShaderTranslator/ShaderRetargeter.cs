using System;
using System.Collections.Generic;
using System.Linq;
using RimeShaderEditor.Emit;
using RimeShaderEditor.Translate;
using SharpDX.D3DCompiler;

namespace RimeShaderEditor;

/// <summary>
/// Re-emits a compiled pixel shader for another one's contract: its maths, reading the inputs, constants and
/// textures the target's draws give it, compiled. In process, with the disassembler and compiler of Windows' own
/// d3dcompiler_47.dll.
/// </summary>
public static class ShaderRetargeter
{
    /// <summary>
    /// The factors a material's specular and smoothness take when it was authored for another engine's lighting.
    /// </summary>
    public sealed record Scales(float? Specular, float? Smoothness);

    /// <summary>
    /// The shader as bytecode, or null with the reason it does not translate. LightmapTermMissing when the target
    /// binds a lightmap its translation does not write: that would lose the baked light.
    /// </summary>
    /// <param name="Passed">The interpolators the translation reads besides the target's.</param>
    /// <param name="Textures">The slots the target's lightmaps are read at, by the target's own.</param>
    /// <param name="Samplers">The slot the target's lightmap sampler is at, by the target's own.</param>
    public sealed record Result(byte[]? Bytecode, bool LightmapTermMissing, string? Failure, IReadOnlyList<Interpolator> Passed,
        IReadOnlyDictionary<int, int> Textures, IReadOnlyDictionary<int, int> Samplers);

    /// <summary>
    /// An interpolator holding vertex values the target does not pass, as the source's vertex shader packs them: the
    /// usage and component of each, null for a component that is not read.
    /// </summary>
    public sealed record Interpolator(int Index, int Register, (string Usage, int Component, bool Integer)?[] Values);

    // The values of a vertex a target passes in its own way, in world space, or that are no surface's.
    private static readonly string[] s_TargetOwn = ["BoneIndices", "Normal", "Tangent", "Binormal", "BinormalSign", "VisInfo", "RadiosityTexCoord", "InstanceUserData0", "InstanceUserData1"];

    /// <param name="p_SourceVertex">The vertex shader drawn with the source, which names the inputs its pixel shader alone does not.</param>
    /// <param name="p_VertexInputs">The usage and component each component of that shader's inputs holds, by semantic index.</param>
    public static Result Retarget(byte[] p_Source, byte[]? p_SourceVertex, IReadOnlyDictionary<int, (string Usage, int Component, bool Integer)?[]> p_VertexInputs,
        byte[] p_Target, Scales p_Scales)
    {
        try
        {
            var s_SourceContract = ShaderContract.Detect(p_Source);
            var s_TargetContract = ShaderContract.Detect(p_Target);

            var s_Instructions = Disassemble(p_Source);
            s_SourceContract.ClassifyInterpolators(s_Instructions);
            var s_VertexValues = p_SourceVertex == null ? new() : VertexRoles.Values(Disassemble(p_SourceVertex), DxbcSignature.ReadOutput(p_SourceVertex));
            // No meanings: the source has the measured layout, with no input besides it.
            if (s_SourceContract.InterpolatorMeanings.Count > 0)
            {
                foreach (var (s_Index, s_Role) in VertexRoles.Read(s_VertexValues))
                    if (s_SourceContract.InterpolatorMeanings.ContainsKey(s_Index))
                        s_SourceContract.InterpolatorMeanings[s_Index] = s_Role;

                // The first UV set is named by the vertex shader passing it, however the pixel shader reaches its textures.
                if (p_SourceVertex != null)
                {
                    foreach (var s_Index in FirstUvs(s_SourceContract, s_VertexValues, DxbcSignature.ReadInput(p_SourceVertex), p_VertexInputs))
                        s_SourceContract.InterpolatorMeanings[s_Index] = "UvPair";

                    foreach (var (s_Index, s_Read, s_Values) in Held(s_SourceContract, s_VertexValues, DxbcSignature.ReadInput(p_SourceVertex), p_VertexInputs))
                        if (s_Read.Count > 0 && s_Read.All(i => s_Values[i]?.Usage.StartsWith("InstanceUserData", StringComparison.Ordinal) == true))
                            s_SourceContract.InterpolatorMeanings[s_Index] = VertexRoles.InstanceData;
                }
            }

            s_TargetContract.NameByUse(Disassemble(p_Target));

            // What the source's pixel shader reads of the vertex beyond the first UV set, the target's vertex shader is
            // made to pass.
            var s_Passed = p_SourceVertex == null ? new() : Passed(s_SourceContract, s_VertexValues, DxbcSignature.ReadInput(p_SourceVertex), p_VertexInputs);
            var s_Next = s_TargetContract.Interpolators.Where(p_I => !ShaderContract.IsDerived(p_I)).Select(p_I => p_I.Index + 1).DefaultIfEmpty(0).Max();
            foreach (var s_Index in s_Passed.Keys.Order())
            {
                s_TargetContract.Passed[s_Index] = s_Next++;
                // Proven, whatever the source's layout would name it.
                s_SourceContract.Passed[s_Index] = s_Index;
            }

            var s_Builder = new GraphBuilder(s_SourceContract);
            var s_Graph = s_Builder.Build(s_Instructions, "shader", "shader");
            if (s_Builder.UntranslatedOpcodes.Count > 0 || s_Builder.UnmodelledConstants.Count > 0)
                return Failed("not modelled: " + string.Join(" ", s_Builder.UntranslatedOpcodes.Concat(s_Builder.UnmodelledConstants)));

            // Only the texture registers move between flavours; a constant node's Register is its cbuffer, which
            // both engines keep in the same slots.
            // The translation draws with the source's constants, its sampler states among them, so a texture keeps the
            // source's sampler: the target's numbers them for its own textures.
            var s_Samplers = new Dictionary<int, int>();
            static int? Register(Graph.GraphNode p_Node) =>
                p_Node.Kind is "Texture" or "NormalMap" or "AlphaCoverage" or "TextureCube" or "Texture3D" or "TextureArray" &&
                int.TryParse(p_Node.GetParam("Register"), out var s_Register) ? s_Register : null;

            // The lightmaps make way for the source's textures: their place is the target's to bind, the source's the
            // source's constants keep.
            IReadOnlyDictionary<int, int> s_MovedTextures = new Dictionary<int, int>(), s_MovedSamplers = s_MovedTextures;
            if (s_TargetContract.NeedsLightmapTerm)
                (s_MovedTextures, s_MovedSamplers) = s_TargetContract.MoveLightmaps(s_Graph.Nodes.Select(Register).OfType<int>().ToHashSet(), s_SourceContract.SamplerPairs.Values);

            foreach (var s_Node in s_Graph.Nodes)
            {
                if (Register(s_Node) is not { } s_Old)
                    continue;

                // A texture keeps its register unless the target's ENGINE uses it (but for a lightmap, which moved).
                // BF4 binds instanceVectorBuffer at t0, which the remap counts as an engine slot BF3 does not have
                // and so shifted every material texture onto its neighbour.
                var s_New = s_Old;
                if (s_TargetContract.EngineTextures.Any(p_E => p_E.Register == s_Old))
                {
                    s_New = s_TargetContract.RemapRegisterFrom(s_SourceContract, s_Old);
                    if (s_New < 0)
                        s_New = s_Old;
                }

                s_Node.Params["Register"] = s_New.ToString(System.Globalization.CultureInfo.InvariantCulture);
                if (s_SourceContract.SamplerPairs.TryGetValue(s_Old, out var s_Sampler))
                    s_Samplers[s_New] = s_Sampler;
            }

            foreach (var (s_Register, s_Sampler) in s_Samplers)
                s_TargetContract.SamplerPairs[s_Register] = s_Sampler;

            var s_Emit = new HlslEmitter { Contract = s_TargetContract, SpecularScale = p_Scales.Specular, SmoothnessScale = p_Scales.Smoothness }.Emit(s_Graph);
            if (!s_Emit.Ok)
                return Failed("not emitted: " + string.Join("; ", s_Emit.Errors));

            using var s_Compiled = ShaderBytecode.Compile(s_Emit.Hlsl, "main", "ps_5_0", ShaderFlags.OptimizationLevel3);
            if (s_Compiled.Bytecode == null)
                return Failed("not compiled: " + s_Compiled.Message);

            var s_LightmapTermMissing = !s_TargetContract.NeedsLightmapTerm &&
                s_TargetContract.EngineTextures.Any(p_E => p_E.Name.Contains("lightMap", StringComparison.OrdinalIgnoreCase));
            var s_Inputs = DxbcSignature.ReadInput(s_Compiled.Bytecode.Data).Where(p_I => p_I.Semantic.Equals("TEXCOORD", StringComparison.OrdinalIgnoreCase)).ToList();
            return new Result(s_Compiled.Bytecode.Data, s_LightmapTermMissing, null, s_TargetContract.Passed
                .Select(p_P => new Interpolator(p_P.Value, s_Inputs.First(p_I => p_I.Index == p_P.Value).Register, s_Passed[p_P.Key])).ToList(), s_MovedTextures, s_MovedSamplers);
        }
        catch (Exception s_Exception)
        {
            // One shader of thousands that the translator trips over keeps its stand-in like any it declines.
            return Failed(s_Exception.Message.Split('\n')[0].Trim());
        }
    }

    /// <summary>
    /// The source's interpolators whose every component read is a value of the vertex as it is, but for those that are
    /// the first UV set in its place, which every target passes.
    /// </summary>
    private static Dictionary<int, (string Usage, int Component, bool Integer)?[]> Passed(ShaderContract p_Source, IReadOnlyDictionary<int, object?[]> p_Values,
        IEnumerable<SignatureElement> p_VertexSignature, IReadOnlyDictionary<int, (string Usage, int Component, bool Integer)?[]> p_VertexInputs)
    {
        return Held(p_Source, p_Values, p_VertexSignature, p_VertexInputs)
            .Where(p_H => p_H.Read.All(i => p_H.Values[i] is { } s_Value && !s_TargetOwn.Contains(s_Value.Usage)) && !FirstUv(p_H.Values, p_H.Read))
            .ToDictionary(p_H => p_H.Index, p_H => p_H.Values);
    }

    /// <summary>The source's interpolators holding the first UV set in its place.</summary>
    private static IEnumerable<int> FirstUvs(ShaderContract p_Source, IReadOnlyDictionary<int, object?[]> p_Values,
        IEnumerable<SignatureElement> p_VertexSignature, IReadOnlyDictionary<int, (string Usage, int Component, bool Integer)?[]> p_VertexInputs) =>
        Held(p_Source, p_Values, p_VertexSignature, p_VertexInputs).Where(p_H => FirstUv(p_H.Values, p_H.Read)).Select(p_H => p_H.Index);

    private static bool FirstUv((string Usage, int Component, bool Integer)?[] p_Values, IReadOnlyList<int> p_Read) =>
        p_Read.All(i => i < 2 && p_Values[i] == ("TexCoord0", i, false));

    /// <summary>The components the source reads of its interpolators, with the value of the vertex each is, null where it is none as it is.</summary>
    private static IEnumerable<(int Index, IReadOnlyList<int> Read, (string Usage, int Component, bool Integer)?[] Values)> Held(ShaderContract p_Source,
        IReadOnlyDictionary<int, object?[]> p_Values, IEnumerable<SignatureElement> p_VertexSignature, IReadOnlyDictionary<int, (string Usage, int Component, bool Integer)?[]> p_VertexInputs)
    {
        var s_Inputs = p_VertexSignature.Where(p_I => p_I.Semantic.Equals("TEXCOORD", StringComparison.OrdinalIgnoreCase)).ToDictionary(p_I => p_I.Register, p_I => p_I.Index);
        foreach (var s_Interpolator in p_Source.Interpolators.Where(p_I => p_I.UsedMask != 0 && !p_I.IsInteger))
        {
            if (!p_Values.TryGetValue(s_Interpolator.Index, out var s_Values))
                continue;

            var s_Read = Enumerable.Range(0, 4).Where(i => (s_Interpolator.UsedMask >> i & 1) != 0).ToList();
            var s_Passed = new (string Usage, int Component, bool Integer)?[4];
            foreach (var i in s_Read)
                if (s_Values[i] is VertexRoles.InputComponent s_Input && s_Inputs.TryGetValue(s_Input.Register, out var s_Index) && p_VertexInputs.TryGetValue(s_Index, out var s_Held))
                    s_Passed[i] = s_Held[s_Input.Component] is { } s_Value && s_Value.Integer == s_Input.Integer ? s_Value : null;

            yield return (s_Interpolator.Index, s_Read, s_Passed);
        }
    }

    private static List<AsmInstruction> Disassemble(byte[] p_Bytecode)
    {
        using var s_Bytecode = new ShaderBytecode(p_Bytecode);
        return DxbcAsm.Parse(s_Bytecode.Disassemble().Split('\n').Select(p_L => p_L.TrimEnd('\r')));
    }

    private static Result Failed(string p_Reason) => new(null, false, p_Reason, [], new Dictionary<int, int>(), new Dictionary<int, int>());
}
