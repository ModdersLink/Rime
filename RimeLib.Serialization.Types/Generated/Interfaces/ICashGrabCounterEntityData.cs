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

/// <summary>CashGrabCounterEntityData, in Havana.</summary>
public interface ICashGrabCounterEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana.</summary>
	int BountiesNeeded { get; set; }
	/// <summary>In Havana.</summary>
	int CashPerBounty { get; set; }
	/// <summary>In Havana.</summary>
	TeamId CopsTeamId { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana.</summary>
	int MaxDroppedTrackersAllowed { get; set; }
	/// <summary>In Havana.</summary>
	TeamId RobbersTeamId { get; set; }
	/// <summary>In Havana.</summary>
	float RoundTime { get; set; }
}
