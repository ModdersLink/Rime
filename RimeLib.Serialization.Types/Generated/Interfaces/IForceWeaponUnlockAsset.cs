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

/// <summary>ForceWeaponUnlockAsset, in Havana.</summary>
public interface IForceWeaponUnlockAsset : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	uint Slot { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> WeaponAsset { get; set; }
}
