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

/// <summary>RailRideSegmentData, in Havana.</summary>
public interface IRailRideSegmentData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana.</summary>
	int BlockedTestPathfindingLayer { get; set; }
	/// <summary>In Havana.</summary>
	int EndIndex { get; set; }
	/// <summary>In Havana.</summary>
	float ExternalTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana.</summary>
	bool Looping { get; set; }
	/// <summary>In Havana.</summary>
	int OnReachedCount { get; set; }
	/// <summary>In Havana.</summary>
	float StartDelay { get; set; }
	/// <summary>In Havana.</summary>
	int StartIndex { get; set; }
	/// <summary>In Havana.</summary>
	bool TeleportOnActivate { get; set; }
	/// <summary>In Havana.</summary>
	bool TeleportOnLoop { get; set; }
	/// <summary>In Havana.</summary>
	float WaypointsSpeedScale { get; set; }
}
