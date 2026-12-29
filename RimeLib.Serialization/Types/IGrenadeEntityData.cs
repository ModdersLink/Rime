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
	/// GrenadeEntityData, declared in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// Default of ProjectileEntityData.DetonateOnTimeout: true in Casablanca, Glacier, Havana, Kingston, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IGrenadeEntityData :
		IGhostedProjectileEntityData,
		IMeshProjectileEntityData
	{
		/// <remarks>
		/// Gravity: 'Float32' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: -9.8 in Casablanca, Contact, Glacier, Havana, Incom, Kingston, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float Gravity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Drag: 'Float32' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		float Drag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GravityCurve: 'FloatCurve' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		IFloatCurve? GravityCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DragCurve: 'FloatCurve' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		IFloatCurve? DragCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollisionSpeedMultiplier: 'Float32' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0.3 in Casablanca, Contact, Glacier, Havana, Incom, Kingston, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float CollisionSpeedMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinBounceSpeed: 'Float32' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 2.0 in Casablanca, Contact, Glacier, Havana, Incom, Kingston, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float MinBounceSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollisionDamage: 'Float32' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float CollisionDamage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollisionDamageCurve: 'FloatCurve' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		IFloatCurve? CollisionDamageCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HudIndicatorIcon: 'CString' in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: "grenade" in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		string HudIndicatorIcon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExplosionTriggers: 'ExplosionPackTrigger[]' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		IList<IExplosionPackTrigger?> ExplosionTriggers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleDetonationSampleInterval: 'Float32' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: 0.2 in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		float VehicleDetonationSampleInterval
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoldierDetonationSampleInterval: 'Float32' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: 0.23 in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		float SoldierDetonationSampleInterval
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShowHudIndicator: 'Boolean' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool ShowHudIndicator
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CookFromWeapon: 'Boolean' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		bool CookFromWeapon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CausesAiToEvade: 'Boolean' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: true in Casablanca, Kingston.<br/>
		/// </remarks>
		bool CausesAiToEvade
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpottedByEnemyAsSoldier: 'Boolean' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		bool SpottedByEnemyAsSoldier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollideWithFriendlyCharacters: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: false in Casablanca.<br/>
		/// </remarks>
		bool CollideWithFriendlyCharacters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsAttachableToVehicles: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: true in Casablanca.<br/>
		/// </remarks>
		bool IsAttachableToVehicles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsAttachableToCharacters: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: false in Casablanca.<br/>
		/// </remarks>
		bool IsAttachableToCharacters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsAttachableToWorld: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: true in Casablanca.<br/>
		/// </remarks>
		bool IsAttachableToWorld
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GrenadeType: 'GrenadeType' in Contact, Havana, Incom, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, none in MOHW, NFS12, Venice.<br/>
		/// Default: 0 in Contact, Havana, Incom, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		GrenadeType GrenadeType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnderWaterGravityScale: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 1.0 in Glacier.<br/>
		/// </remarks>
		float UnderWaterGravityScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnderWaterDrag: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: -1.0 in Glacier.<br/>
		/// </remarks>
		float UnderWaterDrag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnderWaterDragCurve: 'FloatCurve' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IFloatCurve? UnderWaterDragCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollisionDamageMultiplier: 'TweakableFloat' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { SettingReference: { Item: null }, FallbackValue: 1.0 } in Glacier, Kingston.<br/>
		/// </remarks>
		ITweakableFloat CollisionDamageMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OrientWithVelocity: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool OrientWithVelocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x83d4d683: '_type_0x1864a6cf' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		I_type_0x1864a6cf? _field_0x83d4d683
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollisionFuseEnabled: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool CollisionFuseEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassThroughCollisionTriggersFuse: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool PassThroughCollisionTriggersFuse
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollisionFuseTime: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float CollisionFuseTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinAliveTime: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float MinAliveTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DetonateOnCollisionEnabled: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool DetonateOnCollisionEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x5196160b: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool _field_0x5196160b
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x7cd40bf2: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool _field_0x7cd40bf2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DudExplosion: 'ExplosionEntityData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IExplosionEntityData? DudExplosion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttachPositionOffset: 'Vec3' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier.<br/>
		/// </remarks>
		IVec3 AttachPositionOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xec677a29: 'CurvableGrenadeData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ICurvableGrenadeData? _field_0xec677a29
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GrenadeEntityDataAggregateReference: 'PackedEnumerationInt' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Item: null } in Glacier.<br/>
		/// </remarks>
		IPackedEnumerationInt GrenadeEntityDataAggregateReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeOutOnTeleport: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: false in Havana.<br/>
		/// </remarks>
		bool TimeOutOnTeleport
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageMultiplier: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 1.0 in Incom, Walrus.<br/>
		/// </remarks>
		float DamageMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InnerBlastRadiusMultiplier: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 1.0 in Incom, Walrus.<br/>
		/// </remarks>
		float InnerBlastRadiusMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlastRadiusMultiplier: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 1.0 in Incom, Walrus.<br/>
		/// </remarks>
		float BlastRadiusMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShockwaveRadiusMultiplier: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 1.0 in Incom, Walrus.<br/>
		/// </remarks>
		float ShockwaveRadiusMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HudIndicatorIconIdentifier: 'UInt32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Kingston.<br/>
		/// </remarks>
		uint HudIndicatorIconIdentifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollisionSpeedMultiplier_Glancing: 'Float32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		float CollisionSpeedMultiplier_Glancing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoldierCollisionSpeedMultiplier: 'Float32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		float SoldierCollisionSpeedMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShowUIAlert: 'Boolean' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		bool ShowUIAlert
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DetonateOnFirstImpact: 'Boolean' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		bool DetonateOnFirstImpact
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProximityRadius: 'Float32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		float ProximityRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinTimeForDetonateOnImpact: 'Float32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		float MinTimeForDetonateOnImpact
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinDistanceForDetonateOnImpact: 'Float32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		float MinDistanceForDetonateOnImpact
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DetonateCosAngleThreshold: 'Float32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		float DetonateCosAngleThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CheckCosAngleThreshold: 'Boolean' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		bool CheckCosAngleThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AddRandomSpin: 'Boolean' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		bool AddRandomSpin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AddConstantSpin: 'Boolean' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		bool AddConstantSpin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConstantSpinVelocity: 'Vec3' in MOHW.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		IVec3 ConstantSpinVelocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoldierImpactDamage: 'Float32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		float SoldierImpactDamage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Radius: 'Float32' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: 0.0 in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float Radius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExplodeOnContactType: 'ExplodeOnContactType' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		ExplodeOnContactType ExplodeOnContactType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DetonateOnRest: 'Boolean' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: false in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool DetonateOnRest
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AddAIVisibilityObstruction: 'Boolean' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2.<br/>
		/// Default: false in PVZGW2.<br/>
		/// </remarks>
		bool AddAIVisibilityObstruction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SurfaceReaction: 'SurfaceReactionData' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		ISurfaceReactionData? SurfaceReaction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AIVisibilityObstructionDelay: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: -1.0 in PVZGW3.<br/>
		/// </remarks>
		float AIVisibilityObstructionDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DetonateIfLateralSpeedUnderThreshold: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0.0 in PVZGW3.<br/>
		/// </remarks>
		float DetonateIfLateralSpeedUnderThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AIVisibilityObstructionTimeToLive: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: -1.0 in PVZGW3.<br/>
		/// </remarks>
		float AIVisibilityObstructionTimeToLive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AIVisibilityObstructionType: 'AIVisibilityObstructionType' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: -1 in PVZGW3.<br/>
		/// </remarks>
		AIVisibilityObstructionType AIVisibilityObstructionType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StopIfLateralSpeedUnderThreshold: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0.0 in PVZGW3.<br/>
		/// </remarks>
		float StopIfLateralSpeedUnderThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BounceExplodeCountLimit: 'UInt32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 1 in PVZGW3.<br/>
		/// </remarks>
		uint BounceExplodeCountLimit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShapeRadiusMultiplier: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 1.0 in PVZGW3.<br/>
		/// </remarks>
		float ShapeRadiusMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BounceExplodeEnable: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		bool BounceExplodeEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SendOrientation: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		bool SendOrientation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaterialPairOverride: 'MaterialDecl' in Tunguska.<br/>
		/// Flags: Blittable in Tunguska.<br/>
		/// Default: { Packed: 0 } in Tunguska.<br/>
		/// </remarks>
		new IMaterialDecl MaterialPairOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseMaterialOverride: 'Boolean' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: false in Tunguska.<br/>
		/// </remarks>
		bool UseMaterialOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseGrenadeCollisionMessage: 'Boolean' in Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Warsaw.<br/>
		/// Default: true in Warsaw.<br/>
		/// </remarks>
		bool UseGrenadeCollisionMessage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
