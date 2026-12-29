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
	/// CorrectedWeaponFiringNetStateData, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Glacier, Kingston.<br/>
	/// </remarks>
	public interface ICorrectedWeaponFiringNetStateData
	{
		/// <summary>
		/// The type of CorrectedWeaponFiringNetStateData.ReloadTimeMultiplier, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Glacier.<br/>
		/// float: 'Float32' from Kingston.<br/>
		/// </remarks>
		public union ReloadTimeMultiplierUnion(int, float);

		/// <remarks>
		/// LastWeaponState: 'WeaponState' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 3 in Glacier, 4 in Kingston.<br/>
		/// </remarks>
		WeaponState LastWeaponState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponState: 'WeaponState' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 3 in Glacier, 4 in Kingston.<br/>
		/// </remarks>
		WeaponState WeaponState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NextWeaponState: 'WeaponState' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 3 in Glacier, 4 in Kingston.<br/>
		/// </remarks>
		WeaponState NextWeaponState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrimaryFireAmmo: 'CorrectionWeaponAmmoNetStateData' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Kingston.<br/>
		/// Default: { ProjectilesLoaded: 0, ProjectilesInMagazines: 0, NumberOfProjectilesToFire: 0, ProjectilesAddedSinceReloadStart: 0, BoltActionShotsCount: 0 } in Glacier, { ProjectilesLoaded: 0, ProjectilesInMagazines: 0, NumberOfProjectilesToFire: 0, _field_0xc2459e34: -1, ProjectilesAddedSinceReloadStart: 0 } in Kingston.<br/>
		/// </remarks>
		ICorrectionWeaponAmmoNetStateData PrimaryFireAmmo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrimaryFireOverheat: 'CorrectionWeaponOverheatingNetStateData' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Kingston.<br/>
		/// Default: { IsOverheated: false, OverheatingCooldownAllowed: true, Heat: 0.0, OverheatTimer: 0.0, OverHeatDropDelay: 0.0 } in Glacier, Kingston.<br/>
		/// </remarks>
		ICorrectionWeaponOverheatingNetStateData PrimaryFireOverheat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrimaryFireAutoReplenish: 'CorrectionWeaponAutoReplenishNetStateData' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Kingston.<br/>
		/// Default: { AutoReplenishDecimalProgressTickingDown: 0.0, PassiveAutoReplenishPool: 0, AutoReplenishAllowed: true, AutoReplenishHappened: false } in Glacier, { AutoReplenishDecimalProgressTickingDown: 0.0, PassiveAutoReplenishPool: 0, AutoReplenishAllowed: true } in Kingston.<br/>
		/// </remarks>
		ICorrectionWeaponAutoReplenishNetStateData PrimaryFireAutoReplenish
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RareState: 'CorrectionWeaponFiringRareNetStateData' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Kingston.<br/>
		/// Default: { PendingFireType: 0, PendingFirePressedTick: 0, ReloadStage: 0, ReloadInfoIndex: 0, _field_0xbf86f711: false, WaitForFireRelease: false, WaitForSecondaryFireRelease: false, WaitForZoomRelease: false, CancelHoldAndRelease: 0, ReloadWasInterrupted: false, PrimaryFireTriggeredLastFrame: false, CurrentFireModeIndex: 0, PostSprintBoltAction: false, UseForgivingFireTriggerPullWeight: false, ChargeUp: 0, HasAliveProjectiles: false, ShotFiredWhileReplenishing: false, _field_0x0730ca38: false } in Glacier, { PendingFireType: 0, PendingFirePressedTick: 0, ReloadStage: 0, ReloadInfoIndex: 0, IsDetonatorActive: false, WaitForFireRelease: false, WaitForSecondaryFireRelease: false, UsePlayerExtrapolation: false, CancelHoldAndRelease: 0, ReloadWasInterrupted: false, PrimaryFireTriggeredLastFrame: false, CurrentFireModeIndex: 0, PostSprintBoltAction: false, UseForgivingFireTriggerPullWeight: false, ChargeUp: 0, HasAliveProjectiles: false, ShotFiredWhileReplenishing: false } in Kingston.<br/>
		/// </remarks>
		ICorrectionWeaponFiringRareNetStateData RareState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SharedAmmo: 'CorrectionSharedAmmoNetStateData' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { UseSharedAmmo: false, SharedAmmoReloadPerformed: false, SharedAmmoAmount: 0, SharedAmmoType: 0, SharedAmmoUsedInLastReload: 0 } in Glacier.<br/>
		/// </remarks>
		ICorrectionSharedAmmoNetStateData SharedAmmo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeToWait: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float TimeToWait
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SwitchCooldownTimer: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float SwitchCooldownTimer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HoldReleaseMinDelay: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float HoldReleaseMinDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StateData: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float StateData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CallbackState: 'CorrectedWeaponFiringCallbackStateData' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Kingston.<br/>
		/// Default: { Called: 0, PowerModifier: 0.0, HoldAndReleaseCancelled: false } in Glacier, Kingston.<br/>
		/// </remarks>
		ICorrectedWeaponFiringCallbackStateData CallbackState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReloadTimeMultiplier: 'Int32' in Glacier, 'Float32' in Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 100 in Glacier, 1.0 in Kingston.<br/>
		/// </remarks>
		ReloadTimeMultiplierUnion ReloadTimeMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrimaryFireDownPrevFrame: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool PrimaryFireDownPrevFrame
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FireLogicType: 'FireLogicType' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Kingston.<br/>
		/// </remarks>
		FireLogicType FireLogicType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ModifiedFireLogicType: 'FireLogicType' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 7 in Kingston.<br/>
		/// </remarks>
		FireLogicType ModifiedFireLogicType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xe9952f1c: 'Int32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: -1 in Kingston.<br/>
		/// </remarks>
		int _field_0xe9952f1c
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
