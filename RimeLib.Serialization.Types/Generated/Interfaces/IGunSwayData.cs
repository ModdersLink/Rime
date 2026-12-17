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

/// <summary>GunSwayData, in Havana, Venice, Warsaw.</summary>
public interface IGunSwayData : IWeaponSwayData
{
	CtrRef<ICameraRecoilData> CameraRecoil { get; set; }
	IGunSwayCrouchProneData Crouch { get; set; }
	IGunSwayStanceTransition CrouchToProne { get; set; }
	IGunSwayStanceTransition CrouchToStand { get; set; }
	float DeviationScaleFactorNoZoom { get; set; }
	float DeviationScaleFactorZoom { get; set; }
	float FirstShotRecoilMultiplier { get; set; }
	float GameplayDeviationScaleFactorNoZoom { get; set; }
	float GameplayDeviationScaleFactorZoom { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<IGunSwayModifierUnlock> ModifierUnlocks { get; set; }
	/// <summary>In Venice.</summary>
	RefArray<IGunSwayModifierData> Modifiers { get; set; }
	IGunSwayCrouchProneData Prone { get; set; }
	IGunSwayStanceTransition ProneToCrouch { get; set; }
	IGunSwayStanceTransition ProneToStand { get; set; }
	float ShootingRecoilDecreaseScale { get; set; }
	IGunSwayStandData Stand { get; set; }
	IGunSwayStanceTransition StandToCrouch { get; set; }
	IGunSwayStanceTransition StandToProne { get; set; }
	IGunSwayStanceZoomModifierData SuppressionModifierUnzoomed { get; set; }
	IGunSwayStanceZoomModifierData SuppressionModifierZoomed { get; set; }
}
