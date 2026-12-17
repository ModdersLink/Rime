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

/// <summary>CharacterWeaponComponentData, in Venice.</summary>
public interface ICharacterWeaponComponentData : IComponentData
{
	/// <summary>In Venice.</summary>
	string AimBoneName { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<ISoldierWeaponBlueprint> DefaultWeaponBlueprint { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<ISkeletonAsset> WeaponSkeleton { get; set; }
}
