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
	/// AttackSettings, declared in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IAttackSettings :
		IDataContainer
	{
		/// <remarks>
		/// GoalCoverQuery: 'CoverQueryData' in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		ICoverQueryData? GoalCoverQuery
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProtectionCoverQuery: 'CoverQueryData' in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		ICoverQueryData? ProtectionCoverQuery
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HideCoverQuery: 'CoverQueryData' in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		ICoverQueryData? HideCoverQuery
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ValidCoverQuery: 'CoverQueryData' in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		ICoverQueryData? ValidCoverQuery
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoveSettings: 'MoveSettings' in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IMoveSettings? MoveSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CoverSettings: 'CoverControlSettings' in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		ICoverControlSettings? CoverSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CoverRequestSettings: 'AttackCoverRequestSettings' in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Havana, Tunguska, Warsaw, Whiteshark, none in Incom, Walrus.<br/>
		/// Default: { MinimumTimeInCoverToRequest: 1.0, MaximumTimeInCoverToRequest: 6.0, MinimumTimeIntervalToRequestProtectiveCover: 2.5, MaximumTimeIntervalToRequestProtectiveCover: 5.0, MinimumTimeInCoverAfterTargetLost: 10.0, MaximumTimeInCoverAfterTargetLost: 20.0, DistanceToTargetCompromisedThreshold: 6.0, MinimumDistanceToTarget: 5.0, MinimumInitialDelay: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 }, MaximumInitialDelay: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 } } in Havana, Warsaw, { TargetLostLastSeenDistanceMultiplier: null, MinimumInitialDelay: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 }, MaximumInitialDelay: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 }, AdvanceOnTargetSettings: { MinimumTimeInCoverToRequest: 1.0, MaximumTimeInCoverToRequest: 6.0 }, MinimumTimeInCoverToRequest: 1.0, MaximumTimeInCoverToRequest: 6.0, MinimumTimeBetweenGoalCoverRequests: 2.0, MinimumTimeIntervalToRequestProtectiveCover: 999.0, MaximumTimeIntervalToRequestProtectiveCover: 999.0, MaxDistOutsideWeaponRangeToRequestProtectiveCover: 100.0, MinPathDistToRequestProtectiveCover: -1.0, MinimumTimeIntervalToRequestHideCover: 5.0, MaximumTimeIntervalToRequestHideCover: 10.0, MinimumTimeInCoverAfterTargetLost: 10.0, MaximumTimeInCoverAfterTargetLost: 20.0, MinimumTimeInCoverAfterTargetLOFLost: 100.0, MaximumTimeInCoverAfterTargetLOFLost: 120.0, DistanceToTargetCompromisedThreshold: 6.0, MinimumDistanceToTarget: 5.0, MinimumDistanceToTargetVehicle: 30.0, TimeRequiredAfterShotAtToRequestGoalCover: 30.0, IgnoreShotAtFromAIs: false, TryAdvanceEvenIfAlreadyInWeaponRange: false, UseTacticalInsteadOfValidCoverWhenHavingBeenInCombat: false } in Incom, Walrus, { MinimumTimeInCoverToRequest: 1.0, MaximumTimeInCoverToRequest: 6.0, MinimumTimeIntervalToRequestProtectiveCover: 2.5, MaximumTimeIntervalToRequestProtectiveCover: 5.0, MinimumTimeInCoverAfterTargetLost: 10.0, MaximumTimeInCoverAfterTargetLost: 20.0, MinimumTimeInCoverAfterTargetLOFLost: 100.0, MaximumTimeInCoverAfterTargetLOFLost: 120.0, DistanceToTargetCompromisedThreshold: 6.0, MinimumDistanceToTarget: 5.0, MinimumDistanceToTargetVehicle: 30.0, TimeRequiredAfterShotAtToRequestGoalCover: 30.0, MinimumInitialDelay: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 }, MaximumInitialDelay: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 }, AdvanceOnTargetSettings: { MinimumTimeInCoverToRequest: 1.0, MaximumTimeInCoverToRequest: 6.0 }, TryAdvanceEvenIfAlreadyInWeaponRange: false, UseTacticalInsteadOfValidCoverWhenHavingBeenInCombat: false } in Tunguska, { MinimumTimeInCoverToRequest: 1.0, MaximumTimeInCoverToRequest: 6.0, MinimumTimeIntervalToRequestProtectiveCover: 2.5, MaximumTimeIntervalToRequestProtectiveCover: 5.0, MinimumTimeInCoverAfterTargetLost: 10.0, MaximumTimeInCoverAfterTargetLost: 20.0, MinimumTimeInCoverAfterTargetLOFLost: 100.0, MaximumTimeInCoverAfterTargetLOFLost: 120.0, DistanceToTargetCompromisedThreshold: 6.0, MinimumDistanceToTarget: 5.0, MinimumInitialDelay: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 }, MaximumInitialDelay: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 } } in Whiteshark.<br/>
		/// </remarks>
		IAttackCoverRequestSettings CoverRequestSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IndoorCoverRequestSettings: 'AttackCoverRequestSettings' in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Havana, Tunguska, Warsaw, Whiteshark, none in Incom, Walrus.<br/>
		/// Default: { MinimumTimeInCoverToRequest: 1.0, MaximumTimeInCoverToRequest: 6.0, MinimumTimeIntervalToRequestProtectiveCover: 2.5, MaximumTimeIntervalToRequestProtectiveCover: 5.0, MinimumTimeInCoverAfterTargetLost: 10.0, MaximumTimeInCoverAfterTargetLost: 20.0, DistanceToTargetCompromisedThreshold: 6.0, MinimumDistanceToTarget: 5.0, MinimumInitialDelay: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 }, MaximumInitialDelay: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 } } in Havana, Warsaw, { TargetLostLastSeenDistanceMultiplier: null, MinimumInitialDelay: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 }, MaximumInitialDelay: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 }, AdvanceOnTargetSettings: { MinimumTimeInCoverToRequest: 1.0, MaximumTimeInCoverToRequest: 6.0 }, MinimumTimeInCoverToRequest: 1.0, MaximumTimeInCoverToRequest: 6.0, MinimumTimeBetweenGoalCoverRequests: 2.0, MinimumTimeIntervalToRequestProtectiveCover: 999.0, MaximumTimeIntervalToRequestProtectiveCover: 999.0, MaxDistOutsideWeaponRangeToRequestProtectiveCover: 100.0, MinPathDistToRequestProtectiveCover: -1.0, MinimumTimeIntervalToRequestHideCover: 5.0, MaximumTimeIntervalToRequestHideCover: 10.0, MinimumTimeInCoverAfterTargetLost: 10.0, MaximumTimeInCoverAfterTargetLost: 20.0, MinimumTimeInCoverAfterTargetLOFLost: 100.0, MaximumTimeInCoverAfterTargetLOFLost: 120.0, DistanceToTargetCompromisedThreshold: 6.0, MinimumDistanceToTarget: 5.0, MinimumDistanceToTargetVehicle: 30.0, TimeRequiredAfterShotAtToRequestGoalCover: 30.0, IgnoreShotAtFromAIs: false, TryAdvanceEvenIfAlreadyInWeaponRange: false, UseTacticalInsteadOfValidCoverWhenHavingBeenInCombat: false } in Incom, Walrus, { MinimumTimeInCoverToRequest: 1.0, MaximumTimeInCoverToRequest: 6.0, MinimumTimeIntervalToRequestProtectiveCover: 2.5, MaximumTimeIntervalToRequestProtectiveCover: 5.0, MinimumTimeInCoverAfterTargetLost: 10.0, MaximumTimeInCoverAfterTargetLost: 20.0, MinimumTimeInCoverAfterTargetLOFLost: 100.0, MaximumTimeInCoverAfterTargetLOFLost: 120.0, DistanceToTargetCompromisedThreshold: 6.0, MinimumDistanceToTarget: 5.0, MinimumDistanceToTargetVehicle: 30.0, TimeRequiredAfterShotAtToRequestGoalCover: 30.0, MinimumInitialDelay: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 }, MaximumInitialDelay: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 }, AdvanceOnTargetSettings: { MinimumTimeInCoverToRequest: 1.0, MaximumTimeInCoverToRequest: 6.0 }, TryAdvanceEvenIfAlreadyInWeaponRange: false, UseTacticalInsteadOfValidCoverWhenHavingBeenInCombat: false } in Tunguska, { MinimumTimeInCoverToRequest: 1.0, MaximumTimeInCoverToRequest: 6.0, MinimumTimeIntervalToRequestProtectiveCover: 2.5, MaximumTimeIntervalToRequestProtectiveCover: 5.0, MinimumTimeInCoverAfterTargetLost: 10.0, MaximumTimeInCoverAfterTargetLost: 20.0, MinimumTimeInCoverAfterTargetLOFLost: 100.0, MaximumTimeInCoverAfterTargetLOFLost: 120.0, DistanceToTargetCompromisedThreshold: 6.0, MinimumDistanceToTarget: 5.0, MinimumInitialDelay: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 }, MaximumInitialDelay: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 } } in Whiteshark.<br/>
		/// </remarks>
		IAttackCoverRequestSettings IndoorCoverRequestSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutdoorCoverRequestSettings: 'AttackCoverRequestSettings' in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Havana, Tunguska, Warsaw, Whiteshark, none in Incom, Walrus.<br/>
		/// Default: { MinimumTimeInCoverToRequest: 1.0, MaximumTimeInCoverToRequest: 6.0, MinimumTimeIntervalToRequestProtectiveCover: 2.5, MaximumTimeIntervalToRequestProtectiveCover: 5.0, MinimumTimeInCoverAfterTargetLost: 10.0, MaximumTimeInCoverAfterTargetLost: 20.0, DistanceToTargetCompromisedThreshold: 6.0, MinimumDistanceToTarget: 5.0, MinimumInitialDelay: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 }, MaximumInitialDelay: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 } } in Havana, Warsaw, { TargetLostLastSeenDistanceMultiplier: null, MinimumInitialDelay: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 }, MaximumInitialDelay: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 }, AdvanceOnTargetSettings: { MinimumTimeInCoverToRequest: 1.0, MaximumTimeInCoverToRequest: 6.0 }, MinimumTimeInCoverToRequest: 1.0, MaximumTimeInCoverToRequest: 6.0, MinimumTimeBetweenGoalCoverRequests: 2.0, MinimumTimeIntervalToRequestProtectiveCover: 999.0, MaximumTimeIntervalToRequestProtectiveCover: 999.0, MaxDistOutsideWeaponRangeToRequestProtectiveCover: 100.0, MinPathDistToRequestProtectiveCover: -1.0, MinimumTimeIntervalToRequestHideCover: 5.0, MaximumTimeIntervalToRequestHideCover: 10.0, MinimumTimeInCoverAfterTargetLost: 10.0, MaximumTimeInCoverAfterTargetLost: 20.0, MinimumTimeInCoverAfterTargetLOFLost: 100.0, MaximumTimeInCoverAfterTargetLOFLost: 120.0, DistanceToTargetCompromisedThreshold: 6.0, MinimumDistanceToTarget: 5.0, MinimumDistanceToTargetVehicle: 30.0, TimeRequiredAfterShotAtToRequestGoalCover: 30.0, IgnoreShotAtFromAIs: false, TryAdvanceEvenIfAlreadyInWeaponRange: false, UseTacticalInsteadOfValidCoverWhenHavingBeenInCombat: false } in Incom, Walrus, { MinimumTimeInCoverToRequest: 1.0, MaximumTimeInCoverToRequest: 6.0, MinimumTimeIntervalToRequestProtectiveCover: 2.5, MaximumTimeIntervalToRequestProtectiveCover: 5.0, MinimumTimeInCoverAfterTargetLost: 10.0, MaximumTimeInCoverAfterTargetLost: 20.0, MinimumTimeInCoverAfterTargetLOFLost: 100.0, MaximumTimeInCoverAfterTargetLOFLost: 120.0, DistanceToTargetCompromisedThreshold: 6.0, MinimumDistanceToTarget: 5.0, MinimumDistanceToTargetVehicle: 30.0, TimeRequiredAfterShotAtToRequestGoalCover: 30.0, MinimumInitialDelay: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 }, MaximumInitialDelay: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 }, AdvanceOnTargetSettings: { MinimumTimeInCoverToRequest: 1.0, MaximumTimeInCoverToRequest: 6.0 }, TryAdvanceEvenIfAlreadyInWeaponRange: false, UseTacticalInsteadOfValidCoverWhenHavingBeenInCombat: false } in Tunguska, { MinimumTimeInCoverToRequest: 1.0, MaximumTimeInCoverToRequest: 6.0, MinimumTimeIntervalToRequestProtectiveCover: 2.5, MaximumTimeIntervalToRequestProtectiveCover: 5.0, MinimumTimeInCoverAfterTargetLost: 10.0, MaximumTimeInCoverAfterTargetLost: 20.0, MinimumTimeInCoverAfterTargetLOFLost: 100.0, MaximumTimeInCoverAfterTargetLOFLost: 120.0, DistanceToTargetCompromisedThreshold: 6.0, MinimumDistanceToTarget: 5.0, MinimumInitialDelay: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 }, MaximumInitialDelay: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 } } in Whiteshark.<br/>
		/// </remarks>
		IAttackCoverRequestSettings OutdoorCoverRequestSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProjectileSettings: 'ProjectileSettings' in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IProjectileSettings? ProjectileSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CombatIntensity: 'AICombatIntensity' in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0 in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		AICombatIntensity CombatIntensity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinCoverDistance: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 3.0 in Havana.<br/>
		/// </remarks>
		float MinCoverDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxCoverDistance: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 1024.0 in Havana.<br/>
		/// </remarks>
		float MaxCoverDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxCoverDistanceNotReachable: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 1024.0 in Havana.<br/>
		/// </remarks>
		float MaxCoverDistanceNotReachable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForcedMoveCoverQuery: 'CoverQueryData' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// </remarks>
		ICoverQueryData? ForcedMoveCoverQuery
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeleeProjectileSettings: 'ProjectileSettings' in Incom, Tunguska, Walrus.<br/>
		/// Flags: none in Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		IProjectileSettings? MeleeProjectileSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
