using Rime.Serialization.Types;
using ShaderInstancingMethod = Rime.Serialization.Frostbite2_0.ShaderInstancingMethod;
using ShaderRenderMode = Rime.Serialization.Frostbite2_0.ShaderRenderMode;

namespace RimeLib.Shader.Frostbite2_0;

/// <summary>
/// The states Frostbite 2 draws a shader carried from another engine in. The source maps its own state to these
/// enumerations; a shader in any other state is left out.
/// </summary>
public static class CarriedStates
{
    /// <summary>A shader with its own solutions: a see-through surface by default or into the emissive pass, a decal into the g-buffer.</summary>
    public static bool DrawsWhole(ShaderRenderMode p_Mode, bool p_Decal) =>
        p_Mode is ShaderRenderMode.ShaderRenderMode_Default or ShaderRenderMode.ShaderRenderMode_DeferredShadingEmissive ||
        p_Mode == ShaderRenderMode.ShaderRenderMode_DeferredShadingGBufferLayout0 && p_Decal;

    /// <summary>
    /// What is scattered on the terrain: into the g-buffer or the shadows, without bones, instanced by a transform or a
    /// place and scale, each with up to two values after it.
    /// </summary>
    public static bool DrawsScattered(ShaderRenderMode p_Mode, ShaderInstancingMethod p_Instancing, ShaderSkinningMethod p_Skinning) =>
        p_Mode is ShaderRenderMode.ShaderRenderMode_ZOnly or ShaderRenderMode.ShaderRenderMode_DeferredShadingGBufferLayout0 &&
        p_Skinning == ShaderSkinningMethod.ShaderSkinningMethod_None &&
        p_Instancing is ShaderInstancingMethod.ShaderInstancingMethod_ObjectTransform4x3Half
            or ShaderInstancingMethod.ShaderInstancingMethod_ObjectTransform4x3InstanceData4x1Half
            or ShaderInstancingMethod.ShaderInstancingMethod_ObjectTransform4x3InstanceData4x2Half
            or ShaderInstancingMethod.ShaderInstancingMethod_ObjectTranslationScaleHalf
            or ShaderInstancingMethod.ShaderInstancingMethod_ObjectTranslationScaleHalfInstanceData4x1Half
            or ShaderInstancingMethod.ShaderInstancingMethod_ObjectTranslationScaleHalfInstanceData4x2Half;
}
