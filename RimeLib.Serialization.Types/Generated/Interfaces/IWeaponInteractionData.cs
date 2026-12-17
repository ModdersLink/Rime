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

/// <summary>WeaponInteractionData, in Warsaw.</summary>
public interface IWeaponInteractionData : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	bool OnlyManDownTargets { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<ISoldierWeaponUnlockAsset> WeaponToInteractWith { get; set; }
}
