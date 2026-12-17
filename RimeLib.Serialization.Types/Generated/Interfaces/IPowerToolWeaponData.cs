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

/// <summary>PowerToolWeaponData, in Havana, Venice, Warsaw.</summary>
public interface IPowerToolWeaponData : IWeaponData
{
	CtrRef<ISoundAsset> DamageSound { get; set; }
	bool PlayFireEffectOnRepairOnly { get; set; }
	CtrRef<ISoundAsset> RepairCompletedSound { get; set; }
	CtrRef<ISoundAsset> RepairSound { get; set; }
}
