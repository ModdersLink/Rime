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

/// <summary>DefibrillatorUpgradeWeaponData, in Havana, Warsaw.</summary>
public interface IDefibrillatorUpgradeWeaponData : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	float AttackTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DefibActionCooldownTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float FullHealthTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float InitialStartHealth { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IValueUnlockAsset> UpgradeUnlock { get; set; }
}
