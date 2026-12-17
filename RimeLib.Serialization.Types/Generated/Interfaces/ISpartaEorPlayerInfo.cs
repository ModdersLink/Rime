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

/// <summary>SpartaEorPlayerInfo, in Warsaw.</summary>
public interface ISpartaEorPlayerInfo : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	string BestGadget { get; set; }
	/// <summary>In Warsaw.</summary>
	uint BestGadgetUses { get; set; }
	/// <summary>In Warsaw.</summary>
	string BestKit { get; set; }
	/// <summary>In Warsaw.</summary>
	string BestVehicle { get; set; }
	/// <summary>In Warsaw.</summary>
	uint BestVehicleKills { get; set; }
	/// <summary>In Warsaw.</summary>
	string BestWeapon { get; set; }
	/// <summary>In Warsaw.</summary>
	uint BestWeaponKills { get; set; }
	/// <summary>In Warsaw.</summary>
	uint CodexScore { get; set; }
	/// <summary>In Warsaw.</summary>
	uint Deaths { get; set; }
	/// <summary>In Warsaw.</summary>
	uint FlagCaptures { get; set; }
	/// <summary>In Warsaw.</summary>
	uint GlobalLength { get; set; }
	/// <summary>In Warsaw.</summary>
	uint GlobalScore { get; set; }
	/// <summary>In Warsaw.</summary>
	uint Kills { get; set; }
	/// <summary>In Warsaw.</summary>
	uint Rank { get; set; }
	/// <summary>In Warsaw.</summary>
	uint RoundLength { get; set; }
	/// <summary>In Warsaw.</summary>
	uint RoundScore { get; set; }
	/// <summary>In Warsaw.</summary>
	uint ScoreBoostBonus { get; set; }
	/// <summary>In Warsaw.</summary>
	uint ScoreRoundBonus { get; set; }
	/// <summary>In Warsaw.</summary>
	uint ScoreTarget { get; set; }
	/// <summary>In Warsaw.</summary>
	uint Skill { get; set; }
	/// <summary>In Warsaw.</summary>
	ushort SquadId { get; set; }
	/// <summary>In Warsaw.</summary>
	ushort TeamId { get; set; }
}
