using System;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;

namespace RimeLib.Terrain.Resources;

/// <summary>
/// Reads a terrain streaming tree into what a viewer draws: height tiles and layer masks, from the tree
/// itself or from the streamed chunks it names.
/// </summary>
public interface ITerrainSurface : IEngineInterface
{
    /// <summary>False when the tree has no heightfield; problems with parts of it go to the surface's warnings.</summary>
    bool ReadSurface(IResourceObject p_StreamingTree, IEngineMounter p_Mounter, out TerrainSurface? p_Surface);

    /// <summary>The same from a .streamingtree payload and a chunk reader, for a tree that is not mounted, such as a rebuilt one.</summary>
    bool ReadSurface(byte[] p_StreamingTree, Func<GUID, byte[]?> p_ReadChunk, out TerrainSurface? p_Surface);
}
