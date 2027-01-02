using System.Collections.Generic;
using System.IO;
using RimeLib.Content.Frostbite;
using RimeLib.Frostbite;

namespace RimeLib.Enlighten
{
    /// <summary>A resource an Enlighten resource became in another engine, under its name there.</summary>
    /// <param name="Note">What to tell about it in the log.</param>
    public sealed record ConvertedEnlightenResource(string Name, ResourceType Type, byte[] Data, byte[]? Meta, string? Note = null);

    /// <summary>A mesh the source places: its asset's GUID as 16 bytes, and three rows and a translation.</summary>
    public sealed record PlacedMesh(byte[] Mesh, float[] Transform);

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
        /// <param name="p_Light">The light at each probe, in the order the sets have them: four floats for red, green, blue and the sky's visibility each. Null with live radiosity, which computes it.</param>
        /// <param name="p_Lightmaps">
        /// The meshes lit by a baked lightmap in place of a probe, null for none: the atlas' width and height, then of each the
        /// GUID of its mesh asset, its transform as placed, and the transform and translation from its lightmap UVs to the atlas.
        /// </param>
        /// <param name="p_Live">Whether the radiosity is solved live.</param>
        /// <param name="p_Placed">With live radiosity, the meshes placed that can be lit by its atlas; the source knows which are, and where in it.</param>
        /// <param name="p_Log">Takes a line on what the target has no light for.</param>
        IReadOnlyList<ConvertedEnlightenResource>? Convert(ResourceType p_Type, byte[] p_Data, string p_Name, byte[]? p_Light, EngineType p_Target, byte[]? p_Lightmaps = null, bool p_Live = false,
            IEnumerable<PlacedMesh>? p_Placed = null, TextWriter? p_Log = null);
    }
}
