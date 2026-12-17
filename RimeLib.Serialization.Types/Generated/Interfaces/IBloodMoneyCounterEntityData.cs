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

/// <summary>BloodMoneyCounterEntityData, in Havana.</summary>
public interface IBloodMoneyCounterEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana.</summary>
	int CarriablesNeeded { get; set; }
	/// <summary>In Havana.</summary>
	int CashPerCarriable { get; set; }
	/// <summary>In Havana.</summary>
	TeamId CopsTeamId { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> HandfullOfMoneyMesh { get; set; }
	/// <summary>In Havana.</summary>
	string InteractionRestrictionKey { get; set; }
	/// <summary>In Havana.</summary>
	int MaxCarrying { get; set; }
	/// <summary>In Havana.</summary>
	int MaxDroppedTrackersAllowed { get; set; }
	/// <summary>In Havana.</summary>
	float MaxPackingTime { get; set; }
	/// <summary>In Havana.</summary>
	int MaxPlayersHelping { get; set; }
	/// <summary>In Havana.</summary>
	float MinPackingTime { get; set; }
	/// <summary>In Havana.</summary>
	string PackingIconName { get; set; }
	/// <summary>In Havana.</summary>
	float PackingIconPulseTime { get; set; }
	/// <summary>In Havana.</summary>
	string PackingIconText { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef PackingSignal { get; set; }
	/// <summary>In Havana.</summary>
	TeamId RobbersTeamId { get; set; }
	/// <summary>In Havana.</summary>
	float RoundTime { get; set; }
	/// <summary>In Havana.</summary>
	float StatusUpdateTime { get; set; }
}
