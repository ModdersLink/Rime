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

/// <summary>TabletCommanderCommanderSwitchedTeamMessage, in Warsaw.</summary>
public interface ITabletCommanderCommanderSwitchedTeamMessage : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	int EnemyFaction { get; set; }
	/// <summary>In Warsaw.</summary>
	TeamId EnemyTeamId { get; set; }
	/// <summary>In Warsaw.</summary>
	int Faction { get; set; }
	/// <summary>In Warsaw.</summary>
	TeamId TeamId { get; set; }
}
