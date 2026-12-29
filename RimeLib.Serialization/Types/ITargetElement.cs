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
	/// TargetElement, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface ITargetElement :
		IBaseTargetElement
	{
		/// <remarks>
		/// HealthFloatyOffset: 'Vec3' in DAI.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in DAI.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in DAI.<br/>
		/// </remarks>
		IVec3 HealthFloatyOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageFloatyNormalOffset: 'Vec3' in DAI.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in DAI.<br/>
		/// Default: { x: 0.0, y: 0.1, z: 0.0 } in DAI.<br/>
		/// </remarks>
		IVec3 DamageFloatyNormalOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageFloatyCriticalOffset: 'Vec3' in DAI.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in DAI.<br/>
		/// Default: { x: -0.3, y: 0.1, z: 0.0 } in DAI.<br/>
		/// </remarks>
		IVec3 DamageFloatyCriticalOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatusEffectFloatyOffset: 'Vec3' in DAI.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in DAI.<br/>
		/// Default: { x: 0.3, y: 0.1, z: 0.0 } in DAI.<br/>
		/// </remarks>
		IVec3 StatusEffectFloatyOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PauseInfoFloatyOffset: 'Vec3' in DAI.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in DAI.<br/>
		/// Default: { x: 0.2, y: 0.2, z: 0.0 } in DAI.<br/>
		/// </remarks>
		IVec3 PauseInfoFloatyOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AbilityTargetOffset: 'Vec3' in DAI.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in DAI.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in DAI.<br/>
		/// </remarks>
		IVec3 AbilityTargetOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxTargetTickets: 'Int32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 2 in DAI.<br/>
		/// </remarks>
		int MaxTargetTickets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxAttackTickets: 'Int32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 2 in DAI.<br/>
		/// </remarks>
		int MaxAttackTickets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxInteractionTickets: 'Int32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 2 in DAI.<br/>
		/// </remarks>
		int MaxInteractionTickets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxSpecialAttackTickets: 'Int32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 2 in DAI.<br/>
		/// </remarks>
		int MaxSpecialAttackTickets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxCustomTickets4: 'Int32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 2 in DAI.<br/>
		/// </remarks>
		int MaxCustomTickets4
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxCustomTickets5: 'Int32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 2 in DAI.<br/>
		/// </remarks>
		int MaxCustomTickets5
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxCustomTickets6: 'Int32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 2 in DAI.<br/>
		/// </remarks>
		int MaxCustomTickets6
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FloatyBoneId: 'Int32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 533266853 in DAI.<br/>
		/// </remarks>
		int FloatyBoneId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraWeight: 'Float32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 1.0 in DAI.<br/>
		/// </remarks>
		float CameraWeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraWeightModifierStat: 'BWModifiableStat' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IBWModifiableStat? CameraWeightModifierStat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BarrierMaterialPair: 'MaterialDecl' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { Packed: 0 } in DAI.<br/>
		/// </remarks>
		IMaterialDecl BarrierMaterialPair
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ArmoredMaterialPair: 'MaterialDecl' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { Packed: 0 } in DAI.<br/>
		/// </remarks>
		IMaterialDecl ArmoredMaterialPair
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HealthMaterialPair: 'MaterialDecl' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { Packed: 0 } in DAI.<br/>
		/// </remarks>
		IMaterialDecl HealthMaterialPair
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SuperHealthStat: 'BWDepletableStat' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IBWDepletableStat? SuperHealthStat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ArmourStat: 'BWDepletableStat' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IBWDepletableStat? ArmourStat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetHealthStat: 'BWDepletableStat' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IBWDepletableStat? TargetHealthStat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BarrierStat: 'BWDepletableStat' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IBWDepletableStat? BarrierStat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BarrierType: 'BWStat' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IBWStat? BarrierType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ArmourCallback: 'ArmourStateChangedCallback' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IArmourStateChangedCallback? ArmourCallback
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SuperHealthCallback: 'SuperHealthDepletedCallback' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		ISuperHealthDepletedCallback? SuperHealthCallback
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeferredReticle: 'Int32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: -1 in DAI.<br/>
		/// </remarks>
		int DeferredReticle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseOwningCreatureRotation: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: true in DAI.<br/>
		/// </remarks>
		bool UseOwningCreatureRotation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AcceptsDamage: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: true in DAI.<br/>
		/// </remarks>
		bool AcceptsDamage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NoReticle: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: false in DAI.<br/>
		/// </remarks>
		bool NoReticle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsShieldCollision: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: false in DAI.<br/>
		/// </remarks>
		bool IsShieldCollision
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShowHealthFloaty: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: false in DAI.<br/>
		/// </remarks>
		bool ShowHealthFloaty
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseCreatureHealthForFloaty: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: false in DAI.<br/>
		/// </remarks>
		bool UseCreatureHealthForFloaty
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShowTextFloaties: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: false in DAI.<br/>
		/// </remarks>
		bool ShowTextFloaties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
