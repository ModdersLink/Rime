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

/// <summary>ScreenSpaceRaytraceComponentData, in Havana.</summary>
public interface IScreenSpaceRaytraceComponentData : IVisualEnvironmentComponentData
{
	/// <summary>In Havana.</summary>
	float BorderFadeLength { get; set; }
	/// <summary>In Havana.</summary>
	float BorderFadeStart { get; set; }
	/// <summary>In Havana.</summary>
	float CameraFadeLength { get; set; }
	/// <summary>In Havana.</summary>
	float CameraFadeStart { get; set; }
	/// <summary>In Havana.</summary>
	float DistanceFadeLength { get; set; }
	/// <summary>In Havana.</summary>
	float DistanceFadeStart { get; set; }
	/// <summary>In Havana.</summary>
	bool Enable { get; set; }
	/// <summary>In Havana.</summary>
	float MirrorFadeLength { get; set; }
	/// <summary>In Havana.</summary>
	float MirrorFadeStart { get; set; }
	/// <summary>In Havana.</summary>
	float OrientationFadeLength { get; set; }
	/// <summary>In Havana.</summary>
	float OrientationFadeStart { get; set; }
	/// <summary>In Havana.</summary>
	Realm Realm { get; set; }
	/// <summary>In Havana.</summary>
	float ScreenFadeLength { get; set; }
	/// <summary>In Havana.</summary>
	float ScreenFadeStart { get; set; }
	/// <summary>In Havana.</summary>
	float ThicknessFadeLength { get; set; }
	/// <summary>In Havana.</summary>
	float ThicknessFadeStart { get; set; }
	/// <summary>In Havana.</summary>
	RaytraceRefinement UseRefinement { get; set; }
}
