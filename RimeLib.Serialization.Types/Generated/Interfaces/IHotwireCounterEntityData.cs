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

/// <summary>HotwireCounterEntityData, in Havana.</summary>
public interface IHotwireCounterEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana.</summary>
	TeamId CopTeamId { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana.</summary>
	int MinCarsNeededToBleed { get; set; }
	/// <summary>In Havana.</summary>
	TeamId RobberTeamId { get; set; }
	/// <summary>In Havana.</summary>
	bool ShouldCopsDecTix { get; set; }
	/// <summary>In Havana.</summary>
	bool ShouldRobbersDecTix { get; set; }
	/// <summary>In Havana.</summary>
	int TicketBleedPerCar { get; set; }
	/// <summary>In Havana.</summary>
	int Tickets { get; set; }
	/// <summary>In Havana.</summary>
	float TotalRoundTime { get; set; }
}
