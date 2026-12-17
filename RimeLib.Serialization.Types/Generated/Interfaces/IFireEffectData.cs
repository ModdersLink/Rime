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

/// <summary>FireEffectData, in Havana, Venice, Warsaw.</summary>
public interface IFireEffectData : IEbxSerializable
{
	bool DisableDuringZoom { get; set; }
	CtrRef<IEffectBlueprint> Effect { get; set; }
	Vec3 Offset { get; set; }
	Vec3 Rotation { get; set; }
	bool StopLoopingEffects { get; set; }
	bool UpdateTransform { get; set; }
	/// <summary>In Havana.</summary>
	bool UseAsMuzzleOffset { get; set; }
	bool UseZoomOffset { get; set; }
	bool UseZoomRotation { get; set; }
	Vec3 ZoomOffset { get; set; }
	Vec3 ZoomRotation { get; set; }
}
