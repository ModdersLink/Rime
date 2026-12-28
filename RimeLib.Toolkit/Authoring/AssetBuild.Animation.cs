using RimeLib.Animation.Authoring;
using RimeLib.Content.Frostbite;
using RimeLib.Frostbite;

namespace RimeLib.Toolkit.Authoring;

public static partial class AssetBuild
{
    static AnimationInput AnimationInput(AssetDocument p_Asset) => new(p_Asset.Name, p_Asset.Bones, p_Asset.Clips, p_Asset.Animation);

    /// <summary>The native joints of the asset's bones, which the skin and the bound colliders use.</summary>
    static JointMap Joints(AssetDocument p_Asset, EngineType p_Engine)
    {
        try
        {
            return EngineInterfaceRegistry.Create<IAnimationBuilder>(p_Engine).Joints(p_Asset.Bones);
        }
        catch (InvalidDataException s_Error)
        {
            throw new BuildException(BuildError.InvalidInput, s_Error.Message, Field: "bones");
        }
    }

    /// <summary>The skeleton, animation set and bank of the asset, or none when it has no bones.</summary>
    static AnimationData? Animation(AssetDocument p_Asset, EngineType p_Engine, JointMap? p_Joints)
    {
        var s_Graph = p_Asset.Animation;
        if (s_Graph is { States: null or { Count: 0 }, Transitions.Count: > 0 })
            throw new BuildException(BuildError.InvalidInput, "The animation graph has transitions but no states.", Field: "animation");

        if (p_Asset.Bones.Length == 0)
        {
            if (p_Asset.Clips.Length > 0 || s_Graph is { States.Count: > 0 })
                throw new BuildException(BuildError.InvalidInput, "Clips and an animation graph need the bones they move.", Field: "bones");

            return null;
        }

        AnimationBuild s_Build;
        try
        {
            s_Build = EngineInterfaceRegistry.Create<IAnimationBuilder>(p_Engine).Build(AnimationInput(p_Asset), p_Joints!);
        }
        catch (InvalidDataException s_Error)
        {
            throw new BuildException(BuildError.InvalidInput, s_Error.Message, Field: "animation");
        }

        return EngineInterfaceRegistry.Create<IAssetPartitions>(p_Engine).Animation(p_Asset, s_Build);
    }
}
