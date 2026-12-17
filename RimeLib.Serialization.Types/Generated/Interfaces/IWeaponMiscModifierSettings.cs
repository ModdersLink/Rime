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

/// <summary>WeaponMiscModifierSettings, in Venice, Warsaw.</summary>
public interface IWeaponMiscModifierSettings : IEbxSerializable
{
	/// <summary>In Venice, Warsaw.</summary>
	bool CanBeInSupportedShooting { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool EnableBreathControl { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool HoldBoltActionUntilZoomRelease { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool IsSilenced { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool UnZoomOnBoltAction { get; set; }
}
