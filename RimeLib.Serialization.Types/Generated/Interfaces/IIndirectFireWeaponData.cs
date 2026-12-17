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

/// <summary>IndirectFireWeaponData, in Havana, Warsaw.</summary>
public interface IIndirectFireWeaponData : IWeaponData
{
	/// <summary>In Havana, Warsaw.</summary>
	float DelayBeforeAimingCamera { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IIndirectFireDispersionData Dispersion { get; set; }
}
