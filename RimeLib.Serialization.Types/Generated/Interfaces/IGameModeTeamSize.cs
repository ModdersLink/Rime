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

/// <summary>GameModeTeamSize, in Havana, Venice, Warsaw.</summary>
public interface IGameModeTeamSize : IEbxSerializable
{
	uint PlayerCount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint SquadAutoFillLimit { get; set; }
	uint SquadSize { get; set; }
}
