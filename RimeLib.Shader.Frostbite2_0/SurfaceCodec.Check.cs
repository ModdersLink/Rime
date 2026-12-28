using System;
using System.Collections.Generic;
using System.Linq;
using Rime.Serialization.Types;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Shader.Authoring;
using RimeLib.Shader.Frostbite2_0.Frostbite;
using RimeLib.Shader.Frostbite2_0.Frostbite.Solutions;
using ShaderInstancingMethod = Rime.Serialization.Frostbite2_0.ShaderInstancingMethod;
using ShaderRenderMode = Rime.Serialization.Frostbite2_0.ShaderRenderMode;
using ShaderRenderPath = Rime.Serialization.Frostbite2_0.ShaderRenderPath;
using VertexElementUsage = Rime.Serialization.Frostbite2_0.VertexElementUsage;

namespace RimeLib.Shader.Frostbite2_0;

public partial class SurfaceCodec
{
    public static readonly ShaderRenderPath[] DrawPaths = [ShaderRenderPath.ShaderRenderPath_Dx10Plus, ShaderRenderPath.ShaderRenderPath_Dx11];

    // The states MeshRenderer requests for a rigid, skinned or composite mesh: lighting None or LightProbe
    // (LightMap needs baked lightmaps, which an authored asset has none of), DxBuffer instancing when a batch has
    // several instances, and the depth pass.
    public static readonly (ShaderRenderMode Mode, ShaderObjectLighting Lighting, ShaderInstancingMethod Instancing)[] DrawStates =
    [
        (ShaderRenderMode.ShaderRenderMode_DeferredShadingGBufferLayout0, ShaderObjectLighting.ShaderObjectLighting_None, ShaderInstancingMethod.ShaderInstancingMethod_None),
        (ShaderRenderMode.ShaderRenderMode_DeferredShadingGBufferLayout0, ShaderObjectLighting.ShaderObjectLighting_None, ShaderInstancingMethod.ShaderInstancingMethod_DxBuffer),
        (ShaderRenderMode.ShaderRenderMode_DeferredShadingGBufferLayout0, ShaderObjectLighting.ShaderObjectLighting_LightProbe, ShaderInstancingMethod.ShaderInstancingMethod_None),
        (ShaderRenderMode.ShaderRenderMode_DeferredShadingGBufferLayout0, ShaderObjectLighting.ShaderObjectLighting_LightProbe, ShaderInstancingMethod.ShaderInstancingMethod_DxBuffer),
        (ShaderRenderMode.ShaderRenderMode_ZOnly, ShaderObjectLighting.ShaderObjectLighting_None, ShaderInstancingMethod.ShaderInstancingMethod_None),
        (ShaderRenderMode.ShaderRenderMode_ZOnly, ShaderObjectLighting.ShaderObjectLighting_None, ShaderInstancingMethod.ShaderInstancingMethod_DxBuffer)
    ];

    /// <summary>How a subset with a skinning draws: the skinning method MeshRenderer sets, and whether its declaration has bone indices and bone weights.</summary>
    public sealed record SubsetDraw(SubsetSkinning Skinning, ShaderSkinningMethod Method, bool BoneIndices, bool BoneWeights);

    // MeshRenderer draws a skinned subset with its bonesPerVertex as the method, a composite mesh without movable
    // parts with Null, and one with movable parts with Linear1Bone, as Bones1. The other methods have no entry.
    static readonly SubsetDraw[] s_Draws =
    [
        new(SubsetSkinning.None, ShaderSkinningMethod.ShaderSkinningMethod_None, false, false),
        new(SubsetSkinning.Bones1, ShaderSkinningMethod.ShaderSkinningMethod_Linear1Bone, true, true),
        new(SubsetSkinning.Bones2, ShaderSkinningMethod.ShaderSkinningMethod_Linear2Bone, true, true),
        new(SubsetSkinning.Bones4, ShaderSkinningMethod.ShaderSkinningMethod_Linear4Bone, true, true),
        new(SubsetSkinning.StaticParts, ShaderSkinningMethod.ShaderSkinningMethod_Null, true, false),
        new(SubsetSkinning.MovableParts, ShaderSkinningMethod.ShaderSkinningMethod_Linear1Bone, true, false)
    ];

