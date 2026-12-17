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

/// <summary>WeaponAnimationSettingsData, in Havana, Warsaw.</summary>
public interface IWeaponAnimationSettingsData : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	float KickbackFactor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float KickbackSpeedFactor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float WeaponOffsetX { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float WeaponOffsetY { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float WeaponOffsetZ { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ZoomInSpeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ZoomOutSpeed { get; set; }
}
