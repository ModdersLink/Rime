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

/// <summary>TabletCommanderLoadLevelMessage, in Warsaw.</summary>
public interface ITabletCommanderLoadLevelMessage : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	string CommanderEmblem { get; set; }
	/// <summary>In Warsaw.</summary>
	string CommanderName { get; set; }
	/// <summary>In Warsaw.</summary>
	uint CommanderPlayerId { get; set; }
	/// <summary>In Warsaw.</summary>
	byte CurrentCommanderCount { get; set; }
	/// <summary>In Warsaw.</summary>
	byte CurrentPlayerCount { get; set; }
	/// <summary>In Warsaw.</summary>
	TabletCommanderGameMode GameMode { get; set; }
	/// <summary>In Warsaw.</summary>
	string LevelName { get; set; }
	/// <summary>In Warsaw.</summary>
	List<ITabletCommanderLevolutionMiniMap> LevolutionMiniMaps { get; set; }
	/// <summary>In Warsaw.</summary>
	byte MaxCommanderCount { get; set; }
	/// <summary>In Warsaw.</summary>
	byte MaxPlayerCount { get; set; }
	/// <summary>In Warsaw.</summary>
	uint PreRoundPlayerRequiredCount { get; set; }
	/// <summary>In Warsaw.</summary>
	bool RoundEnded { get; set; }
	/// <summary>In Warsaw.</summary>
	bool RoundInPreRoundState { get; set; }
	/// <summary>In Warsaw.</summary>
	uint RoundTimeLimit { get; set; }
	/// <summary>In Warsaw.</summary>
	float WorldCenterX { get; set; }
	/// <summary>In Warsaw.</summary>
	float WorldCenterY { get; set; }
	/// <summary>In Warsaw.</summary>
	float WorldRotation { get; set; }
	/// <summary>In Warsaw.</summary>
	float WorldSize { get; set; }
}
