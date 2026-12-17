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

/// <summary>RailRideHeliWaypointData, in Havana, Warsaw.</summary>
public interface IRailRideHeliWaypointData : IWaypointData
{
	/// <summary>In Havana, Warsaw.</summary>
	float BankingScale { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Constraint { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Curvature { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ForcePitch { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec3 ForwardDirection { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool LimitWindToHorizontal { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool PointForward { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float PointToDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int PointToIndex { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Speed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UseVelocityDirection { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float WindNoise { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool WingMode { get; set; }
}
