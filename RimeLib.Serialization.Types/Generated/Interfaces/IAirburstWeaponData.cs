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

/// <summary>AirburstWeaponData, in Warsaw.</summary>
public interface IAirburstWeaponData : IWeaponData
{
	/// <summary>In Warsaw.</summary>
	float MaximumDistance { get; set; }
	/// <summary>In Warsaw.</summary>
	float OvershootOffset { get; set; }
	/// <summary>In Warsaw.</summary>
	float SafetyDistance { get; set; }
}
