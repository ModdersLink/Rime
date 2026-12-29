///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// TargetCameraData, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface ITargetCameraData :
		ICameraData
	{
		/// <summary>
		/// The type of TargetCameraData.Hud, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IHudData?&gt;: 'HudData[]' from Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus.<br/>
		/// IHudData?: 'HudData' from DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		public union HudUnion(IList<IHudData?>, IHudData?);

		/// <summary>
		/// The type of TargetCameraData.UIParts, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IDataContainer?&gt;: 'DataContainer[]' from MOHW.<br/>
		/// IList&lt;IUIPartData?&gt;: 'UIPartData[]' from NFS12, Venice.<br/>
		/// </remarks>
		public union UIPartsUnion(IList<IDataContainer?>, IList<IUIPartData?>);

		/// <remarks>
		/// Hud: 'HudData[]' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, 'HudData' in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: { CrosshairScaleMin: 0.0, CrosshairScaleMax: 5.0, CrosshairOpacityMin: 1.0, CrosshairOpacityMax: 0.1, CrosshairOpacityModifier: 1.0, CrosshairTypeId: "", CrosshairType: null, LockingType: null, WeaponClass: "", LowAmmoWarning: 0.3, ReloadPrompt: 0.3, RenderTargetIndex: 0, HudPropertyList: null, SeaLevelAltFreq: 0.0, CameraShakeModifier: 1.0, HudIcon: "", ShowMinimap: true, HideAmmo: false, InfiniteAmmo: false, HideCrosshairWhenAimOnFriend: true, UseRenderTarget: false, UseRangeMeter: false, UseAimWarning: false, UsePredictedSight: false, UseWeaponOrientations: false, UseVelocityVectorMarker: false, UseLockingController: false, UseThrust: false, UseGForce: false, UseSkidSlip: false, UseClimbRate: false } in DAI, Genesis, Jupiter, PVZGW1, PVZGW2, Warsaw, Whiteshark, { CrosshairScaleMin: 0.0, CrosshairScaleMax: 5.0, CrosshairOpacityMin: 1.0, CrosshairOpacityMax: 0.1, CrosshairOpacityModifier: 1.0, CrosshairTypeId: "", CrosshairType: null, LockingType: null, WeaponClass: "", LowAmmoWarning: 0.3, ReloadPrompt: 0.3, RenderTargetIndex: 0, HudPropertyList: null, SeaLevelAltFreq: 0.0, CameraShakeModifier: 1.0, HudIcon: "", AltitudeReadoutOffset: 0.0, ShowMinimap: true, HideAmmo: false, InfiniteAmmo: false, HideCrosshairWhenAimOnFriend: true, UseRenderTarget: false, UseRangeMeter: false, UseAimWarning: false, UsePredictedSight: false, UseWeaponOrientations: false, UseVelocityVectorMarker: false, UseLockingController: false, UseThrust: false, UseGForce: false, UseSkidSlip: false, UseClimbRate: false } in Havana, { CrosshairScaleMin: 1.0, CrosshairScaleMax: 3.0, CrosshairOpacityMin: 1.0, CrosshairOpacityMax: 0.1, CrosshairOpacityModifier: 1.0, CrosshairTypeId: "", WeaponClass: "", CameraShakeModifier: 1.0, SeaLevelAltFreq: 0.0, LowAmmoWarning: 0.3, ReloadPrompt: 0.3, RenderTargetIndex: 0, HudPropertyList: null, ShowMinimap: true, InfiniteAmmo: false, HideCrosshairWhenAimOnFriend: true, HideAmmo: false, UseRangeMeter: false, UsePredictedSight: false, UseWeaponOrientations: false, UseVelocityVectorMarker: false, UseLockingController: false, UseThrust: false, UseGForce: false, UseSkidSlip: false, UseClimbRate: false, UseAimWarning: false, UseRenderTarget: false } in NFS12, { CrosshairScaleMin: 0.0, CrosshairScaleMax: 5.0, CrosshairOpacityMin: 1.0, CrosshairOpacityMax: 0.1, CrosshairOpacityModifier: 1.0, CrosshairTypeId: "", WeaponClass: "", CameraShakeModifier: 1.0, SeaLevelAltFreq: 0.0, LowAmmoWarning: 0.3, ReloadPrompt: 0.3, RenderTargetIndex: 0, HudPropertyList: null, ShowMinimap: true, InfiniteAmmo: false, HideCrosshairWhenAimOnFriend: true, HideAmmo: false, UseRangeMeter: false, UsePredictedSight: false, UseWeaponOrientations: false, UseVelocityVectorMarker: false, UseLockingController: false, UseThrust: false, UseGForce: false, UseSkidSlip: false, UseClimbRate: false, UseAimWarning: false, UseRenderTarget: false } in Venice.<br/>
		/// </remarks>
		HudUnion Hud
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseTransformSpaceHierarchy: 'Boolean' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: false in Incom, Walrus.<br/>
		/// </remarks>
		bool UseTransformSpaceHierarchy
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UIParts: 'DataContainer[]' in MOHW, 'UIPartData[]' in NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// </remarks>
		UIPartsUnion UIParts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
