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

/// <summary>LaunchControllerData, in Havana.</summary>
public interface ILaunchControllerData : ILaunchControllerBaseData
{
	/// <summary>In Havana.</summary>
	Vec3 BottomClearRayCastStartOffset { get; set; }
	/// <summary>In Havana.</summary>
	float PlaneDistanceMax { get; set; }
	/// <summary>In Havana.</summary>
	float RayLength { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 TopClearSphereCastCenterOffset { get; set; }
	/// <summary>In Havana.</summary>
	float TopClearSphereCastRadius { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 TopClearSphereCastVector { get; set; }
	/// <summary>In Havana.</summary>
	float VerticalDistanceMax { get; set; }
	/// <summary>In Havana.</summary>
	float VerticalDistanceMin { get; set; }
}
