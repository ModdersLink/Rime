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
	/// SoldierSuppressionComponentData, declared in Casablanca, Glacier, Havana, Incom, Kingston, MOHW, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Havana, Incom, Kingston, MOHW, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface ISoldierSuppressionComponentData :
		IGameComponentData,
		IComponentData
	{
		/// <remarks>
		/// ReactionToSuppression: 'SuppressionReactionData' in Casablanca, Glacier, Havana, Incom, Kingston, MOHW, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus, Blittable in Glacier, Havana, Kingston, Tunguska, Warsaw, Whiteshark, none in MOHW, Venice.<br/>
		/// Default: { SuppressionHighThreshold: 0.2, SuppressionLowThreshold: 0.1, SuppressionUIThreshold: 0.15 } in Casablanca, Havana, Incom, Tunguska, Venice, Walrus, Warsaw, Whiteshark, { SuppressionMaxThreshold: 100.0, SuppressionMinThreshold: 10.0 } in Glacier, { SuppressionUIThreshold: 0.15, SuppressionHighThreshold: 0.2, SuppressionLowThreshold: 0.1 } in Kingston.<br/>
		/// </remarks>
		ISuppressionReactionData ReactionToSuppression
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReactionToSuppressionOverrides: 'SuppressionReactionOverrideData[]' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: none in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		IList<ISuppressionReactionOverrideData> ReactionToSuppressionOverrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SuppressionResistModifier: 'Float32' in Casablanca, Glacier, Havana, Incom, Kingston, MOHW, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Incom, Kingston, MOHW, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 1.0 in Casablanca, Glacier, Havana, Incom, Kingston, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float SuppressionResistModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SuppressionBoostModifier: 'Float32' in Casablanca, Glacier, Havana, Incom, Kingston, MOHW, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Incom, Kingston, MOHW, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 1.0 in Casablanca, Glacier, Havana, Incom, Kingston, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float SuppressionBoostModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxDistanceForSuppression: 'Float32' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: 2.0 in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		float MaxDistanceForSuppression
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SuppressionDecayCurve: 'FloatCurve' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		IFloatCurve? SuppressionDecayCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FallOffDelay: 'Float32' in Casablanca, Havana, Incom, Kingston, MOHW, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Incom, Kingston, MOHW, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 2.0 in Casablanca, Havana, Incom, Kingston, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float FallOffDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FallOffMultiplier: 'Float32' in Casablanca, Havana, Incom, Kingston, MOHW, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Incom, Kingston, MOHW, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 1.0 in Casablanca, Havana, Incom, Kingston, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float FallOffMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SuppressedEffectTimescale: 'Float32' in Casablanca, Glacier, Havana, Incom, Kingston, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Incom, Kingston, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0.1 in Casablanca, Glacier, Havana, Incom, Kingston, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float SuppressedEffectTimescale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResetBlockThresholdWhenBelow: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 0.0 in Casablanca, Kingston.<br/>
		/// </remarks>
		float ResetBlockThresholdWhenBelow
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DoNotUpdateBlockThresholdForSuppressionAbove: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 100.0 in Casablanca, Kingston.<br/>
		/// </remarks>
		float DoNotUpdateBlockThresholdForSuppressionAbove
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SuppressionAbortsHealthRegeneration: 'Boolean' in Casablanca, Havana, Incom, Kingston, MOHW, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Incom, Kingston, MOHW, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: false in Casablanca, Havana, Incom, Kingston, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool SuppressionAbortsHealthRegeneration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CheckLineOfSight: 'Boolean' in Casablanca, Glacier, Havana, Incom, Kingston, MOHW, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Incom, Kingston, MOHW, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Glacier, Havana, Incom, Kingston, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool CheckLineOfSight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsAISuppressed: 'Boolean' in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool IsAISuppressed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockAddingSuppressionLowerThenPrevious: 'Boolean' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: false in Casablanca, Kingston.<br/>
		/// </remarks>
		bool BlockAddingSuppressionLowerThenPrevious
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SuppressionLevelWriteEnabled: 'Boolean' in Casablanca, Havana, Incom, Kingston, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Incom, Kingston, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: true in Casablanca, Havana, Incom, Kingston, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool SuppressionLevelWriteEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnoreBulletSuppression: 'Boolean' in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool IgnoreBulletSuppression
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnoreExplosionSuppression: 'Boolean' in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool IgnoreExplosionSuppression
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnoreGasSuppression: 'Boolean' in Casablanca, Havana, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: false in Casablanca, Havana, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool IgnoreGasSuppression
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnoreFireSuppression: 'Boolean' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: false in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		bool IgnoreFireSuppression
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SuppressionValueChannel: 'MotionMachinePublicIntChannelData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IMotionMachinePublicIntChannelData? SuppressionValueChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HighSuppressionDecreaseCoefficients: 'Float32[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<float> HighSuppressionDecreaseCoefficients
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsSuppressedChannel: 'MotionMachinePublicBoolChannelData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IMotionMachinePublicBoolChannelData? IsSuppressedChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LowSuppressionDecreaseRate: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 1.0 in Glacier.<br/>
		/// </remarks>
		float LowSuppressionDecreaseRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HighSuppressionDecreaseDelay: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 5.5 in Glacier.<br/>
		/// </remarks>
		float HighSuppressionDecreaseDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SuppressionCooldown: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.0 in Glacier.<br/>
		/// </remarks>
		float SuppressionCooldown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FireSuperiorityModifier: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 1.0 in Glacier.<br/>
		/// </remarks>
		float FireSuperiorityModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LowSuppressionDecreaseDelay: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 5.5 in Glacier.<br/>
		/// </remarks>
		float LowSuppressionDecreaseDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SuppressionWriteEnabled: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool SuppressionWriteEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SuppressionDecay: 'Float32' in Havana, Incom, MOHW, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Incom, MOHW, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 1.0 in Havana, Incom, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float SuppressionDecay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SuppressionSphereRadius: 'Float32' in Havana, Incom, MOHW, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Incom, MOHW, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 2.5 in Havana, Incom, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float SuppressionSphereRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GasSuppressionDamageMultiplier: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 2.0 in Havana.<br/>
		/// </remarks>
		float GasSuppressionDamageMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
