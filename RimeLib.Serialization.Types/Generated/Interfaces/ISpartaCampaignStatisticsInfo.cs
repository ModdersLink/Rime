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

/// <summary>SpartaCampaignStatisticsInfo, in Warsaw.</summary>
public interface ISpartaCampaignStatisticsInfo : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	float AdrenalineKills { get; set; }
	/// <summary>In Warsaw.</summary>
	float Headshots { get; set; }
	/// <summary>In Warsaw.</summary>
	float KillStreaks { get; set; }
	/// <summary>In Warsaw.</summary>
	float Kills { get; set; }
	/// <summary>In Warsaw.</summary>
	float MeleeKills { get; set; }
	/// <summary>In Warsaw.</summary>
	float MultiKills { get; set; }
	/// <summary>In Warsaw.</summary>
	float Score { get; set; }
	/// <summary>In Warsaw.</summary>
	float SquadKills { get; set; }
}
