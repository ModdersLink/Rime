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

/// <summary>CameraData, in Havana, Venice, Warsaw.</summary>
public interface ICameraData : IGameObjectData
{
	float FadeTime { get; set; }
	float FadeWaitTime { get; set; }
	float NearPlane { get; set; }
	Vec3 OcclusionRayOffset { get; set; }
	float PreFadeTime { get; set; }
	float ShadowViewDistanceScale { get; set; }
	float ShakeFactor { get; set; }
	/// <summary>In Havana.</summary>
	float SoundListenerFov { get; set; }
	float SoundListenerRadius { get; set; }
	float SoundOcclusion { get; set; }
	bool StayFadedWhileStreaming { get; set; }
	CtrRef<IViewFxData> ViewFx { get; set; }
}
