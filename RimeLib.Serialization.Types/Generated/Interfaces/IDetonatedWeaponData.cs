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

/// <summary>DetonatedWeaponData, in Havana, Venice, Warsaw.</summary>
public interface IDetonatedWeaponData : IWeaponData
{
	CtrRef<ILockingControllerData> LockingController { get; set; }
	float Range { get; set; }
}
