using System;
using System.Collections.Generic;
using System.IO;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;

namespace RimeLib.Terrain.Resources;

/// <summary>A resource a terrain resource becomes in another engine, and the chunks it reads its tiles from.</summary>
public sealed record ConvertedTerrainResource(string Name, ResourceType Type, byte[] Data, IReadOnlyList<(GUID Id, byte[] Data)>? Chunks = null);

/// <summary>Converts this engine's terrain resources to another engine's.</summary>
public interface ITerrainConverter : IEngineInterface
{
    /// <summary>
    /// The resources a terrain resource of this engine becomes in the target's, named after the
    /// name it has there; none where the target keeps nothing of it. Tile data the resource keeps in
    /// chunks is read through the mounter. A streaming tree goes through this engine's <see cref="ITerrainCodec"/>,
    /// then the target's <see cref="ITerrainWriter"/>, which makes new chunks.
    /// </summary>
    /// <param name="p_Name">The resource's name in the target, in lower case as bundles keep it.</param>
    /// <param name="p_Materials">A packed material of this engine as the target's.</param>
    IReadOnlyList<ConvertedTerrainResource> Convert(IResourceObject p_Resource, string p_Name, IEngineMounter p_Mounter, EngineType p_Target,
        Func<uint, uint> p_Materials, TextWriter p_Log);
}
