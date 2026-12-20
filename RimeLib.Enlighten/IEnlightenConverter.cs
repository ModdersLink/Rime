using System.Collections.Generic;
using RimeLib.Content.Frostbite;
using RimeLib.Frostbite;

namespace RimeLib.Enlighten
{
    /// <summary>A resource an Enlighten resource became in another engine, under its name there.</summary>
    public sealed record ConvertedEnlightenResource(string Name, ResourceType Type, byte[] Data, byte[]? Meta);

    /// <summary>
    /// Converts a level's indirect light into another engine: either as baked light only, as the target's own levels
    /// without dynamic radiosity have, whose light probes take their light from the static database, or with the
    /// radiosity its own game solves as it runs.
    /// </summary>
    public interface IEnlightenConverter : IEngineInterface
    {
        /// <summary>
        /// The resources an Enlighten resource becomes: the database with a resource for each of its probe sets, or the
        /// static database with the light given; null for a type that is neither. With live radiosity the database comes
        /// with a resource for each of its systems too, the static database is disabled, and the shader database, which
        /// has the colours the light bounces off, is converted as well.
        /// </summary>
        /// <param name="p_Name">The resource's name in the target, in lower case as bundles keep it.</param>
        /// <param name="p_Light">The light at each probe, in the order the sets have them: four floats for red, green, blue and the sky's visibility each.</param>
        /// <param name="p_Lightmaps">
        /// The meshes lit by a lightmap in place of a probe, null for none: the atlas' width and height, then of each the
        /// GUID of its mesh asset, its transform as placed, and the transform and translation from its lightmap UVs to the atlas.
        /// </param>
        /// <param name="p_Live">Whether the radiosity is solved live. Of the lightmaps only the meshes and transforms count then; the source knows where in the atlas they are.</param>
        IReadOnlyList<ConvertedEnlightenResource>? Convert(ResourceType p_Type, byte[] p_Data, string p_Name, byte[] p_Light, EngineType p_Target, byte[]? p_Lightmaps = null, bool p_Live = false);
    }
}
