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

/// <summary>TabletCommanderPlayerData, in Warsaw.</summary>
public interface ITabletCommanderPlayerData : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	uint Id { get; set; }
	/// <summary>In Warsaw.</summary>
	bool IsAlive { get; set; }
	/// <summary>In Warsaw.</summary>
	bool IsSquadLeader { get; set; }
	/// <summary>In Warsaw.</summary>
	string Name { get; set; }
	/// <summary>In Warsaw.</summary>
	byte SoldierKit { get; set; }
	/// <summary>In Warsaw.</summary>
	SquadId SquadId { get; set; }
	/// <summary>In Warsaw.</summary>
	TeamId TeamId { get; set; }
	/// <summary>In Warsaw.</summary>
	byte VoiceSlot { get; set; }
	/// <summary>In Warsaw.</summary>
	ulong XboxUserId { get; set; }
}
