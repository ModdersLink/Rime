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
	/// IncomMissileEntityData, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// Default of MissileEntityData.MaxTurnAngle: -1.0 in Incom.<br/>
	/// Default of MissileEntityData.CalculatePositionBasedOnVelocity: false in Incom.<br/>
	/// Default of MeshProjectileEntityData.IsAttachable: true in Incom.<br/>
	/// </remarks>
	public interface IIncomMissileEntityData :
		IMissileEntityData
	{
		/// <remarks>
		/// TargetEntity: 'QueryEntityResult' in Incom.<br/>
		/// Flags: Blittable | Homogeneous in Incom.<br/>
		/// Default: { QueryEntityResultUniquID: 0, Unused: 0 } in Incom.<br/>
		/// </remarks>
		IQueryEntityResult TargetEntity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaterialsToPenetrate: 'IncomMissileEntityPenetrableMaterial[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<IIncomMissileEntityPenetrableMaterial> MaterialsToPenetrate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MissileConfig: 'IncomMissileConfig' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomMissileConfig? MissileConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TurnRateOverDistanceCurve: 'FloatCurve' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IFloatCurve? TurnRateOverDistanceCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TurnRateModifierBaseOnNormalizedSpeed: 'FloatCurve' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IFloatCurve? TurnRateModifierBaseOnNormalizedSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TurnRateModifierBaseOnDistance: 'FloatCurve' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IFloatCurve? TurnRateModifierBaseOnDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TurnRateModifierAngleDelta: 'FloatCurve' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IFloatCurve? TurnRateModifierAngleDelta
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TurnRateModifierBasedOnAngularVelocity: 'FloatCurve' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IFloatCurve? TurnRateModifierBasedOnAngularVelocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TurnRateOverDistanceAfterNearMissCurve: 'FloatCurve' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IFloatCurve? TurnRateOverDistanceAfterNearMissCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SuccessfulHitCockpitFeedbackConfig: 'StarshipCockpitExplosionMotionFeedbackParamsConfig' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IStarshipCockpitExplosionMotionFeedbackParamsConfig? SuccessfulHitCockpitFeedbackConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LatestCollisionResultType: 'QueryEntityFilter' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0 in Incom.<br/>
		/// </remarks>
		QueryEntityFilter LatestCollisionResultType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpeedScale: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 1.0 in Incom.<br/>
		/// </remarks>
		float SpeedScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetLockType: 'Int32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0 in Incom.<br/>
		/// </remarks>
		int TargetLockType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InterceptLogicDistance: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 250.0 in Incom.<br/>
		/// </remarks>
		float InterceptLogicDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnoreDamageFromCapitalShipDuration: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 1.0 in Incom.<br/>
		/// </remarks>
		float IgnoreDamageFromCapitalShipDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnoreTeamOverride: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: false in Incom.<br/>
		/// </remarks>
		bool IgnoreTeamOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsLockingMissile: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: true in Incom.<br/>
		/// </remarks>
		bool IsLockingMissile
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsAffectedByCountermeasures: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: true in Incom.<br/>
		/// </remarks>
		bool IsAffectedByCountermeasures
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsAffectedByCorruption: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: true in Incom.<br/>
		/// </remarks>
		bool IsAffectedByCorruption
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsAffectedByDecoyMissile: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: true in Incom.<br/>
		/// </remarks>
		bool IsAffectedByDecoyMissile
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShouldSurvivePlayerOwnerDestruction: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: true in Incom.<br/>
		/// </remarks>
		bool ShouldSurvivePlayerOwnerDestruction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseInterceptLogic: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: false in Incom.<br/>
		/// </remarks>
		bool UseInterceptLogic
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableServerLatency: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: false in Incom.<br/>
		/// </remarks>
		bool DisableServerLatency
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ApplyShieldBuffOnCollision: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: false in Incom.<br/>
		/// </remarks>
		bool ApplyShieldBuffOnCollision
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnExplosionOnHitLocalPlayer: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: false in Incom.<br/>
		/// </remarks>
		bool SpawnExplosionOnHitLocalPlayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DetonateOnAttach: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: true in Incom.<br/>
		/// </remarks>
		bool DetonateOnAttach
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShouldIgnoreDamageFromCapitalShip: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: false in Incom.<br/>
		/// </remarks>
		bool ShouldIgnoreDamageFromCapitalShip
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
