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
	/// SoldierWeaponData, declared in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface ISoldierWeaponData :
		IWeaponEntityData
	{
		/// <summary>
		/// The type of SoldierWeaponData.ZoomLevels, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IWeaponZoomLevelData?&gt;: 'WeaponZoomLevelData[]' from Casablanca, Contact, Glacier, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// IList&lt;IWeaponZoomConfigData&gt;: 'WeaponZoomConfigData[]' from Kingston.<br/>
		/// </remarks>
		public union ZoomLevelsUnion(IList<IWeaponZoomLevelData?>, IList<IWeaponZoomConfigData>);

		/// <summary>
		/// The type of SoldierWeaponData.AimingController, which differs between games.
		/// </summary>
		/// <remarks>
		/// ISoldierAimingSimulationData?: 'SoldierAimingSimulationData' from Casablanca, Contact, Glacier, Havana, Incom, Kingston, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union AimingControllerUnion(ISoldierAimingSimulationData?, IDataContainer?);

		/// <summary>
		/// The type of SoldierWeaponData.FirstPersonCamera, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFirstPersonCameraData?: 'FirstPersonCameraData' from Casablanca, Contact, Havana, Incom, Kingston, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union FirstPersonCameraUnion(IFirstPersonCameraData?, IDataContainer?);

		/// <summary>
		/// The type of SoldierWeaponData.Hud, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IHudData?&gt;: 'HudData[]' from Casablanca, Contact, Incom, Kingston, Tunguska, Walrus.<br/>
		/// IHudData?: 'HudData' from Havana, MOHW, NFS12, PVZGW1, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		public union HudUnion(IList<IHudData?>, IHudData?);

		/// <summary>
		/// The type of SoldierWeaponData.SoldierWeaponBlueprint, which differs between games.
		/// </summary>
		/// <remarks>
		/// ISoldierWeaponBlueprint?: 'SoldierWeaponBlueprint' from Casablanca, Contact, Glacier, Havana, Incom, Kingston, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union SoldierWeaponBlueprintUnion(ISoldierWeaponBlueprint?, IDataContainer?);

		/// <summary>
		/// The type of SoldierWeaponData.SecondaryActionInputAction, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// EntryInputAction: 'EntryInputAction' from Glacier, Kingston.<br/>
		/// </remarks>
		public union SecondaryActionInputActionUnion(int, EntryInputAction);

		/// <summary>
		/// The type of SoldierWeaponData.VoiceOverInfo, which differs between games.
		/// </summary>
		/// <remarks>
		/// IEntityVoiceOverInfo?: 'EntityVoiceOverInfo' from Casablanca, Contact, Glacier, Havana, Incom, Kingston, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union VoiceOverInfoUnion(IEntityVoiceOverInfo?, IDataContainer?);

		/// <summary>
		/// The type of SoldierWeaponData.SwitchToCloneWeaponOnInput, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Casablanca, Tunguska.<br/>
		/// EntryInputAction: 'EntryInputAction' from Kingston.<br/>
		/// </remarks>
		public union SwitchToCloneWeaponOnInputUnion(int, EntryInputAction);

		/// <summary>
		/// The type of SoldierWeaponData.StreamGroup1p, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// IStreamGroupData?: 'StreamGroupData' from NFS12, Venice.<br/>
		/// </remarks>
		public union StreamGroup1pUnion(IDataContainer?, IStreamGroupData?);

		/// <summary>
		/// The type of SoldierWeaponData.AnimationData, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// IAntPackageAsset?: 'AntPackageAsset' from NFS12, Venice.<br/>
		/// </remarks>
		public union AnimationDataUnion(IDataContainer?, IAntPackageAsset?);

		/// <summary>
		/// The type of SoldierWeaponData.Customization, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// ISoldierWeaponCustomizationAsset?: 'SoldierWeaponCustomizationAsset' from NFS12, Venice.<br/>
		/// </remarks>
		public union CustomizationUnion(IDataContainer?, ISoldierWeaponCustomizationAsset?);

		/// <summary>
		/// The type of SoldierWeaponData.Sockets, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IDataContainer?&gt;: 'DataContainer[]' from MOHW.<br/>
		/// IList&lt;ISocketData?&gt;: 'SocketData[]' from NFS12, Venice.<br/>
		/// </remarks>
		public union SocketsUnion(IList<IDataContainer?>, IList<ISocketData?>);

		/// <remarks>
		/// PickupSettings: 'PickupSettingsData' in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Kingston, MOHW, NFS12, Tunguska, Venice, Blittable in Contact, Havana, PVZGW1, Warsaw, Whiteshark, Blittable | Homogeneous in Incom, Walrus.<br/>
		/// Default: { MeshRenderOffset: { x: 0.0, y: 0.0, z: 0.0 }, MeshRenderRotation: { x: 0.0, y: 0.0, z: 90.0 }, PickupMesh: null, PickupWeaponMesh: null } in Casablanca, Tunguska, { MeshRenderOffset: { x: 0.0, y: 0.0, z: 0.0 }, MeshRenderRotation: { x: 0.0, y: 0.0, z: 90.0 } } in Contact, Havana, Incom, NFS12, PVZGW1, Venice, Walrus, Warsaw, Whiteshark, { MeshRenderOffset: { X: 0.0, Y: 0.0, Z: 0.0 }, MeshRenderRotation: { X: 0.0, Y: 0.0, Z: 90.0 }, PickupWeaponMesh: null, PickupMesh: null } in Kingston.<br/>
		/// </remarks>
		IPickupSettingsData PickupSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractionOffset: 'Vec3' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.45 } in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark, { X: 0.0, Y: 0.0, Z: 0.45 } in Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 InteractionOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CustomizationAccessoryPivots: 'CustomizationAccessoryPivots' in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus, Blittable in Contact, Havana, Kingston, PVZGW1, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: { BasePivotPos: { x: 0.0, y: 0.0, z: 0.0 }, OpticPivotPos: { x: 0.0, y: 0.075, z: 0.4 }, BarrelPivotPos: { x: 0.0, y: 0.0, z: 0.7 }, AccessoryPivotPos: { x: 0.0, y: 0.0, z: 0.6 }, UnderBarrelPivotPos: { x: 0.0, y: -0.05, z: 0.5 } } in Casablanca, Contact, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark, { BasePivotPos: { x: 0.0, y: 0.0, z: 0.0 }, OpticPivotPos: { x: 0.0, y: 0.0, z: 0.0 }, BarrelPivotPos: { x: 0.0, y: 0.0, z: 0.0 }, AccessoryPivotPos: { x: 0.0, y: 0.0, z: 0.0 }, UnderBarrelPivotPos: { x: 0.0, y: 0.0, z: 0.0 } } in Havana, { UnderBarrelPivotPos: { X: 0.0, Y: -0.05, Z: 0.5 }, AccessoryPivotPos: { X: 0.0, Y: 0.0, Z: 0.6 }, BasePivotPos: { X: 0.0, Y: 0.0, Z: 0.0 }, OpticPivotPos: { X: 0.0, Y: 0.075, Z: 0.4 }, BarrelPivotPos: { X: 0.0, Y: 0.0, Z: 0.7 } } in Kingston.<br/>
		/// </remarks>
		ICustomizationAccessoryPivots CustomizationAccessoryPivots
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CustomizationTransform: 'LinearTransform' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Casablanca, Tunguska, { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } } in Kingston.<br/>
		/// </remarks>
		ILinearTransform CustomizationTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageGiverName: 'CString' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark, none in Glacier.<br/>
		/// Default: "" in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		string DamageGiverName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoomLevels: 'WeaponZoomLevelData[]' in Casablanca, Contact, Glacier, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark, 'WeaponZoomConfigData[]' in Kingston.<br/>
		/// Flags: none in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		ZoomLevelsUnion ZoomLevels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponModifierData: 'WeaponModifierData[]' in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<IWeaponModifierData> WeaponModifierData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimingController: 'SoldierAimingSimulationData' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		AimingControllerUnion AimingController
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FirstPersonCamera: 'FirstPersonCameraData' in Casablanca, Contact, Havana, Incom, Kingston, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		FirstPersonCameraUnion FirstPersonCamera
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SprintSettings: 'WeaponSprintSettings' in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		IWeaponSprintSettings? SprintSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterStateWeaponControl: 'WeaponControlChannels' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// Default: { BlockingZoomChannels: null, BlockingFiringChannels: null, BlockingReloadChannels: null, StayInDeployChannels: null } in Casablanca, { BlockingZoomChannels: null, IsSprintingChannel: null, BlockingFiringCancelHoldAndReleaseChannels: null, BlockingReloadChannels: null, SprintRecoverTimeMultiplierChannel: null, StayInDeployChannels: null, SpecificWeaponChannel: null, IsFiringChannel: null, BlockingPrimaryFiringChannels: null, FireLogicTypeChannel: null, WeaponTypeChannel: null, BlockingFiringChannels: null, BlockingSecondaryFiringChannels: null, WeaponMoveSpeedChannel: null } in Kingston.<br/>
		/// </remarks>
		IWeaponControlChannels CharacterStateWeaponControl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Hud: 'HudData[]' in Casablanca, Contact, Incom, Kingston, Tunguska, Walrus, 'HudData' in Havana, MOHW, NFS12, PVZGW1, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: { CrosshairScaleMin: 0.0, CrosshairScaleMax: 5.0, CrosshairOpacityMin: 1.0, CrosshairOpacityMax: 0.1, CrosshairOpacityModifier: 1.0, CrosshairTypeId: "", CrosshairType: null, LockingType: null, WeaponClass: "", LowAmmoWarning: 0.3, ReloadPrompt: 0.3, RenderTargetIndex: 0, HudPropertyList: null, SeaLevelAltFreq: 0.0, CameraShakeModifier: 1.0, HudIcon: "", AltitudeReadoutOffset: 0.0, ShowMinimap: true, HideAmmo: false, InfiniteAmmo: false, HideCrosshairWhenAimOnFriend: true, UseRenderTarget: false, UseRangeMeter: false, UseAimWarning: false, UsePredictedSight: false, UseWeaponOrientations: false, UseVelocityVectorMarker: false, UseLockingController: false, UseThrust: false, UseGForce: false, UseSkidSlip: false, UseClimbRate: false } in Havana, { CrosshairScaleMin: 1.0, CrosshairScaleMax: 3.0, CrosshairOpacityMin: 1.0, CrosshairOpacityMax: 0.1, CrosshairOpacityModifier: 1.0, CrosshairTypeId: "", WeaponClass: "", CameraShakeModifier: 1.0, SeaLevelAltFreq: 0.0, LowAmmoWarning: 0.3, ReloadPrompt: 0.3, RenderTargetIndex: 0, HudPropertyList: null, ShowMinimap: true, InfiniteAmmo: false, HideCrosshairWhenAimOnFriend: true, HideAmmo: false, UseRangeMeter: false, UsePredictedSight: false, UseWeaponOrientations: false, UseVelocityVectorMarker: false, UseLockingController: false, UseThrust: false, UseGForce: false, UseSkidSlip: false, UseClimbRate: false, UseAimWarning: false, UseRenderTarget: false } in NFS12, { CrosshairScaleMin: 0.0, CrosshairScaleMax: 5.0, CrosshairOpacityMin: 1.0, CrosshairOpacityMax: 0.1, CrosshairOpacityModifier: 1.0, CrosshairTypeId: "", CrosshairType: null, LockingType: null, WeaponClass: "", LowAmmoWarning: 0.3, ReloadPrompt: 0.3, RenderTargetIndex: 0, HudPropertyList: null, SeaLevelAltFreq: 0.0, CameraShakeModifier: 1.0, HudIcon: "", ShowMinimap: true, HideAmmo: false, InfiniteAmmo: false, HideCrosshairWhenAimOnFriend: true, UseRenderTarget: false, UseRangeMeter: false, UseAimWarning: false, UsePredictedSight: false, UseWeaponOrientations: false, UseVelocityVectorMarker: false, UseLockingController: false, UseThrust: false, UseGForce: false, UseSkidSlip: false, UseClimbRate: false } in PVZGW1, Warsaw, Whiteshark, { CrosshairScaleMin: 0.0, CrosshairScaleMax: 5.0, CrosshairOpacityMin: 1.0, CrosshairOpacityMax: 0.1, CrosshairOpacityModifier: 1.0, CrosshairTypeId: "", WeaponClass: "", CameraShakeModifier: 1.0, SeaLevelAltFreq: 0.0, LowAmmoWarning: 0.3, ReloadPrompt: 0.3, RenderTargetIndex: 0, HudPropertyList: null, ShowMinimap: true, InfiniteAmmo: false, HideCrosshairWhenAimOnFriend: true, HideAmmo: false, UseRangeMeter: false, UsePredictedSight: false, UseWeaponOrientations: false, UseVelocityVectorMarker: false, UseLockingController: false, UseThrust: false, UseGForce: false, UseSkidSlip: false, UseClimbRate: false, UseAimWarning: false, UseRenderTarget: false } in Venice.<br/>
		/// </remarks>
		HudUnion Hud
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimBaseSet: 'WeaponAnimBaseSetEnum' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier, none in MOHW, NFS12, Venice.<br/>
		/// Default: 0 in Casablanca, Contact, Glacier, Havana, Incom, Kingston, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		WeaponAnimBaseSetEnum AnimBaseSet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SwitchToPrimaryWhenDropOrDestroyPickupOnKillDelay: 'Float32' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: 0.0 in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		float SwitchToPrimaryWhenDropOrDestroyPickupOnKillDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SwitchToPrimaryWhenOutOfAmmoDelay: 'Float32' in Casablanca, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 0.0 in Casablanca, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float SwitchToPrimaryWhenOutOfAmmoDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WaitForZoomOutBeforeSwitchToPrimaryWhenOutOfAmmoDelay: 'Float32' in Casablanca, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 0.0 in Casablanca, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float WaitForZoomOutBeforeSwitchToPrimaryWhenOutOfAmmoDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QuickThrowType: 'QuickThrowTypeEnum' in Casablanca, Contact, Havana, Incom, MOHW, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark, none in MOHW, Venice.<br/>
		/// Default: 0 in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		QuickThrowTypeEnum QuickThrowType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoldierWeaponBlueprint: 'SoldierWeaponBlueprint' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		SoldierWeaponBlueprintUnion SoldierWeaponBlueprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PersistenceId: 'CString' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark, none in Glacier.<br/>
		/// Default: "" in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		string PersistenceId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponPartSockets: 'SoldierWeaponPartSocket[]' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		IList<ISoldierWeaponPartSocket?> WeaponPartSockets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SecondaryActionInputAction: 'Int32' in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark, 'EntryInputAction' in Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: -1341426433 in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		SecondaryActionInputActionUnion SecondaryActionInputAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VoiceOverInfo: 'EntityVoiceOverInfo' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		VoiceOverInfoUnion VoiceOverInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponFloatParam: 'Float32' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 1.0 in Casablanca, Contact, Glacier, Havana, Incom, Kingston, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float WeaponFloatParam
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxRangeMeterDistance: 'Float32' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 200.0 in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float MaxRangeMeterDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SwitchToCloneWeaponOnInput: 'Int32' in Casablanca, Tunguska, 'EntryInputAction' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: -1341426433 in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		SwitchToCloneWeaponOnInputUnion SwitchToCloneWeaponOnInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SocketsInWeapon: 'SocketData[]' in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<ISocketData?> SocketsInWeapon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HideWhenOutOfAmmo: 'Boolean' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Contact, Glacier, Havana, Incom, Kingston, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool HideWhenOutOfAmmo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DestroyPickupInsteadOfDropping: 'Boolean' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: false in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		bool DestroyPickupInsteadOfDropping
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DestroyWhenOutOfAmmo: 'Boolean' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		bool DestroyWhenOutOfAmmo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DropOrDestroyPickupOnKill: 'Boolean' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: false in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		bool DropOrDestroyPickupOnKill
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowSwitchingToWeaponOutOfAmmo: 'Boolean' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Contact, Glacier, Havana, Incom, Kingston, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool AllowSwitchingToWeaponOutOfAmmo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowSwitchingToWeaponReloading: 'Boolean' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool AllowSwitchingToWeaponReloading
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowPeekOverCover: 'Boolean' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: true in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		bool AllowPeekOverCover
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowPeekHorizontallyAroundCover: 'Boolean' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: true in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		bool AllowPeekHorizontallyAroundCover
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SwitchToPrimaryWhenOutOfAmmo: 'Boolean' in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: true in Casablanca, Contact, Havana, Incom, Kingston, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool SwitchToPrimaryWhenOutOfAmmo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SwitchToCloneWhenOutOfAmmo: 'Boolean' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: true in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		bool SwitchToCloneWhenOutOfAmmo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WaitForFireBeforeSwitchToPrimaryWhenOutOfAmmo: 'Boolean' in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: true in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool WaitForFireBeforeSwitchToPrimaryWhenOutOfAmmo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WaitForZoomOutBeforeSwitchToPrimaryWhenOutOfAmmo: 'Boolean' in Casablanca, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: false in Casablanca, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool WaitForZoomOutBeforeSwitchToPrimaryWhenOutOfAmmo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FireAndSwitchBackToPrevSupported: 'Boolean' in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: false in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool FireAndSwitchBackToPrevSupported
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowSwitchingToWeaponInVehicles: 'Boolean' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool AllowSwitchingToWeaponInVehicles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowSwitchingToWeaponInWater: 'Boolean' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool AllowSwitchingToWeaponInWater
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowSwitchingToWeaponWhenJumping: 'Boolean' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		bool AllowSwitchingToWeaponWhenJumping
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowSwitchingToWeaponWhenFalling: 'Boolean' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		bool AllowSwitchingToWeaponWhenFalling
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowFiringWhileSprinting: 'Boolean' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		bool AllowFiringWhileSprinting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsOneHanded: 'Boolean' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: false in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		bool IsOneHanded
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LowerOnOwnTeam: 'Boolean' in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: true in Casablanca, Contact, Havana, Incom, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool LowerOnOwnTeam
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RedeployWhenSwitchingWeaponStates: 'Boolean' in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: true in Casablanca, Contact, Havana, Incom, Kingston, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool RedeployWhenSwitchingWeaponStates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseQuickThrowOnAutomaticSwitchback: 'Boolean' in Casablanca, Contact, Havana, Incom, Kingston, MOHW, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: false in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool UseQuickThrowOnAutomaticSwitchback
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableBreathControl: 'Boolean' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Contact, Glacier, Havana, Incom, Kingston, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool EnableBreathControl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CanBeInSupportedShooting: 'Boolean' in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: false in Casablanca, Contact, Havana, Incom, Kingston, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool CanBeInSupportedShooting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreventDroppingOfKit: 'Boolean' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: false in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		bool PreventDroppingOfKit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseDetailedRangeMeterQuery: 'Boolean' in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: false in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool UseDetailedRangeMeterQuery
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkipFirstZoomLevel: 'Boolean' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Contact, Glacier, Havana, Incom, Kingston, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool SkipFirstZoomLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SupportIsRequiredForShooting: 'Boolean' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		bool SupportIsRequiredForShooting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SupportIsRequiredForZooming: 'Boolean' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		bool SupportIsRequiredForZooming
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CopyCloneWeaponAmmo: 'Boolean' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: false in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		bool CopyCloneWeaponAmmo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CopyCloneWeaponMags: 'Boolean' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: false in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		bool CopyCloneWeaponMags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowCloneWeaponSwitchingFireModeDuringReload: 'Boolean' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: false in Casablanca, Kingston.<br/>
		/// </remarks>
		bool AllowCloneWeaponSwitchingFireModeDuringReload
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowCloneWeaponSwitchingFireModeDuringReloadDelay: 'Boolean' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: false in Casablanca, Kingston.<br/>
		/// </remarks>
		bool AllowCloneWeaponSwitchingFireModeDuringReloadDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsSilenced: 'Boolean' in Contact, Havana, Incom, MOHW, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Havana, Incom, MOHW, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: false in Contact, Havana, Incom, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool IsSilenced
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoomTransitionBlockTimes: 'ZoomTransitionBlockTimes' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { BlockAimTransitionOnZoomModeSwitch: 0.0, BlockZoomModeSwitchOnAimTransition: -1.0, BlockZoomModeSwitchOnZoomModeSwitch: 0.0 } in Glacier.<br/>
		/// </remarks>
		IZoomTransitionBlockTimes ZoomTransitionBlockTimes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponModifierDataAssets: 'WeaponModifierDataAsset[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<IWeaponModifierDataAsset?> WeaponModifierDataAssets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoomFovTransitionTimeArray: 'ZoomFovTransitionTimeArrayAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IZoomFovTransitionTimeArrayAsset? ZoomFovTransitionTimeArray
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponZoomTransitionIndex: 'ModifiableIndexData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Index: 0, ModifiableIndexDataAggregateReference: { Item: null } } in Glacier.<br/>
		/// </remarks>
		IModifiableIndexData WeaponZoomTransitionIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FovTransitionCompletedFractions: 'FovTransitionCompletedFractionsData' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { AdsToAdsTransitionCompletedFraction: 0.5, HipToAdsTransitionCompletedFraction: 0.5, AdsToHipTransitionCompletedFraction: 0.5 } in Glacier.<br/>
		/// </remarks>
		IFovTransitionCompletedFractionsData FovTransitionCompletedFractions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimationZoomSettingsArray: 'WeaponAnimationZoomSettingArray' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IWeaponAnimationZoomSettingArray? AnimationZoomSettingsArray
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimationZoomSettingsIndex: 'ModifiableIndexData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Index: 0, ModifiableIndexDataAggregateReference: { Item: null } } in Glacier.<br/>
		/// </remarks>
		IModifiableIndexData AnimationZoomSettingsIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AltAnimationZoomSettingsArray: 'WeaponAnimationZoomSettingArray' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IWeaponAnimationZoomSettingArray? AltAnimationZoomSettingsArray
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AltAnimationZoomSettingsIndex: 'ModifiableIndexData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Index: 0, ModifiableIndexDataAggregateReference: { Item: null } } in Glacier.<br/>
		/// </remarks>
		IModifiableIndexData AltAnimationZoomSettingsIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimAssist: 'SoldierAimAssistCollectionData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ISoldierAimAssistCollectionData? AimAssist
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimAssistTargetFiltering: 'AimAssistTargetFilteringCollectionData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IAimAssistTargetFilteringCollectionData? AimAssistTargetFiltering
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AmmoPickupTag: 'PackedEnumerationInt' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Item: null } in Glacier.<br/>
		/// </remarks>
		IPackedEnumerationInt AmmoPickupTag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SprintSettingsArray: 'WeaponSprintSettingsArray' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IWeaponSprintSettingsArray? SprintSettingsArray
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SprintSettingsIndex: 'ModifiableIndexData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Index: 0, ModifiableIndexDataAggregateReference: { Item: null } } in Glacier.<br/>
		/// </remarks>
		IModifiableIndexData SprintSettingsIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScopeGlint: 'WeaponScopeGlintData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { ScopeGlint: null } in Glacier.<br/>
		/// </remarks>
		IWeaponScopeGlintData ScopeGlint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MotionMachineBinding: 'SoldierWeaponMotionMachineBinding' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { IsFiringChannel: null, _field_0x0ad7ad0e: null, FireLogicTypeChannel: null, BlockingZoomChannels: null, BlockingFiringCancelHoldAndReleaseChannels: null, BlockingFiringChannels: null, SprintRecoverTimeMultiplierChannel: null, _field_0xc7b2dc19: null, BlockingSecondaryFiringChannels: null, WeaponMoveSpeedChannel: null, BlockingPrimaryFiringChannels: null, BlockingReloadChannels: null } in Glacier.<br/>
		/// </remarks>
		ISoldierWeaponMotionMachineBinding MotionMachineBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RecoilDirectionAmount: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 1.0 in Glacier.<br/>
		/// </remarks>
		float RecoilDirectionAmount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponOffset: 'Vec3' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier.<br/>
		/// </remarks>
		IVec3 WeaponOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimationDeployTimeMultiplier: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 1.0 in Glacier.<br/>
		/// </remarks>
		float AnimationDeployTimeMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponHipMoveSpeedMultiplierArray: 'WeaponMoveSpeedMultiplierArray' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IWeaponMoveSpeedMultiplierArray? WeaponHipMoveSpeedMultiplierArray
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponHipMoveSpeedMultiplierIndex: 'ModifiableIndexData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Index: 0, ModifiableIndexDataAggregateReference: { Item: null } } in Glacier.<br/>
		/// </remarks>
		IModifiableIndexData WeaponHipMoveSpeedMultiplierIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponZoomedMoveSpeedMultiplierArray: 'WeaponMoveSpeedMultiplierArray' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IWeaponMoveSpeedMultiplierArray? WeaponZoomedMoveSpeedMultiplierArray
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponZoomedMoveSpeedMultiplierIndex: 'ModifiableIndexData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Index: 0, ModifiableIndexDataAggregateReference: { Item: null } } in Glacier.<br/>
		/// </remarks>
		IModifiableIndexData WeaponZoomedMoveSpeedMultiplierIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FiringWhileSprintingFireDelay: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: -1.0 in Glacier.<br/>
		/// </remarks>
		float FiringWhileSprintingFireDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CanMountUp: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool CanMountUp
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CanMountSide: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool CanMountSide
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CanPeekUp: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool CanPeekUp
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CanPeekSide: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool CanPeekSide
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpottingRangeSettings: 'SpottingRangeSettings' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { SpotOnFireRange3d: 100.0, SpotOnFireRangeMinimap: 100.0 } in Glacier.<br/>
		/// </remarks>
		ISpottingRangeSettings SpottingRangeSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpecificWeaponId: 'Int32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		int SpecificWeaponId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoldierWeaponDataAggregateReference: 'PackedEnumerationInt' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { Item: null } in Glacier, Kingston.<br/>
		/// </remarks>
		IPackedEnumerationInt SoldierWeaponDataAggregateReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowAiDropCurrent: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: true in Havana.<br/>
		/// </remarks>
		bool AllowAiDropCurrent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TertiaryActionInputAction: 'Int32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: -1341426433 in Incom, Walrus.<br/>
		/// </remarks>
		int TertiaryActionInputAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xf5ffe29c: 'Float32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 1.0 in Kingston.<br/>
		/// </remarks>
		float _field_0xf5ffe29c
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponHipMoveSpeedMultiplier: 'Float32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 1.0 in Kingston.<br/>
		/// </remarks>
		float WeaponHipMoveSpeedMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponModifierMegaSet: 'DataContainer' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IDataContainer? WeaponModifierMegaSet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimingLaser: 'LaserEffectData' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		ILaserEffectData AimingLaser
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimingLaserEnabled: 'Boolean' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		bool AimingLaserEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShowCrossHairOnIronSight: 'Boolean' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		bool ShowCrossHairOnIronSight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HudAsset: 'DataContainer' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IDataContainer? HudAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StreamGroup1p: 'DataContainer' in MOHW, 'StreamGroupData' in NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// </remarks>
		StreamGroup1pUnion StreamGroup1p
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimationData: 'DataContainer' in MOHW, 'AntPackageAsset' in NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// </remarks>
		AnimationDataUnion AnimationData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimationDataExtra: 'DataContainer[]' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IList<IDataContainer?> AnimationDataExtra
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderFov: 'Float32' in MOHW, NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, NFS12, Venice.<br/>
		/// Default: 30.0 in NFS12, Venice.<br/>
		/// </remarks>
		float RenderFov
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoomRenderFov: 'Float32' in MOHW, NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, NFS12, Venice.<br/>
		/// Default: 10.0 in NFS12, Venice.<br/>
		/// </remarks>
		float ZoomRenderFov
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PerformCheckWithPlayerBeforeSwitchingTo: 'Boolean' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		bool PerformCheckWithPlayerBeforeSwitchingTo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowRequestAmmo: 'Boolean' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		bool AllowRequestAmmo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MagsPerGive: 'Int32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		int MagsPerGive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinMagAmmoPercent: 'Float32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		float MinMagAmmoPercent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowAutoFireBehavior: 'Boolean' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		bool AllowAutoFireBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlwaysAutoFire: 'Boolean' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		bool AlwaysAutoFire
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowSpecialMoves: 'Boolean' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		bool AllowSpecialMoves
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DelayResourceLoading: 'Boolean' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		bool DelayResourceLoading
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResourceUnloadingAnimationCooldown: 'Float32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		float ResourceUnloadingAnimationCooldown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OptimizeTextureMemory: 'Boolean' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		bool OptimizeTextureMemory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PostResourceLoadedMeshCreationDelay: 'Float32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		float PostResourceLoadedMeshCreationDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LowerOnOwnTeam_SP: 'Boolean' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		bool LowerOnOwnTeam_SP
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Customization: 'DataContainer' in MOHW, 'SoldierWeaponCustomizationAsset' in NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// </remarks>
		CustomizationUnion Customization
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UIInfo: 'AttachmentInfo' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IAttachmentInfo UIInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Slots: 'DataContainer[]' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IList<IDataContainer?> Slots
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SlotsAsset: 'DataContainer' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IDataContainer? SlotsAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AmmoModeUnlocks: 'DataContainer[]' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IList<IDataContainer?> AmmoModeUnlocks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShaderAdjustment: 'DataContainer' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IDataContainer? ShaderAdjustment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Support1PMeshOverridesInZoomModes: 'Boolean' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		bool Support1PMeshOverridesInZoomModes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeavyHitterMeshSwapDelays: 'HeavyHitterMeshSwapDelays[]' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IList<IHeavyHitterMeshSwapDelays> HeavyHitterMeshSwapDelays
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Sockets: 'DataContainer[]' in MOHW, 'SocketData[]' in NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// </remarks>
		SocketsUnion Sockets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CanOnlyShootInSupportedShooting: 'Boolean' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		bool CanOnlyShootInSupportedShooting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InfiniteAmmoInSupportedShooting: 'Boolean' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		bool InfiniteAmmoInSupportedShooting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SwitchWeaponStateInputAction: 'EntryInputActionEnum' in MOHW, NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// Default: 15 in NFS12, Venice.<br/>
		/// </remarks>
		EntryInputActionEnum SwitchWeaponStateInputAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsClassAbilityWeapon: 'Boolean' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		bool IsClassAbilityWeapon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequiredPersistenceUnlockForClassAbility: 'DataContainer' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IDataContainer? RequiredPersistenceUnlockForClassAbility
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableADSDoF: 'Boolean' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		bool EnableADSDoF
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DoFStartFadeDistance: 'Float32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		float DoFStartFadeDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DoFFullyFocusedDistance: 'Float32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		float DoFFullyFocusedDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DofNumSamples: 'DoFSamplesEnum' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		DoFSamplesEnum DofNumSamples
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FireAndSwitchBackDelay: 'Float32' in PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1.<br/>
		/// Default: 0.0 in PVZGW1.<br/>
		/// </remarks>
		float FireAndSwitchBackDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceQuickSwitch: 'Boolean' in PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1.<br/>
		/// Default: false in PVZGW1.<br/>
		/// </remarks>
		bool ForceQuickSwitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceTriggerReleaseOnUnDeploy: 'Boolean' in PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1.<br/>
		/// Default: false in PVZGW1.<br/>
		/// </remarks>
		bool ForceTriggerReleaseOnUnDeploy
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsRenderedBySubclass: 'Boolean' in PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1.<br/>
		/// Default: false in PVZGW1.<br/>
		/// </remarks>
		bool IsRenderedBySubclass
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UndeployTime: 'Float32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: -1.0 in Walrus.<br/>
		/// </remarks>
		float UndeployTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SwitchToSecondaryWhenPrimaryOutOfAmmo: 'Boolean' in Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Warsaw.<br/>
		/// Default: false in Warsaw.<br/>
		/// </remarks>
		bool SwitchToSecondaryWhenPrimaryOutOfAmmo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
