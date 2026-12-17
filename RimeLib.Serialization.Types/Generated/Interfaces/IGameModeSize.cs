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

/// <summary>GameModeSize, in Havana, Venice, Warsaw.</summary>
public interface IGameModeSize : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	bool AddPlatformToMetaIdentifier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint CommanderCount { get; set; }
	bool ForceSquad { get; set; }
	string MetaIdentifier { get; set; }
	string Name { get; set; }
	uint PlayerCount { get; set; }
	uint RoundsPerMap { get; set; }
	string ShortName { get; set; }
	List<IGameModeTeamSize> Teams { get; set; }
}
