using System;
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
    public sealed record Result(byte[]? Bytecode, bool LightmapTermMissing, string? Failure);

    /// <param name="p_SourceVertex">The vertex shader drawn with the source, which names the inputs its pixel shader alone does not.</param>
    public static Result Retarget(byte[] p_Source, byte[]? p_SourceVertex, byte[] p_Target, Scales p_Scales)
    {
        try
        {
            var s_SourceContract = ShaderContract.Detect(p_Source);
            var s_TargetContract = ShaderContract.Detect(p_Target);

            var s_Instructions = Disassemble(p_Source);
            s_SourceContract.ClassifyInterpolators(s_Instructions);
            // No meanings: the source has the measured layout, with no input besides it.
            if (p_SourceVertex != null && s_SourceContract.InterpolatorMeanings.Count > 0)
            {
                foreach (var (s_Index, s_Role) in VertexRoles.Read(Disassemble(p_SourceVertex), DxbcSignature.ReadOutput(p_SourceVertex)))
                    if (s_SourceContract.InterpolatorMeanings.ContainsKey(s_Index))
                        s_SourceContract.InterpolatorMeanings[s_Index] = s_Role;
            }

            // A target of no measured layout (a destruction volume's) is named by its own use of its inputs.
            if (s_TargetContract.Interpolators.Any(p_I => s_TargetContract.FieldNameFor(p_I.Index).StartsWith("Interp", StringComparison.Ordinal)))
            {
                s_TargetContract.ClassifyInterpolators(Disassemble(p_Target));
                s_TargetContract.NamedByUse = true;
            }

            var s_Builder = new GraphBuilder(s_SourceContract);
            var s_Graph = s_Builder.Build(s_Instructions, "shader", "shader");
            if (s_Builder.UntranslatedOpcodes.Count > 0 || s_Builder.UnmodelledConstants.Count > 0)
                return Failed("not modelled: " + string.Join(" ", s_Builder.UntranslatedOpcodes.Concat(s_Builder.UnmodelledConstants)));

            // Only the texture registers move between flavours; a constant node's Register is its cbuffer, which
            // both engines keep in the same slots.
            // The translation draws with the source's constants, its sampler states among them, so a texture keeps the
            // source's sampler: the target's numbers them for its own textures.
            var s_Samplers = new System.Collections.Generic.Dictionary<int, int>();
            foreach (var s_Node in s_Graph.Nodes)
            {
                if (s_Node.Kind is not ("Texture" or "NormalMap" or "AlphaCoverage" or "TextureCube" or "Texture3D" or "TextureArray") ||
                    !int.TryParse(s_Node.GetParam("Register"), out var s_Old))
                    continue;

                // A texture keeps its register unless the target's ENGINE uses it (a lightmapped flavour's t1..t4).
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
            return new Result(s_Compiled.Bytecode.Data, s_LightmapTermMissing, null);
        }
        catch (Exception s_Exception)
        {
            // One shader of thousands that the translator trips over keeps its stand-in like any it declines.
            return Failed(s_Exception.Message.Split('\n')[0].Trim());
        }
    }

    private static System.Collections.Generic.List<AsmInstruction> Disassemble(byte[] p_Bytecode)
    {
        using var s_Bytecode = new ShaderBytecode(p_Bytecode);
        return DxbcAsm.Parse(s_Bytecode.Disassemble().Split('\n').Select(p_L => p_L.TrimEnd('\r')));
    }

    private static Result Failed(string p_Reason) => new(null, false, p_Reason);
}
