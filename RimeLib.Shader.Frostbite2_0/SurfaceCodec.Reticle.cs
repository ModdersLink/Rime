using System.Collections.Generic;
using System.Linq;
using fb;
using RimeLib.Content.Mounting;
using RimeLib.Shader.Authoring;
using RimeLib.Shader.Frostbite2_0.Frostbite.Solutions;
using RimeLib.Shader.Inspection;

namespace RimeLib.Shader.Frostbite2_0;

/// <summary>
/// Builds private surfaces for the pictures in sights. The template draws every reticle of BF3 from one texture that is no
/// material parameter. The copies read the diffuse texture of their material there, and keep the template's programs.
/// </summary>
public partial class SurfaceCodec
{
    const string c_ReticleTemplate = "weapons/shaders/scope_hud_preset";
    const string c_ReticleTexture = "Weapons/Textures/Scope_HUD_D";

    // The states MeshRenderer requests for the transparent category of a rigid mesh.
    static readonly (ShaderObjectLighting Lighting, ShaderInstancingMethod Instancing)[] ReticleStates =
    [
        (ShaderObjectLighting.ShaderObjectLighting_None, ShaderInstancingMethod.ShaderInstancingMethod_None),
        (ShaderObjectLighting.ShaderObjectLighting_None, ShaderInstancingMethod.ShaderInstancingMethod_DxBuffer),
        (ShaderObjectLighting.ShaderObjectLighting_LightProbe, ShaderInstancingMethod.ShaderInstancingMethod_None),
        (ShaderObjectLighting.ShaderObjectLighting_LightProbe, ShaderInstancingMethod.ShaderInstancingMethod_DxBuffer)
    ];

    SurfaceDatabase BuildReticle(IEngineMounter p_Mounter, SurfaceDatabaseRequest p_Request)
    {
        var s_Template = FindTemplate(p_Mounter, p_Request, c_ReticleTemplate);
        var s_TemplateKey = GetSurfaceKey(c_ReticleTemplate);
        var s_Hashes = p_Request.Declarations.Select(p_D => p_D.Hash).ToHashSet();

        foreach (var s_Path in DrawPaths)
        {
            var s_Database = s_Template.Container.Databases[s_Path];
            var s_Info = s_Database.ShaderInfos.Single(p_I => p_I.Key == s_TemplateKey);
            var s_Rows = s_Info.SolutionIndices.Where(p_I => IsReticleRow(s_Database.Solutions[p_I], s_Hashes)).ToHashSet();
            if (s_Rows.Count != s_Hashes.Count * ReticleStates.Length)
                throw new BuildException(BuildError.TemplateInvalid,
                    $"Template surface {c_ReticleTemplate} in {s_Template.Bundle} has {s_Rows.Count} of the {s_Hashes.Count * ReticleStates.Length} {s_Path} states that a reticle of declaration {string.Join(", ", s_Hashes.Select(p_H => $"0x{p_H:x8}"))} draws with.");
        }

        var s_Model = Decode(s_Template.Name, s_Template.Container, s_TemplateKey, [])!;
        var s_Variants = new List<VariantEdit>();
        foreach (var s_Variant in s_Model.Variants)
        {
            var s_Row = s_Template.Container.Databases[(ShaderRenderPath)s_Variant.Source.RenderPath].Solutions[s_Variant.Source.Solution];
            if (DrawPaths.Contains((ShaderRenderPath)s_Variant.Source.RenderPath) && IsReticleRow(s_Row, s_Hashes))
                s_Variants.Add(new VariantEdit(s_Variant.Source, PixelBindings: ReticleBindings(s_Variant.Stages.Single(p_S => p_S.Stage == "Pixel"))));
        }

        Encode(s_Template.Container, p_Request.Surfaces.Select(p_S => new SurfaceEdit(GetSurfaceKey(p_S.Name), s_Variants)).ToList()).Serialize(out var s_Data);
        return new SurfaceDatabase(s_Data!, [new SurfaceTemplate("reticle", c_ReticleTemplate, s_Template.Name, s_Template.Bundle,
            $"BF3 profile: the surface of every sight picture, with the material's {c_DiffuseParameter} texture in place of {c_ReticleTexture}")], []);
    }

    static bool IsReticleRow(ShaderSolution p_Row, HashSet<uint> p_Declarations) =>
        p_Declarations.Contains(p_Row.State.GeometryDeclarationHash) && p_Row.State.Mode == ShaderRenderMode.ShaderRenderMode_Default &&
        p_Row.State.SkinningMethod == ShaderSkinningMethod.ShaderSkinningMethod_None &&
        ReticleStates.Contains((p_Row.State.ObjectLighting, p_Row.State.InstancingMethod));

    static List<ShaderBinding> ReticleBindings(StageModel p_Pixel)
    {
        var s_Bindings = p_Pixel.Bindings.ToList();
        var s_Index = s_Bindings.FindIndex(p_B => p_B is { Kind: "texture", Block: "solution", Name: c_ReticleTexture });
        if (s_Index < 0)
            throw new BuildException(BuildError.TemplateInvalid, $"Template surface {c_ReticleTemplate} does not read {c_ReticleTexture}.");

        s_Bindings[s_Index] = s_Bindings[s_Index] with
        {
            Kind = "externalTexture",
            Name = c_DiffuseParameter,
            Fields = new Dictionary<string, string> { ["type"] = s_Bindings[s_Index].Fields!["type"], ["required"] = "False" }
        };
        return s_Bindings;
    }
}
