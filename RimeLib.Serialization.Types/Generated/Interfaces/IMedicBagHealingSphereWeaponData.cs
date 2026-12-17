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

/// <summary>MedicBagHealingSphereWeaponData, in Havana, Venice, Warsaw.</summary>
public interface IMedicBagHealingSphereWeaponData : IWeaponData
{
	IHealingSphereData Healer { get; set; }
	float HealthPointsPerBag { get; set; }
	float HealthPointsRefillSpeed { get; set; }
}
