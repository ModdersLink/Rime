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

/// <summary>WeaponDeployTimeModifier, in Venice.</summary>
public interface IWeaponDeployTimeModifier : IWeaponModifierBase
{
	/// <summary>In Venice.</summary>
	int AltDeployId { get; set; }
	/// <summary>In Venice.</summary>
	float AltDeployTime { get; set; }
	/// <summary>In Venice.</summary>
	float DeployTime { get; set; }
	/// <summary>In Venice.</summary>
	float DisableZoomOnDeployTime { get; set; }
}
