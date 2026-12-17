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

/// <summary>SpartaEorSquadStats, in Warsaw.</summary>
public interface ISpartaEorSquadStats : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	ushort CompletedOrders { get; set; }
	/// <summary>In Warsaw.</summary>
	ushort Deaths { get; set; }
	/// <summary>In Warsaw.</summary>
	ushort Heals { get; set; }
	/// <summary>In Warsaw.</summary>
	ushort Kills { get; set; }
	/// <summary>In Warsaw.</summary>
	ushort MemberCount { get; set; }
	/// <summary>In Warsaw.</summary>
	string Name { get; set; }
	/// <summary>In Warsaw.</summary>
	ushort ReconSpots { get; set; }
	/// <summary>In Warsaw.</summary>
	ushort Repairs { get; set; }
	/// <summary>In Warsaw.</summary>
	ushort Resupplies { get; set; }
	/// <summary>In Warsaw.</summary>
	ushort Revives { get; set; }
	/// <summary>In Warsaw.</summary>
	float Score { get; set; }
	/// <summary>In Warsaw.</summary>
	ushort SquadId { get; set; }
	/// <summary>In Warsaw.</summary>
	ushort SquadRank { get; set; }
	/// <summary>In Warsaw.</summary>
	ushort TeamId { get; set; }
}
