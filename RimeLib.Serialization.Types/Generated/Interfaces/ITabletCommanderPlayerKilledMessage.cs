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

/// <summary>TabletCommanderPlayerKilledMessage, in Warsaw.</summary>
public interface ITabletCommanderPlayerKilledMessage : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	bool KilledByVehicle { get; set; }
	/// <summary>In Warsaw.</summary>
	uint KillerId { get; set; }
	/// <summary>In Warsaw.</summary>
	uint VictimId { get; set; }
	/// <summary>In Warsaw.</summary>
	string WeaponName { get; set; }
}
