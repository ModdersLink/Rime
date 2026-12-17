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

/// <summary>StatsCategoryWeaponData, in Havana, Venice, Warsaw.</summary>
public interface IStatsCategoryWeaponData : IStatsCategoryGuidData
{
	CtrRef<ICriteriaGateList> AccessoryUnlockGates { get; set; }
	uint SoldierWeaponId { get; set; }
	List<IBasicUnlockInfo> UnlocksInfo { get; set; }
}
