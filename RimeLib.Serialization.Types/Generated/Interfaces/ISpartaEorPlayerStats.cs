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

/// <summary>SpartaEorPlayerStats, in Warsaw.</summary>
public interface ISpartaEorPlayerStats : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	ushort Deaths { get; set; }
	/// <summary>In Warsaw.</summary>
	bool IsMe { get; set; }
	/// <summary>In Warsaw.</summary>
	bool IsSquadLeader { get; set; }
	/// <summary>In Warsaw.</summary>
	ushort Kills { get; set; }
	/// <summary>In Warsaw.</summary>
	string Name { get; set; }
	/// <summary>In Warsaw.</summary>
	string Platoon { get; set; }
	/// <summary>In Warsaw.</summary>
	string PlayerId { get; set; }
	/// <summary>In Warsaw.</summary>
	ushort Rank { get; set; }
	/// <summary>In Warsaw.</summary>
	float Score { get; set; }
	/// <summary>In Warsaw.</summary>
	ushort SquadId { get; set; }
	/// <summary>In Warsaw.</summary>
	ushort TeamId { get; set; }
}
