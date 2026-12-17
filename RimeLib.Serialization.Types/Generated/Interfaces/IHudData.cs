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

/// <summary>HudData, in Havana, Venice, Warsaw.</summary>
public interface IHudData : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	float AltitudeReadoutOffset { get; set; }
	float CameraShakeModifier { get; set; }
	float CrosshairOpacityMax { get; set; }
	float CrosshairOpacityMin { get; set; }
	float CrosshairOpacityModifier { get; set; }
	float CrosshairScaleMax { get; set; }
	float CrosshairScaleMin { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ICrosshairTypeAsset> CrosshairType { get; set; }
	string CrosshairTypeId { get; set; }
	bool HideAmmo { get; set; }
	bool HideCrosshairWhenAimOnFriend { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string HudIcon { get; set; }
	CtrRef<IUIPartPropertyList> HudPropertyList { get; set; }
	bool InfiniteAmmo { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ILockingTypeAsset> LockingType { get; set; }
	float LowAmmoWarning { get; set; }
	float ReloadPrompt { get; set; }
	int RenderTargetIndex { get; set; }
	float SeaLevelAltFreq { get; set; }
	bool ShowMinimap { get; set; }
	bool UseAimWarning { get; set; }
	bool UseClimbRate { get; set; }
	bool UseGForce { get; set; }
	bool UseLockingController { get; set; }
	bool UsePredictedSight { get; set; }
	bool UseRangeMeter { get; set; }
	bool UseRenderTarget { get; set; }
	bool UseSkidSlip { get; set; }
	bool UseThrust { get; set; }
	bool UseVelocityVectorMarker { get; set; }
	bool UseWeaponOrientations { get; set; }
	string WeaponClass { get; set; }
}
