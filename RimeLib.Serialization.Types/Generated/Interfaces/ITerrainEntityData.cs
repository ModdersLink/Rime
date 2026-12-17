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

/// <summary>TerrainEntityData, in Havana, Venice, Warsaw.</summary>
public interface ITerrainEntityData : IGamePhysicsEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	ResourceRef DecalsResource { get; set; }
	CtrRef<ITerrainData> TerrainAsset { get; set; }
	bool Visible { get; set; }
}
