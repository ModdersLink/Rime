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

/// <summary>TurretData, in Havana, Venice, Warsaw.</summary>
public interface ITurretData : IDataContainer
{
	/// <summary>In Venice.</summary>
	CtrRef<IAIAimingConstraintsData> AimingConstraints { get; set; }
	/// <summary>In Venice.</summary>
	float FakeShootSpaceMaxDistance { get; set; }
	/// <summary>In Venice.</summary>
	float FakeShootSpaceMinDistance { get; set; }
	/// <summary>In Venice.</summary>
	float PitchP { get; set; }
	/// <summary>In Venice.</summary>
	float YawP { get; set; }
}
