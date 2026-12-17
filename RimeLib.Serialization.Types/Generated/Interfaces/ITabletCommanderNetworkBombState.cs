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

/// <summary>TabletCommanderNetworkBombState, in Warsaw.</summary>
public interface ITabletCommanderNetworkBombState : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	ITabletCommanderNetworkState NetworkState { get; set; }
	/// <summary>In Warsaw.</summary>
	TeamId TeamId { get; set; }
}
