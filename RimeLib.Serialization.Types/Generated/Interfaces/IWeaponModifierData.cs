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

/// <summary>WeaponModifierData, in Havana, Venice, Warsaw.</summary>
public interface IWeaponModifierData : IEbxSerializable
{
	RefArray<IWeaponModifierBase> Modifiers { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IUnlockAssetBase> UnlockAsset { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	GUID UnlockAssetGuid { get; set; }
}
