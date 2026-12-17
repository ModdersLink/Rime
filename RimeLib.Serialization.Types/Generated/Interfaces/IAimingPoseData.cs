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

/// <summary>AimingPoseData, in Havana, Venice, Warsaw.</summary>
public interface IAimingPoseData : IEbxSerializable
{
	float AimSteadiness { get; set; }
	float MaximumPitch { get; set; }
	float MinimumPitch { get; set; }
	float RecoilMultiplier { get; set; }
	float SpeedMultiplier { get; set; }
	float TargetingFov { get; set; }
}
