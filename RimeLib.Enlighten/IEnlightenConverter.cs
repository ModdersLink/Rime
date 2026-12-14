using System.Collections.Generic;
using RimeLib.Content.Frostbite;
using RimeLib.Frostbite;

namespace RimeLib.Enlighten
{
    /// <summary>A resource an Enlighten resource became in another engine, under its name there.</summary>
    public sealed record ConvertedEnlightenResource(string Name, ResourceType Type, byte[] Data, byte[]? Meta);

    /// <summary>
    /// Converts a level's light probes into another engine. The radiosity itself is left behind: its systems are
    /// built for one version of Enlighten, so the target gets a database of baked light only, as its own levels
    /// without dynamic radiosity have, whose light probes take their light from the static database.
    /// </summary>
    public interface IEnlightenConverter : IEngineInterface
    {
        /// <summary>
        /// The resources an Enlighten resource becomes: the database with a resource for each of its probe sets, or the
        /// static database with the light given; null for a type that is neither.
        /// </summary>
        /// <param name="p_Name">The resource's name in the target, in lower case as bundles keep it.</param>
        /// <param name="p_Light">The light at each probe, in the order the sets have them: four floats for red, green, blue and the sky's visibility each.</param>
        /// <param name="p_Lightmaps">
        /// The meshes lit by a lightmap in place of a probe, null for none: the atlas' width and height, then of each the
        /// GUID of its mesh asset, its transform as placed, and the transform and translation from its lightmap UVs to the atlas.
        /// </param>
        IReadOnlyList<ConvertedEnlightenResource>? Convert(ResourceType p_Type, byte[] p_Data, string p_Name, byte[] p_Light, EngineType p_Target, byte[]? p_Lightmaps = null);
    }
}
