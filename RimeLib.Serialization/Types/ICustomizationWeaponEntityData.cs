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
	/// CustomizationWeaponEntityData, declared in Casablanca, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Tunguska.<br/>
	/// </remarks>
	public interface ICustomizationWeaponEntityData :
		ISpatialEntityData
	{
		/// <remarks>
		/// RotationOnScreen: 'Vec3' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Casablanca, Tunguska.<br/>
		/// </remarks>
		IVec3 RotationOnScreen
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'Realm' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 0 in Casablanca, Tunguska.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimationBinding: 'CustomizationSoldierAnimationBinding' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable in Casablanca, none in Tunguska.<br/>
		/// Default: { CustomizeWeaponSwitch: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Deploy3P: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Deploy: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AnimType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, GripType_LH: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, GripType_RH: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WeaponChooserSignal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WeaponClassSignal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CustomizationScreen: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CustomizeWeapon: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RepresentsLocalPlayer: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, JoinedSquad: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DidAppearOnScreen: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WeaponCharmPosition: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Casablanca, { CustomizeWeaponSwitch: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Deploy3P: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Deploy: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AnimType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WeaponChooserSignal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WeaponClassSignal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CustomizationScreen: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CustomizeWeapon: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RepresentsLocalPlayer: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, JoinedSquad: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DidAppearOnScreen: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Tunguska.<br/>
		/// </remarks>
		ICustomizationSoldierAnimationBinding AnimationBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponSkeleton: 'SkeletonAsset' in Casablanca, Tunguska.<br/>
		/// Flags: none in Casablanca, Tunguska.<br/>
		/// </remarks>
		ISkeletonAsset? WeaponSkeleton
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoadoutSlot: 'BFUILoadoutSlotData' in Casablanca, Tunguska.<br/>
		/// Flags: none in Casablanca, Tunguska.<br/>
		/// </remarks>
		IBFUILoadoutSlotData? LoadoutSlot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponLoadout: 'BFUIWeaponLoadoutObject' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IBFUIWeaponLoadoutObject? WeaponLoadout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScreenPosition: 'Vec2' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Casablanca, Tunguska.<br/>
		/// </remarks>
		IVec2 ScreenPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxPercentageOfScreen: 'Float32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 0.5 in Casablanca, Tunguska.<br/>
		/// </remarks>
		float MaxPercentageOfScreen
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: true in Casablanca, Tunguska.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CenterInFrontOfCamera: 'Boolean' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: false in Casablanca, Tunguska.<br/>
		/// </remarks>
		bool CenterInFrontOfCamera
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShowEmblem: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: true in Casablanca.<br/>
		/// </remarks>
		bool ShowEmblem
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
