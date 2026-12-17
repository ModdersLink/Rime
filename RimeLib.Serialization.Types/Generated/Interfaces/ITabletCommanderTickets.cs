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

/// <summary>TabletCommanderTickets, in Warsaw.</summary>
public interface ITabletCommanderTickets : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	uint EnemyMaxTickets { get; set; }
	/// <summary>In Warsaw.</summary>
	uint EnemyTickets { get; set; }
	/// <summary>In Warsaw.</summary>
	uint FriendMaxTickets { get; set; }
	/// <summary>In Warsaw.</summary>
	uint FriendTickets { get; set; }
}
