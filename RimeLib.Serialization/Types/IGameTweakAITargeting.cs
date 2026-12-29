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
	/// GameTweakAITargeting, declared in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Blittable | ValueType in Havana, Tunguska, Warsaw, Whiteshark, Blittable | Homogeneous | ValueType in Incom, Walrus.<br/>
	/// </remarks>
	public interface IGameTweakAITargeting :
		IAsset
	{
		/// <remarks>
		/// FiringDelayAfterAquiringTarget: 'TinyPiecewiseLinearCurve' in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus, Blittable in Havana, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 } in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		ITinyPiecewiseLinearCurve FiringDelayAfterAquiringTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReaquireTargetDistanceThreshold: 'Float32' in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 5.0 in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float ReaquireTargetDistanceThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FiringDelayAfterReaquiringTarget: 'TinyPiecewiseLinearCurve' in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus, Blittable in Havana, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 } in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		ITinyPiecewiseLinearCurve FiringDelayAfterReaquiringTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeUntilDamageFromStartOfFirstBurst: 'TinyPiecewiseLinearCurve' in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus, Blittable in Havana, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 } in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		ITinyPiecewiseLinearCurve TimeUntilDamageFromStartOfFirstBurst
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeUntilDamageTimeIsFullyRestored: 'TinyPiecewiseLinearCurve' in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus, Blittable in Havana, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 } in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		ITinyPiecewiseLinearCurve TimeUntilDamageTimeIsFullyRestored
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeUntilAccurateFromStartOfFirstDamage: 'TinyPiecewiseLinearCurve' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus, Blittable in Tunguska, Whiteshark.<br/>
		/// Default: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 } in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		ITinyPiecewiseLinearCurve TimeUntilAccurateFromStartOfFirstDamage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeUntilAccurateTimeIsFullyRestored: 'TinyPiecewiseLinearCurve' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus, Blittable in Tunguska, Whiteshark.<br/>
		/// Default: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 } in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		ITinyPiecewiseLinearCurve TimeUntilAccurateTimeIsFullyRestored
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AccuracyPenaltySettings: 'AccuracyPenaltySettings' in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus, Blittable in Havana, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: { SprintMultiplier: 2.0, CrouchMultiplier: 2.0, ProneMultiplier: 2.0, MovingVehicleMultiplier: 2.0, VehicleStillMultiplier: 2.0, SprintSpeed: 5.0, MovingVehicleSpeed: 5.0 } in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IAccuracyPenaltySettings AccuracyPenaltySettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimingAtAngleThreshold: 'Int32' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 5 in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		int AimingAtAngleThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExtrapolateAfterLOSLostTime: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0.0 in Casablanca.<br/>
		/// </remarks>
		float ExtrapolateAfterLOSLostTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSharingRadiusFar: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 5.0 in Casablanca.<br/>
		/// </remarks>
		float TargetSharingRadiusFar
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSharingRadiusNear: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 1.0 in Casablanca.<br/>
		/// </remarks>
		float TargetSharingRadiusNear
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSharingTimeSeenFar: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 3.0 in Casablanca.<br/>
		/// </remarks>
		float TargetSharingTimeSeenFar
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSharingTimeSeenNear: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 1.0 in Casablanca.<br/>
		/// </remarks>
		float TargetSharingTimeSeenNear
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSharingPriority: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 5.0 in Casablanca.<br/>
		/// </remarks>
		float TargetSharingPriority
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSharingDuration: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 5.0 in Casablanca.<br/>
		/// </remarks>
		float TargetSharingDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoundTargeting: 'SoundTargetingData' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		ISoundTargetingData? SoundTargeting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableTargetSharing: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: true in Casablanca.<br/>
		/// </remarks>
		bool EnableTargetSharing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IntervalBetweenAdditionalEnemiesTargetingPlayer: 'Float32' in Havana, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Warsaw.<br/>
		/// Default: 1.0 in Havana, Warsaw.<br/>
		/// </remarks>
		float IntervalBetweenAdditionalEnemiesTargetingPlayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeDelayFromTargetSpottedToAllowFire: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0.5 in Havana.<br/>
		/// </remarks>
		float TimeDelayFromTargetSpottedToAllowFire
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InitialAlertedMinTimeDelayToAllowFire: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 2.0 in Havana.<br/>
		/// </remarks>
		float InitialAlertedMinTimeDelayToAllowFire
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InitialAlertedMaxTimeDelayToAllowFire: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 5.0 in Havana.<br/>
		/// </remarks>
		float InitialAlertedMaxTimeDelayToAllowFire
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxAttackersFrequencyModifier: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 1.0 in Incom, Walrus.<br/>
		/// </remarks>
		float MaxAttackersFrequencyModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
