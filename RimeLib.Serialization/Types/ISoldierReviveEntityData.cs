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
	/// SoldierReviveEntityData, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface ISoldierReviveEntityData :
		IEntityData
	{
		/// <remarks>
		/// Binding: 'SoldierReviveBinding' in Casablanca.<br/>
		/// Flags: Blittable in Casablanca.<br/>
		/// Default: { Active: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Aborted: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsRevivingActor: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsRevivableActor: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SequenceTime: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsRevivable: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsInjured: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsRagdollOnBack: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ReviverDistance: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ReviverPosition: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ReviveePosition: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ReviveAngle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ReviveeSlopePitch: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ReviveeSlopeRoll: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ReviveType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PredictedRevive: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PredictedReviveType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SkipReviveAnimation: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Casablanca.<br/>
		/// </remarks>
		ISoldierReviveBinding Binding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxDistance: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 10.0 in Casablanca.<br/>
		/// </remarks>
		float MaxDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxVerticalDistance: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 1.0 in Casablanca.<br/>
		/// </remarks>
		float MaxVerticalDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BuddyReviveUnlockAsset: 'UnlockAssetBase' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IUnlockAssetBase? BuddyReviveUnlockAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SyringeReviveHpModifier: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 1.0 in Casablanca.<br/>
		/// </remarks>
		float SyringeReviveHpModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BuddyReviveHpModifier: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 1.0 in Casablanca.<br/>
		/// </remarks>
		float BuddyReviveHpModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SyringeReviveDuration: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 1.0 in Casablanca.<br/>
		/// </remarks>
		float SyringeReviveDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BuddyReviveDuration: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 1.0 in Casablanca.<br/>
		/// </remarks>
		float BuddyReviveDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProhibedWeaponSlotsAfterRevive: 'WeaponSlot[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<WeaponSlot> ProhibedWeaponSlotsAfterRevive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProhibitedWeaponUnlockGuidsAfterRevive: 'Guid[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<Guid> ProhibitedWeaponUnlockGuidsAfterRevive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FollowedPlayer: 'BFUIPlayerObject' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IBFUIPlayerObject? FollowedPlayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxReviveDuration: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 10.0 in Casablanca.<br/>
		/// </remarks>
		float MaxReviveDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinReviveDuration: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0.15 in Casablanca.<br/>
		/// </remarks>
		float MinReviveDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceToGroundChannel: 'FloatChannelData' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IFloatChannelData? DistanceToGroundChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxDistanceToGround: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0.5 in Casablanca.<br/>
		/// </remarks>
		float MaxDistanceToGround
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequireBuddyReviveUnlockAsset: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: true in Casablanca.<br/>
		/// </remarks>
		bool RequireBuddyReviveUnlockAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasFollowedPlayer: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: false in Casablanca.<br/>
		/// </remarks>
		bool HasFollowedPlayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
