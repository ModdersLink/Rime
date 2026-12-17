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

/// <summary>ChildComponentData, in Havana, Venice, Warsaw.</summary>
public interface IChildComponentData : IComponentData
{
	LinearTransform AlignTransform { get; set; }
	CtrRef<IAlignmentData> AlignmentSettings { get; set; }
	/// <summary>In Venice.</summary>
	bool AnimatePhysics { get; set; }
	bool EnableAlignToCamera { get; set; }
	/// <summary>In Venice.</summary>
	RefArray<IHealthStateData> HealthStates { get; set; }
	IVehicleHealthZoneData HealthZone { get; set; }
	/// <summary>In Venice.</summary>
	bool IsFragile { get; set; }
	/// <summary>In Venice.</summary>
	bool IsNetworkable { get; set; }
	/// <summary>In Venice.</summary>
	bool IsSupported { get; set; }
	/// <summary>In Venice.</summary>
	bool IsWindow { get; set; }
	CtrRef<IMovingBodyData> MovingBody { get; set; }
	/// <summary>In Venice.</summary>
	RefArray<IPartLinkData> PartLinks { get; set; }
	/// <summary>In Havana.</summary>
	bool ResetRotationOnPlayerExit { get; set; }
	CtrRef<ISoundAsset> SoundEffect { get; set; }
	float SoundEffectStartRpm { get; set; }
	float SoundEffectStopRpm { get; set; }
	bool WorldSpacePositionLock { get; set; }
}
