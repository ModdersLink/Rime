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

/// <summary>PreRoundEntityData, in Havana, Venice, Warsaw.</summary>
public interface IPreRoundEntityData : IEntityData
{
	/// <summary>In Venice.</summary>
	RefArray<IGameObjectData> Components { get; set; }
	bool Enabled { get; set; }
	/// <summary>In Warsaw.</summary>
	bool NeededPlayersReadyCount_TwoTeams { get; set; }
	/// <summary>In Warsaw.</summary>
	bool Ready { get; set; }
	int RoundMaxPlayerCount { get; set; }
	int RoundMinPlayerCount { get; set; }
	/// <summary>In Venice.</summary>
	sbyte RuntimeComponentCount { get; set; }
	/// <summary>In Venice.</summary>
	LinearTransform Transform { get; set; }
}
