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

/// <summary>SquadDeployGameModeData, in Warsaw.</summary>
public interface ISquadDeployGameModeData : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	int CommanderCount { get; set; }
	/// <summary>In Warsaw.</summary>
	bool Disabled { get; set; }
	/// <summary>In Warsaw.</summary>
	string Experience { get; set; }
	/// <summary>In Warsaw.</summary>
	SquadDeployGameMode GameMode { get; set; }
	/// <summary>In Warsaw.</summary>
	bool IsGen4Only { get; set; }
}
