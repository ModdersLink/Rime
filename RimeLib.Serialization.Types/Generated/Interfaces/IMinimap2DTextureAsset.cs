///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System.Collections.Generic;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.Serialization.Types;

/// <summary>Minimap2DTextureAsset, in Havana, Warsaw.</summary>
public interface IMinimap2DTextureAsset : IAsset
{
	/// <summary>In Havana, Warsaw.</summary>
	bool HasDetailVolumes { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	GUID ImageDataURLChunk { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint ImageDataURLChunkSize { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint LowDetailSkipMips { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint LowestTileResolution { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint OutputSize { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int RootTileIndex { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint SkipMips { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint TextureTileSize { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<IMinimap2DTile> Tiles { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UseMipMappedStaticTile { get; set; }
}
