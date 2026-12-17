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

/// <summary>TerrainQuadDecalAtlasTile, in Venice, Warsaw.</summary>
public interface ITerrainQuadDecalAtlasTile : IEbxSerializable
{
	/// <summary>In Venice, Warsaw.</summary>
	bool FlipX { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool FlipY { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint TileCountX { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint TileCountY { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint TileIndexX { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint TileIndexY { get; set; }
}
