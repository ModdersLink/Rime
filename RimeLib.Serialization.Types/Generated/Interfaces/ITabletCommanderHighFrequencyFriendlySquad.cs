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

/// <summary>TabletCommanderHighFrequencyFriendlySquad, in Warsaw.</summary>
public interface ITabletCommanderHighFrequencyFriendlySquad : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	bool IsSquadReinforced { get; set; }
	/// <summary>In Warsaw.</summary>
	bool IsSquadWipeProtected { get; set; }
	/// <summary>In Warsaw.</summary>
	float NormalizedSquadScore { get; set; }
	/// <summary>In Warsaw.</summary>
	List<ITabletCommanderNetworkSoldierState> Soldiers { get; set; }
	/// <summary>In Warsaw.</summary>
	SquadId SquadId { get; set; }
}
