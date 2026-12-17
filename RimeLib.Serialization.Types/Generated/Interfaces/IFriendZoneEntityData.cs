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

/// <summary>FriendZoneEntityData, in Havana, Venice, Warsaw.</summary>
public interface IFriendZoneEntityData : IEntityData
{
	int CorpsTimeout { get; set; }
	int CorpsWeight { get; set; }
	bool CountCorpsesForAllTeams { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool Enabled { get; set; }
	int EnemyWeight { get; set; }
	int FriendlyWeight { get; set; }
	bool InitialZoneRandomized { get; set; }
	/// <summary>In Havana.</summary>
	int MinFriendZonesToChooseFrom { get; set; }
}
