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
	/// AutoLockWeaponFiringData, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface IAutoLockWeaponFiringData :
		IStarshipWeaponFiringData
	{
		/// <remarks>
		/// AutoLockWeaponFiringRadiusAttribute: 'IncomAttributeFloat' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomAttributeFloat? AutoLockWeaponFiringRadiusAttribute
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoLockWeaponConeAngleAttribute: 'IncomAttributeFloat' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomAttributeFloat? AutoLockWeaponConeAngleAttribute
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxNumberOfAutoLocksPerTargetAttribute: 'IncomAttributeInt' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomAttributeInt? MaxNumberOfAutoLocksPerTargetAttribute
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScoreOverDistance: 'FloatCurve' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IFloatCurve? ScoreOverDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScoreOverAngle: 'FloatCurve' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IFloatCurve? ScoreOverAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScoreOverNormalizedHealth: 'FloatCurve' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IFloatCurve? ScoreOverNormalizedHealth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetPrioritisationSettings: 'TargetPrioritisationSettings' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		ITargetPrioritisationSettings? TargetPrioritisationSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProjectileTags: 'UInt32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0 in Incom.<br/>
		/// </remarks>
		uint ProjectileTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IncomingProjectileScoreBonus: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 1000.0 in Incom.<br/>
		/// </remarks>
		float IncomingProjectileScoreBonus
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentTargetScoreBonus: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0.0 in Incom.<br/>
		/// </remarks>
		float CurrentTargetScoreBonus
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoLockOverrideTarget: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: false in Incom.<br/>
		/// </remarks>
		bool AutoLockOverrideTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoLockOnTaggedTarget: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: false in Incom.<br/>
		/// </remarks>
		bool AutoLockOnTaggedTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShouldTargetNeutrals: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: false in Incom.<br/>
		/// </remarks>
		bool ShouldTargetNeutrals
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShouldTargetFriendlies: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: false in Incom.<br/>
		/// </remarks>
		bool ShouldTargetFriendlies
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShouldTargetEnemies: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: true in Incom.<br/>
		/// </remarks>
		bool ShouldTargetEnemies
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShouldPlayFeedbackForTarget: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: false in Incom.<br/>
		/// </remarks>
		bool ShouldPlayFeedbackForTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
