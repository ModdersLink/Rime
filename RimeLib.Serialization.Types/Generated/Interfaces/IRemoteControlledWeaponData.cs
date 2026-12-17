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

/// <summary>RemoteControlledWeaponData, in Warsaw.</summary>
public interface IRemoteControlledWeaponData : IWeaponData
{
	/// <summary>In Warsaw.</summary>
	uint CorrectionIntervalTicks { get; set; }
	/// <summary>In Warsaw.</summary>
	float MaxAimAngle { get; set; }
	/// <summary>In Warsaw.</summary>
	float MaxPitchAngle { get; set; }
	/// <summary>In Warsaw.</summary>
	int PitchAction { get; set; }
	/// <summary>In Warsaw.</summary>
	float SensitivityMultiplier { get; set; }
	/// <summary>In Warsaw.</summary>
	int YawAction { get; set; }
}
