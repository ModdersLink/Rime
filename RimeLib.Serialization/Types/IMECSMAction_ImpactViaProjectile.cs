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
	/// MECSMAction_ImpactViaProjectile, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// Default of MECSMAction_TargetedBase.ValidateTargetProvider: false in Contact.<br/>
	/// </remarks>
	public interface IMECSMAction_ImpactViaProjectile :
		IMECSMAction_TargetedBase
	{
		/// <remarks>
		/// CustomTargetPosition: 'Vector3Provider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IVector3Provider? CustomTargetPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SourceEntity: 'EntityProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IEntityProvider? SourceEntity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SourceItem: 'IntegerProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IIntegerProvider? SourceItem
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeliveryOrigin: 'TransformProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ITransformProvider? DeliveryOrigin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Direction: 'Vector3Provider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IVector3Provider? Direction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Projectile: 'BWProjectileBlueprint' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBWProjectileBlueprint? Projectile
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollisionPackage: 'MEImpactPackage' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IMEImpactPackage? CollisionPackage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DetonationPackage: 'MEImpactPackage' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IMEImpactPackage? DetonationPackage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CookTime: 'FloatProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IFloatProvider? CookTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EntitiesToExclude: 'EntityListProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IEntityListProvider? EntitiesToExclude
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseCameraPositionAsRaycastOrigin: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: true in Contact.<br/>
		/// </remarks>
		bool UseCameraPositionAsRaycastOrigin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MissWhenTargetIsInCover: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool MissWhenTargetIsInCover
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceMissInCover: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool ForceMissInCover
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShouldLeadTarget: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool ShouldLeadTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
