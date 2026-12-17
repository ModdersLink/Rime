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

/// <summary>HavanaPreRoundEntityData, in Havana.</summary>
public interface IHavanaPreRoundEntityData : IPreRoundEntityData, IDataBusPeer
{
	/// <summary>In Havana.</summary>
	bool AllowDeployForLateJoin { get; set; }
	/// <summary>In Havana.</summary>
	float CompetitiveGlobalTimer { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana.</summary>
	float GlobalTimer { get; set; }
	/// <summary>In Havana.</summary>
	float LockedInTimer { get; set; }
	/// <summary>In Havana.</summary>
	float QuickGlobalTimer { get; set; }
	/// <summary>In Havana.</summary>
	int ReadyPlayersNeededPerTeam { get; set; }
	/// <summary>In Havana.</summary>
	float RoundStartTimer { get; set; }
	/// <summary>In Havana.</summary>
	float TimerCatchupMultiplier { get; set; }
}
