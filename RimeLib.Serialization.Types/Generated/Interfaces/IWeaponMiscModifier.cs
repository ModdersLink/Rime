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

/// <summary>WeaponMiscModifier, in Havana, Venice, Warsaw.</summary>
public interface IWeaponMiscModifier : IWeaponModifierBase
{
	bool CanBeInSupportedShooting { get; set; }
	bool EnableBreathControl { get; set; }
	bool HoldBoltActionUntilZoomRelease { get; set; }
	bool IsSilenced { get; set; }
	bool UnZoomOnBoltAction { get; set; }
}