    public int SkinningMethod(SubsetSkinning p_Skinning) => (int)Draw(p_Skinning)!.Method;

    /// <summary>The draw of a skinning, or null when the surfaces cannot draw it.</summary>
    public static SubsetDraw? Draw(SubsetSkinning p_Skinning) => s_Draws.FirstOrDefault(p_D => p_D.Skinning == p_Skinning);

    /// <summary>Why a database's description of a declaration does not fit a skinning; none when it does.</summary>
    public static IEnumerable<string> CheckDeclaration(ShaderDatabase p_Database, SubsetDeclaration p_Declaration)
    {
        var s_Draw = Draw(p_Declaration.Skinning);
        if (s_Draw == null)
        {
            yield return $"skinning {p_Declaration.Skinning} of declaration 0x{p_Declaration.Hash:x8} is not supported";
            yield break;
        }

        var s_Description = p_Database.Declarations.FirstOrDefault(p_D => p_D.Hash == p_Declaration.Hash);
        if (s_Description == null)
        {
            yield return $"{p_Database.RenderPath} does not describe declaration 0x{p_Declaration.Hash:x8}";
            yield break;
        }

        var s_Usages = s_Description.Desc.Elements.Select(p_E => p_E.Usage).ToList();
        var s_BoneIndices = s_Usages.Contains(VertexElementUsage.VertexElementUsage_BoneIndices);
        var s_BoneWeights = s_Usages.Contains(VertexElementUsage.VertexElementUsage_BoneWeights);
        if (s_BoneIndices != s_Draw.BoneIndices || s_BoneWeights != s_Draw.BoneWeights ||
            s_Usages.Contains(VertexElementUsage.VertexElementUsage_BoneIndices2) || s_Usages.Contains(VertexElementUsage.VertexElementUsage_BoneWeights2))
            yield return $"declaration 0x{p_Declaration.Hash:x8} has {(s_BoneIndices ? "" : "no ")}bone indices and {(s_BoneWeights ? "" : "no ")}bone weights, " +
                $"which skinning {p_Declaration.Skinning} does not draw";
    }

    public SurfaceCheck Check(IEngineMounter p_Mounter, SurfaceRequest p_Request)
    {
        var s_Key = RimeLib.Frostbite.Utils.HashQuickLowerCase(p_Request.Surface);
        var s_Databases = new List<string>();
        var s_Problems = new List<string>();

        foreach (var (s_Bundle, s_Name, s_Container) in BundleDatabases(p_Mounter, p_Request.Bundles))
        {
            if (!s_Container.Databases.Values.Any(p_Db => p_Db.ShaderInfos.Any(p_Info => p_Info.Key == s_Key)))
                continue;

            s_Databases.Add($"{s_Bundle}:{s_Name}");
            foreach (var s_Problem in CheckDatabase(s_Container, s_Key, p_Request))
                s_Problems.Add($"{s_Name}: {s_Problem}");
        }

        if (s_Databases.Count == 0)
            s_Problems.Add($"no shader database in {string.Join(", ", p_Request.Bundles)} holds the surface");

        return new SurfaceCheck(s_Databases, s_Problems);
    }

