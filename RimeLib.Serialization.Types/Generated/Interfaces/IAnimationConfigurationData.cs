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

/// <summary>AnimationConfigurationData, in Venice.</summary>
public interface IAnimationConfigurationData : IEbxSerializable
{
	/// <summary>In Venice.</summary>
	IAnimationConfigurationShootModuleData ShootModuleData { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IWeaponOffsetData> WeaponOffsetModuleData { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IWeaponSpeedData> WeaponSpeedModuleData { get; set; }
}
