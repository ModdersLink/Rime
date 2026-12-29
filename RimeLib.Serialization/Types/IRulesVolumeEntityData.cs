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
	/// RulesVolumeEntityData, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IRulesVolumeEntityData :
		ISpatialEntityData
	{
		/// <remarks>
		/// VolumeType: 'RulesVolumeType' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0 in DAI.<br/>
		/// </remarks>
		RulesVolumeType VolumeType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VisualEffect: 'EffectBlueprint' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IEffectBlueprint? VisualEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaterialPair: 'MaterialDecl' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { Packed: 0 } in DAI.<br/>
		/// </remarks>
		IMaterialDecl MaterialPair
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VolumeTransform: 'TransformProvider' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		ITransformProvider? VolumeTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Parameter: 'Float32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0.0 in DAI.<br/>
		/// </remarks>
		float Parameter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PropertyTest: 'BWAbilityDesignerProperty' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// Default: { Property: -1, Value: null } in DAI.<br/>
		/// </remarks>
		IBWAbilityDesignerProperty PropertyTest
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PropertyTestComparison: 'RulesVolumePropertyTestOperation' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0 in DAI.<br/>
		/// </remarks>
		RulesVolumePropertyTestOperation PropertyTestComparison
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxIncomingAngle: 'Float32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 180.0 in DAI.<br/>
		/// </remarks>
		float MaxIncomingAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimelineAppliedToMeleeAttackerOnMeleeAttack: 'BWTimelineReference' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// Default: { Timeline: null } in DAI.<br/>
		/// </remarks>
		IBWTimelineReference TimelineAppliedToMeleeAttackerOnMeleeAttack
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimelineAppliedToAttachedCreatureOnMeleeAttack: 'BWTimelineReference' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// Default: { Timeline: null } in DAI.<br/>
		/// </remarks>
		IBWTimelineReference TimelineAppliedToAttachedCreatureOnMeleeAttack
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimelineAppliedToProjectileCasterOnProjectileCollision: 'BWTimelineReference' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// Default: { Timeline: null } in DAI.<br/>
		/// </remarks>
		IBWTimelineReference TimelineAppliedToProjectileCasterOnProjectileCollision
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimelineAppliedToAttachedCreatureOnProjectileCollision: 'BWTimelineReference' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// Default: { Timeline: null } in DAI.<br/>
		/// </remarks>
		IBWTimelineReference TimelineAppliedToAttachedCreatureOnProjectileCollision
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideReactionSet: 'BWCSMReactionOverrideSet' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IBWCSMReactionOverrideSet? OverrideReactionSet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideReactionType: 'Int32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: -1 in DAI.<br/>
		/// </remarks>
		int OverrideReactionType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EffectOnEnter: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: true in DAI.<br/>
		/// </remarks>
		bool EffectOnEnter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EffectUndoneOnExit: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: false in DAI.<br/>
		/// </remarks>
		bool EffectUndoneOnExit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnoreProjectilesSpawnedInside: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: false in DAI.<br/>
		/// </remarks>
		bool IgnoreProjectilesSpawnedInside
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StayAttached: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: true in DAI.<br/>
		/// </remarks>
		bool StayAttached
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractsWithMeleeCollisions: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: false in DAI.<br/>
		/// </remarks>
		bool InteractsWithMeleeCollisions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProtectAttachedCreatureFromMeleeAttacks: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: false in DAI.<br/>
		/// </remarks>
		bool ProtectAttachedCreatureFromMeleeAttacks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
