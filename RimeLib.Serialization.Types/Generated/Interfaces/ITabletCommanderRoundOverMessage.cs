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

/// <summary>TabletCommanderRoundOverMessage, in Warsaw.</summary>
public interface ITabletCommanderRoundOverMessage : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	uint EoRTime { get; set; }
	/// <summary>In Warsaw.</summary>
	ITabletCommanderRankProgression RankProgress { get; set; }
	/// <summary>In Warsaw.</summary>
	uint RoundTime { get; set; }
	/// <summary>In Warsaw.</summary>
	TeamId WinningTeam { get; set; }
}
