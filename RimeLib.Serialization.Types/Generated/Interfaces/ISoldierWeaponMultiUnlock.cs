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

/// <summary>SoldierWeaponMultiUnlock, in Havana, Venice, Warsaw.</summary>
public interface ISoldierWeaponMultiUnlock : IUnlockUserDataBase
{
	CtrRef<IUnlockAssetBase> First { get; set; }
	List<IUnlockAssetPair> UnlockAssetPairs { get; set; }
}
