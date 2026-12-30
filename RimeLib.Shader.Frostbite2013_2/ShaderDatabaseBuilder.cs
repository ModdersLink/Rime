using System;
using System.Collections.Generic;
using System.Reflection;
using Rime.Serialization.Types;
using RimeLib.Frostbite;
using RimeLib.Serialization;
using RimeLib.Shader.Frostbite2013_2.Frostbite;
using BaseContainer = RimeLib.Shader.Frostbite2_0.Frostbite.ShaderDatabaseContainer;
using BaseMerger = RimeLib.Shader.Frostbite2_0.Frostbite.ShaderDatabaseMerger;
using BasePermutation = RimeLib.Shader.Frostbite2_0.Frostbite.Shaders.ShaderPermutation;
using BaseSolution = RimeLib.Shader.Frostbite2_0.Frostbite.Solutions.ShaderSolution;
using BaseState = RimeLib.Shader.Frostbite2_0.Frostbite.Solutions.ShaderSolutionState;
using VertexElementUsage = Rime.Serialization.Frostbite2013_2.VertexElementUsage;

namespace RimeLib.Shader.Frostbite2013_2;

/// <summary>BF3's shader database builder over the version 194 structs.</summary>
public class ShaderDatabaseBuilder : Frostbite2_0.ShaderDatabaseBuilder, IGameInterface
{
    private IContainerTypeResolver m_Types = GameTypes.Default(EngineType.Frostbite2013_2);

    public void UseGame(Assembly p_Types) => m_Types = GameTypes.In(p_Types);

    public Assembly UsedTypes => m_Types.GetType("DataContainer").Assembly;

    public override EngineType[] GetSupportedEngines() => new[] { EngineType.Frostbite2013_2 };

    // mp_siege's main bundle carries the 438 shaders only its sub-worlds draw with.
    public override bool ShipsEveryShader => true;

    protected override BaseContainer CreateContainer() => new ShaderDatabaseContainer();

    protected override BaseMerger CreateMerger(IEnumerable<uint> p_Wanted, bool p_AllSolutions) => new ShaderDatabaseMerger(p_Wanted, p_AllSolutions);

    // The skinning and instancing methods are in the packed fields, which are not decoded.
    protected override ShaderSolutionMethods Methods(BaseState p_State) => new(null, null);

    // The pass, skinning, instancing, lighting and space are bit fields of the packed word, in this engine's numbering.
    // Technique and color scale share its low byte and are not told apart.
    protected override ShaderStateEntry State(BaseState p_State)
    {
        var s_State = (ShaderSolutionState)p_State;
        static string? Name(Enum p_Value) => Enum.IsDefined(p_Value.GetType(), p_Value) ? p_Value.ToString() : null;

        return new ShaderStateEntry(
            s_State.GeometryDeclarationHash,
            s_State.VertexShaderFragmentNameHash,
            s_State.BoolPermutation,
            Name(m_Types.InGame(s_State.RenderMode)),
            Name(s_State.Lighting),
            Name(s_State.Space),
            Name(s_State.Skinning),
            Name(s_State.Instancing),
            null,
            null,
            s_State.OutdoorLightEnable,
            s_State.OutdoorLightShadowmapMethod.ToString(),
            s_State.OutdoorLightShadowmapQuality.ToString(),
            s_State.OutdoorLightTransparencyShadowmapEnable,
            s_State.OutdoorLightMultisampleCount,
            new ShaderPackedState(s_State.PackedState, s_State.PackedFlags, s_State.Quality));
    }

    protected override IReadOnlyDictionary<int, VertexValue?[]> VertexInputs(BaseSolution p_Solution) =>
        Frostbite2_0.VertexShaderInputs.Read(p_Solution, m_Types.GetType("VertexElementUsage"));

    protected override void ClearIndices(BaseSolution p_Solution)
    {
        base.ClearIndices(p_Solution);
        var s_Solution = (ShaderSolution)p_Solution;
        s_Solution.HullPermutationIndex = s_Solution.DomainPermutationIndex = 0;
    }

    protected override IEnumerable<BasePermutation?> StagePermutations(BaseSolution p_Solution)
    {
        var s_Solution = (ShaderSolution)p_Solution;
        return [s_Solution.HullPermutation, s_Solution.DomainPermutation];
    }
}
