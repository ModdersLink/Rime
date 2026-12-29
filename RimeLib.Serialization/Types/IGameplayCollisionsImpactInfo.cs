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
	/// GameplayCollisionsImpactInfo, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IGameplayCollisionsImpactInfo :
		IGameDataContainer
	{
		/// <summary>
		/// The type of GameplayCollisionsImpactInfo.MeleeSwipeDirection, which differs between games.
		/// </summary>
		/// <remarks>
		/// BeyondCollisionSwipeDirection: 'BeyondCollisionSwipeDirection' from Beyond.<br/>
		/// CollisionSwipeDirection: 'CollisionSwipeDirection' from Morrison.<br/>
		/// </remarks>
		public union MeleeSwipeDirectionUnion(BeyondCollisionSwipeDirection, CollisionSwipeDirection);

		/// <remarks>
		/// BeyondDamageInfo: 'BeyondDamageData' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IBeyondDamageData? BeyondDamageInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReceiverTimeline: 'BWTimelineBase' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IBWTimelineBase? ReceiverTimeline
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OwnerTimeline: 'BWTimelineBase' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IBWTimelineBase? OwnerTimeline
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollisionDirectionTransform: 'TransformProvider' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		ITransformProvider? CollisionDirectionTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CalculateImpactDirection: 'CollisionDirection' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: 0 in Beyond, Morrison.<br/>
		/// </remarks>
		CollisionDirection CalculateImpactDirection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeleeSwipeDirection: 'BeyondCollisionSwipeDirection' in Beyond, 'CollisionSwipeDirection' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: 0 in Beyond, Morrison.<br/>
		/// </remarks>
		MeleeSwipeDirectionUnion MeleeSwipeDirection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForcedLimbPartType: 'LimbPartType' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 42245 in Beyond.<br/>
		/// </remarks>
		LimbPartType ForcedLimbPartType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UniqueId: 'Int32' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: 0 in Beyond, Morrison.<br/>
		/// </remarks>
		int UniqueId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowClientAuthority: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: true in Beyond, Morrison.<br/>
		/// </remarks>
		bool AllowClientAuthority
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientAuthorityIfLocalPlayerTarget: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: false in Beyond, true in Morrison.<br/>
		/// </remarks>
		bool ClientAuthorityIfLocalPlayerTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceHitLimbParts: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: true in Beyond.<br/>
		/// </remarks>
		bool ForceHitLimbParts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CacheCollidedCharacter: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: false in Beyond, Morrison.<br/>
		/// </remarks>
		bool CacheCollidedCharacter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DylanDamageInfo: 'DylanDamageData' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IDylanDamageData? DylanDamageInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TreatAsRanged: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool TreatAsRanged
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
