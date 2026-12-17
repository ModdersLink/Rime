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

/// <summary>DecalAtlasTile, in Havana, Venice, Warsaw.</summary>
public interface IDecalAtlasTile : IEbxSerializable
{
	bool FlipX { get; set; }
	bool FlipY { get; set; }
	float TileCountX { get; set; }
	float TileCountY { get; set; }
	float TileIndexX { get; set; }
	float TileIndexY { get; set; }
}
