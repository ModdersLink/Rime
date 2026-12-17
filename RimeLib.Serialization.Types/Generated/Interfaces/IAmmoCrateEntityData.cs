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

/// <summary>AmmoCrateEntityData, in Venice.</summary>
public interface IAmmoCrateEntityData : IGameEntityData
{
	/// <summary>In Venice.</summary>
	bool EnableReplenish { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IMapMarkerEntityData> Marker { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IStaticModelEntityData> Model { get; set; }
	/// <summary>In Venice.</summary>
	float Radius { get; set; }
	/// <summary>In Venice.</summary>
	float RefillDelay { get; set; }
}
