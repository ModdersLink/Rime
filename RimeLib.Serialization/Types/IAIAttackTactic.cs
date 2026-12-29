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
	/// AIAttackTactic, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface IAIAttackTactic :
		ICoverTactic
	{
		/// <remarks>
		/// SquadCoverQuery: 'CoverQueryData' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		ICoverQueryData? SquadCoverQuery
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProtectionCoverQuery: 'CoverQueryData' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		ICoverQueryData? ProtectionCoverQuery
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HideCoverQuery: 'CoverQueryData' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		ICoverQueryData? HideCoverQuery
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetlessQuery: 'CoverQueryData' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		ICoverQueryData? TargetlessQuery
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ValidCoverQuery: 'CoverQueryData' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		ICoverQueryData? ValidCoverQuery
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CoverRequestSettings: 'AttackCoverRequestSettings' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca.<br/>
		/// Default: { MinimumTimeInCoverToRequest: 1.0, MaximumTimeInCoverToRequest: 6.0, MinimumTimeIntervalToRequestProtectiveCover: 2.5, MaximumTimeIntervalToRequestProtectiveCover: 5.0, MinimumTimeInCoverAfterTargetLost: 10.0, MaximumTimeInCoverAfterTargetLost: 20.0, MinimumTimeInCoverAfterTargetLOFLost: 100.0, MaximumTimeInCoverAfterTargetLOFLost: 120.0, DistanceToTargetCompromisedThreshold: 6.0, MinimumDistanceToTarget: 5.0, MinimumDistanceToTargetVehicle: 30.0, TimeRequiredAfterShotAtToRequestGoalCover: 30.0, MinimumInitialDelay: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 }, MaximumInitialDelay: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 }, AdvanceOnTargetSettings: { MinimumTimeInCoverToRequest: 1.0, MaximumTimeInCoverToRequest: 6.0 }, TryAdvanceEvenIfAlreadyInWeaponRange: false, UseTacticalInsteadOfValidCoverWhenHavingBeenInCombat: false } in Casablanca.<br/>
		/// </remarks>
		IAttackCoverRequestSettings CoverRequestSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IndoorCoverRequestSettings: 'AttackCoverRequestSettings' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca.<br/>
		/// Default: { MinimumTimeInCoverToRequest: 1.0, MaximumTimeInCoverToRequest: 6.0, MinimumTimeIntervalToRequestProtectiveCover: 2.5, MaximumTimeIntervalToRequestProtectiveCover: 5.0, MinimumTimeInCoverAfterTargetLost: 10.0, MaximumTimeInCoverAfterTargetLost: 20.0, MinimumTimeInCoverAfterTargetLOFLost: 100.0, MaximumTimeInCoverAfterTargetLOFLost: 120.0, DistanceToTargetCompromisedThreshold: 6.0, MinimumDistanceToTarget: 5.0, MinimumDistanceToTargetVehicle: 30.0, TimeRequiredAfterShotAtToRequestGoalCover: 30.0, MinimumInitialDelay: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 }, MaximumInitialDelay: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 }, AdvanceOnTargetSettings: { MinimumTimeInCoverToRequest: 1.0, MaximumTimeInCoverToRequest: 6.0 }, TryAdvanceEvenIfAlreadyInWeaponRange: false, UseTacticalInsteadOfValidCoverWhenHavingBeenInCombat: false } in Casablanca.<br/>
		/// </remarks>
		IAttackCoverRequestSettings IndoorCoverRequestSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutdoorCoverRequestSettings: 'AttackCoverRequestSettings' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca.<br/>
		/// Default: { MinimumTimeInCoverToRequest: 1.0, MaximumTimeInCoverToRequest: 6.0, MinimumTimeIntervalToRequestProtectiveCover: 2.5, MaximumTimeIntervalToRequestProtectiveCover: 5.0, MinimumTimeInCoverAfterTargetLost: 10.0, MaximumTimeInCoverAfterTargetLost: 20.0, MinimumTimeInCoverAfterTargetLOFLost: 100.0, MaximumTimeInCoverAfterTargetLOFLost: 120.0, DistanceToTargetCompromisedThreshold: 6.0, MinimumDistanceToTarget: 5.0, MinimumDistanceToTargetVehicle: 30.0, TimeRequiredAfterShotAtToRequestGoalCover: 30.0, MinimumInitialDelay: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 }, MaximumInitialDelay: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 }, AdvanceOnTargetSettings: { MinimumTimeInCoverToRequest: 1.0, MaximumTimeInCoverToRequest: 6.0 }, TryAdvanceEvenIfAlreadyInWeaponRange: false, UseTacticalInsteadOfValidCoverWhenHavingBeenInCombat: false } in Casablanca.<br/>
		/// </remarks>
		IAttackCoverRequestSettings OutdoorCoverRequestSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProjectileSettings: 'ProjectileSettings' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IProjectileSettings? ProjectileSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeleeProjectileSettings: 'ProjectileSettings' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IProjectileSettings? MeleeProjectileSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CombatIntensity: 'AICombatIntensity' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0 in Casablanca.<br/>
		/// </remarks>
		AICombatIntensity CombatIntensity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReevaluateCoversWhileHiding: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: false in Casablanca.<br/>
		/// </remarks>
		bool ReevaluateCoversWhileHiding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
