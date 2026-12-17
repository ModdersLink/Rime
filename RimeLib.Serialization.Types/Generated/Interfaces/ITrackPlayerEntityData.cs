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

/// <summary>TrackPlayerEntityData, in Havana, Venice, Warsaw.</summary>
public interface ITrackPlayerEntityData : ISpatialEntityData
{
	bool CheckPlayerAlive { get; set; }
	/// <summary>In Venice.</summary>
	RefArray<IGameObjectData> Components { get; set; }
	bool Enabled { get; set; }
	bool EnforceSharedCombatArea { get; set; }
	bool RandomizeTracker { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool Reset { get; set; }
	/// <summary>In Venice.</summary>
	bool Reseted { get; set; }
	/// <summary>In Venice.</summary>
	sbyte RuntimeComponentCount { get; set; }
	float SnapHeightOffsetY { get; set; }
	bool SnapHeightOnKilledDestroyed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool SnapToExitPointOnVehicleDeath { get; set; }
	bool TrackMultiplePlayers { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	TrackPlayerEntityType TrackPlayerType { get; set; }
	bool UpdateFlagComponent { get; set; }
}
