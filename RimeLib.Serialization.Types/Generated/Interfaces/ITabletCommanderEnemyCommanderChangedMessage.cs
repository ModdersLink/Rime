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

/// <summary>TabletCommanderEnemyCommanderChangedMessage, in Warsaw.</summary>
public interface ITabletCommanderEnemyCommanderChangedMessage : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	string CommanderEmblem { get; set; }
	/// <summary>In Warsaw.</summary>
	string CommanderName { get; set; }
	/// <summary>In Warsaw.</summary>
	uint CommanderPlayerId { get; set; }
}
