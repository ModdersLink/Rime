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

/// <summary>RailRideHeliSegmentData, in Havana, Warsaw.</summary>
public interface IRailRideHeliSegmentData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana, Warsaw.</summary>
	Vec4 EditorColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int EndIndex { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ExternalTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ForceDirectionOnActivate { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ForceSpeedOnActivate { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool Looping { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int NodeIndex1 { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int NodeIndex2 { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int NodeIndex3 { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool OldRailCompatibility { get; set; }
	/// <summary>In Havana.</summary>
	int OnReachedCount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float StartDelay { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int StartIndex { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool TeleportOnActivate { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool TeleportOnLoop { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float WaypointsSpeedScale { get; set; }
}
