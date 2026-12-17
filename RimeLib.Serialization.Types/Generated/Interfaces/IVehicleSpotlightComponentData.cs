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

/// <summary>VehicleSpotlightComponentData, in Havana.</summary>
public interface IVehicleSpotlightComponentData : IGameComponentData
{
	/// <summary>In Havana.</summary>
	bool AutoFollowPlayerOnDiscovery { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 FollowPlayerOffset { get; set; }
	/// <summary>In Havana.</summary>
	float LightConeAngle { get; set; }
	/// <summary>In Havana.</summary>
	bool LookForPlayer { get; set; }
	/// <summary>In Havana.</summary>
	float MaxDistance { get; set; }
	/// <summary>In Havana.</summary>
	float MaxSpotTime { get; set; }
	/// <summary>In Havana.</summary>
	IAudioCurve SpotTimeVsDistance { get; set; }
	/// <summary>In Havana.</summary>
	float TimeToSearch { get; set; }
	/// <summary>In Havana.</summary>
	float TimeToStartSearchWhenPlayerIsHidden { get; set; }
}
