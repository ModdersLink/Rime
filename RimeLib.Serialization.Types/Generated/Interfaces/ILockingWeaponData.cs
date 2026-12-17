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

/// <summary>LockingWeaponData, in Havana, Venice, Warsaw.</summary>
public interface ILockingWeaponData : IWeaponData
{
	bool FireOnlyWhenLockedOn { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool GuideOnlyWhenLockedOn { get; set; }
	bool IsGuided { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsGuidedHoming { get; set; }
	bool IsGuidedWhenZoomed { get; set; }
	bool IsHoming { get; set; }
	CtrRef<ILockingControllerData> LockingController { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool OverrideLockingControllerSettings { get; set; }
	CtrRef<ILockingControllerData> SecondaryLockingController { get; set; }
	WarnTarget WarnLock { get; set; }
}
