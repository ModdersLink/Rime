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

/// <summary>InteractionTypesData, in Venice.</summary>
public interface IInteractionTypesData : IEbxSerializable
{
	/// <summary>In Venice.</summary>
	bool AmmoCrateEntity { get; set; }
	/// <summary>In Venice.</summary>
	bool ExplosionPackEntity { get; set; }
	/// <summary>In Venice.</summary>
	bool InteractionEntity { get; set; }
	/// <summary>In Venice.</summary>
	bool PickupEntity { get; set; }
	/// <summary>In Venice.</summary>
	bool SoldierEntity { get; set; }
	/// <summary>In Venice.</summary>
	bool VehicleEntity { get; set; }
}