    public IEnumerable<ShaderDatabaseSource> Databases(IEngineMounter p_Mounter, IReadOnlyList<string>? p_Bundles)
    {
        if (p_Bundles == null)
        {
            foreach (var (s_Name, s_Resource) in p_Mounter.GetResources().OrderBy(p_R => p_R.Key, StringComparer.Ordinal))
            {
                if (s_Resource.FirstVariant is { } s_Variant && s_Variant.GetResourceType() == ResourceType.IShaderDatabase)
                    yield return new ShaderDatabaseSource(s_Name.ToLowerInvariant(), null, s_Variant.ReadAll());
            }

            yield break;
        }

        foreach (var s_Bundle in p_Bundles)
        foreach (var (s_Name, s_Type) in p_Mounter.GetResourcesInBundle(s_Bundle))
        {
            if (s_Type != ResourceType.IShaderDatabase || !p_Mounter.TryGetResource(s_Name, out var s_Resource))
                continue;

            if (s_Resource.Variants.FirstOrDefault(p_V => p_V.IsInBundle(s_Bundle)) is { } s_Variant)
                yield return new ShaderDatabaseSource(s_Name, s_Bundle, s_Variant.ReadAll());
        }
    }

    /// <summary>The databases in the bundles, read.</summary>
    IEnumerable<(string Bundle, string Name, ShaderDatabaseContainer Container)> BundleDatabases(IEngineMounter p_Mounter, IReadOnlyList<string> p_Bundles) =>
        Databases(p_Mounter, p_Bundles).Select(p_D => (p_D.Bundle!, p_D.Name, Read(p_D.Data)));

    internal static IEnumerable<string> CheckDatabase(ShaderDatabaseContainer p_Container, uint p_Key, SurfaceRequest p_Request)
    {
        var s_Color = RimeLib.Frostbite.Utils.HashQuickLowerCase(c_ColorParameter);

        foreach (var s_Path in DrawPaths)
        {
            var s_Database = p_Container.Databases.GetValueOrDefault(s_Path);
            var s_Info = s_Database?.ShaderInfos.FirstOrDefault(p_Info => p_Info.Key == p_Key);
            if (s_Info == null)
            {
                yield return $"no {s_Path} entry";
                continue;
            }

            if (s_Info.BoolParameterRequiredMask != 0)
                yield return $"{s_Path} requires bool parameters (mask 0x{s_Info.BoolParameterRequiredMask:x2})";

            foreach (var s_Declaration in p_Request.Declarations.Distinct())
            {
                var s_Problems = CheckDeclaration(s_Database!, s_Declaration).ToList();
                foreach (var s_Problem in s_Problems)
                    yield return $"{s_Path} {s_Problem}";

                if (s_Problems.Count > 0)
                    continue;

                var s_Method = Draw(s_Declaration.Skinning)!.Method;
                foreach (var (s_Mode, s_Lighting, s_Instancing) in DrawStates)
                {
                    var s_State = $"{s_Path} {s_Mode} {s_Lighting} {s_Instancing} {s_Method} declaration 0x{s_Declaration.Hash:x8}";
                    var s_Solution = s_Info.Solutions.FirstOrDefault(p_S => p_S.State.GeometryDeclarationHash == s_Declaration.Hash &&
                        p_S.State.Mode == s_Mode && p_S.State.ObjectLighting == s_Lighting && p_S.State.InstancingMethod == s_Instancing &&
                        p_S.State.SkinningMethod == s_Method);
                    if (s_Solution == null)
                    {
                        yield return $"no solution for {s_State}";
                        continue;
                    }

                    if (s_Solution.StateHash != s_Solution.State.Hash)
                        yield return $"state hash mismatch for {s_State}";

                    foreach (var s_Texture in Constants(s_Solution).SelectMany(p_C => p_C.ExternalTextures).Where(p_T => p_T.Required))
                        yield return $"{s_State} requires texture parameter {s_Texture.Name}";

                    if (s_Mode == ShaderRenderMode.ShaderRenderMode_DeferredShadingGBufferLayout0 &&
                        !Constants(s_Solution).SelectMany(p_C => p_C.ExternalValues).Any(p_V => p_V.Handle == s_Color))
                        yield return $"{s_State} does not read the {c_ColorParameter} parameter";
                }
            }
        }
    }

    static IEnumerable<ShaderConstant> Constants(ShaderSolution p_Solution) =>
        new[] { p_Solution.VertexConstants, p_Solution.PixelConstants }.OfType<ShaderConstant>();
}
