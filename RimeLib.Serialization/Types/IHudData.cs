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
	/// HudData, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, ValueType in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IHudData :
		IDataContainer
	{
		/// <summary>
		/// The type of HudData.HudPropertyList, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUIPartPropertyList?: 'UIPartPropertyList' from DAI, Genesis, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union HudPropertyListUnion(IUIPartPropertyList?, IDataContainer?);

		/// <remarks>
		/// CrosshairScaleMin: 'Float32' in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// Default: 0.0 in DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark, 1.0 in NFS12.<br/>
		/// </remarks>
		float CrosshairScaleMin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CrosshairScaleMax: 'Float32' in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// Default: 5.0 in DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark, 3.0 in NFS12.<br/>
		/// </remarks>
		float CrosshairScaleMax
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CrosshairOpacityMin: 'Float32' in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// Default: 1.0 in DAI, Genesis, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float CrosshairOpacityMin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CrosshairOpacityMax: 'Float32' in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// Default: 0.1 in DAI, Genesis, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float CrosshairOpacityMax
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CrosshairOpacityModifier: 'Float32' in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// Default: 1.0 in DAI, Genesis, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float CrosshairOpacityModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CrosshairTypeId: 'CString' in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: LayoutImmutable in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// Default: "" in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		string CrosshairTypeId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CrosshairType: 'CrosshairTypeAsset' in DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Warsaw, Whiteshark.<br/>
		/// Flags: none in DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Warsaw, Whiteshark.<br/>
		/// </remarks>
		ICrosshairTypeAsset? CrosshairType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LockingType: 'LockingTypeAsset' in DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Warsaw, Whiteshark.<br/>
		/// Flags: none in DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Warsaw, Whiteshark.<br/>
		/// </remarks>
		ILockingTypeAsset? LockingType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponClass: 'CString' in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: LayoutImmutable in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// Default: "" in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		string WeaponClass
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LowAmmoWarning: 'Float32' in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// Default: 0.3 in DAI, Genesis, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float LowAmmoWarning
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReloadPrompt: 'Float32' in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// Default: 0.3 in DAI, Genesis, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float ReloadPrompt
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderTargetIndex: 'Int32' in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// Default: 0 in DAI, Genesis, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		int RenderTargetIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HudPropertyList: 'UIPartPropertyList' in DAI, Genesis, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark, 'DataContainer' in MOHW.<br/>
		/// Flags: none in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		HudPropertyListUnion HudPropertyList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SeaLevelAltFreq: 'Float32' in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// Default: 0.0 in DAI, Genesis, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float SeaLevelAltFreq
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraShakeModifier: 'Float32' in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// Default: 1.0 in DAI, Genesis, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float CameraShakeModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HudIcon: 'CString' in DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Warsaw, Whiteshark.<br/>
		/// Flags: LayoutImmutable in DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Warsaw, Whiteshark.<br/>
		/// Default: "" in DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Warsaw, Whiteshark.<br/>
		/// </remarks>
		string HudIcon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShowMinimap: 'Boolean' in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// Default: true in DAI, Genesis, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool ShowMinimap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HideAmmo: 'Boolean' in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// Default: false in DAI, Genesis, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool HideAmmo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InfiniteAmmo: 'Boolean' in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// Default: false in DAI, Genesis, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool InfiniteAmmo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HideCrosshairWhenAimOnFriend: 'Boolean' in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// Default: true in DAI, Genesis, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool HideCrosshairWhenAimOnFriend
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseRenderTarget: 'Boolean' in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// Default: false in DAI, Genesis, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool UseRenderTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseRangeMeter: 'Boolean' in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// Default: false in DAI, Genesis, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool UseRangeMeter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseAimWarning: 'Boolean' in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// Default: false in DAI, Genesis, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool UseAimWarning
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UsePredictedSight: 'Boolean' in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// Default: false in DAI, Genesis, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool UsePredictedSight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseWeaponOrientations: 'Boolean' in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// Default: false in DAI, Genesis, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool UseWeaponOrientations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseVelocityVectorMarker: 'Boolean' in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// Default: false in DAI, Genesis, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool UseVelocityVectorMarker
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseLockingController: 'Boolean' in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// Default: false in DAI, Genesis, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool UseLockingController
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseThrust: 'Boolean' in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// Default: false in DAI, Genesis, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool UseThrust
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseGForce: 'Boolean' in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// Default: false in DAI, Genesis, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool UseGForce
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseSkidSlip: 'Boolean' in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// Default: false in DAI, Genesis, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool UseSkidSlip
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseClimbRate: 'Boolean' in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// Default: false in DAI, Genesis, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool UseClimbRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AltitudeReadoutOffset: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0.0 in Havana.<br/>
		/// </remarks>
		float AltitudeReadoutOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CrosshairTypeIdZoomed: 'CString' in MOHW.<br/>
		/// Flags: LayoutImmutable in MOHW.<br/>
		/// Default: "" in MOHW.<br/>
		/// </remarks>
		string CrosshairTypeIdZoomed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CrosshairTypeIdGL: 'CString' in MOHW.<br/>
		/// Flags: LayoutImmutable in MOHW.<br/>
		/// Default: "" in MOHW.<br/>
		/// </remarks>
		string CrosshairTypeIdGL
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CrosshairTypeIdZoomedGL: 'CString' in MOHW.<br/>
		/// Flags: LayoutImmutable in MOHW.<br/>
		/// Default: "" in MOHW.<br/>
		/// </remarks>
		string CrosshairTypeIdZoomedGL
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CrosshairSpreadFadeUmbra: 'Float32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		float CrosshairSpreadFadeUmbra
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CrosshairSpreadFadePenumbra: 'Float32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		float CrosshairSpreadFadePenumbra
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CrosshairSpreadFadeMax: 'Float32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		float CrosshairSpreadFadeMax
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CrosshairSpreadFadeMin: 'Float32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		float CrosshairSpreadFadeMin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HelpTexts: 'HudDataHelpText[]' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IList<IHudDataHelpText> HelpTexts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CrosshairStaticSize: 'Int32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		int CrosshairStaticSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RangeMeterMaxRange: 'Float32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		float RangeMeterMaxRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HudType: 'UIHudType' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		UIHudType HudType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
