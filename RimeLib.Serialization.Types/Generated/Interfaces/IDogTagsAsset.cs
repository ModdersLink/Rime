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

/// <summary>DogTagsAsset, in Havana, Venice, Warsaw.</summary>
public interface IDogTagsAsset : IAsset
{
	RefArray<IAdvancedDogTagData> AdvancedDogTags { get; set; }
	RefArray<IBasicDogTagData> BasicDogTags { get; set; }
	CtrRef<IStatsCategoryWeaponData> MeleeKillWeapon { get; set; }
}
