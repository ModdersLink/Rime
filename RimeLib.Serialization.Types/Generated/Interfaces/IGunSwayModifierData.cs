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

/// <summary>GunSwayModifierData, in Havana, Venice, Warsaw.</summary>
public interface IGunSwayModifierData : IAsset
{
	IGunSwayStanceZoomModifierData CrouchNoZoomModifier { get; set; }
	IGunSwayStanceZoomModifierData CrouchZoomModifier { get; set; }
	bool OnlyInSupportedShooting { get; set; }
	bool OnlyOnWeaponLightEnabled { get; set; }
	IGunSwayStanceZoomModifierData ProneNoZoomModifier { get; set; }
	IGunSwayStanceZoomModifierData ProneZoomModifier { get; set; }
	IGunSwayStanceZoomModifierData StandNoZoomModifier { get; set; }
	IGunSwayStanceZoomModifierData StandZoomModifier { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IUnlockAssetBase> UnlockAsset { get; set; }
}
