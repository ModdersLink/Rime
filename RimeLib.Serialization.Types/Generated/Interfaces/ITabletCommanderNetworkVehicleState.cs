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

/// <summary>TabletCommanderNetworkVehicleState, in Warsaw.</summary>
public interface ITabletCommanderNetworkVehicleState : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	uint IconType { get; set; }
	/// <summary>In Warsaw.</summary>
	bool IsFiring { get; set; }
	/// <summary>In Warsaw.</summary>
	ITabletCommanderNetworkState NetworkState { get; set; }
}
