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
	/// BeyondExplosionEntityData, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// Default of ExplosionEntityData.ShockwaveRadius: 31.0 in Beyond.<br/>
	/// Default of ExplosionEntityData.BlastImpulse: 0.0 in Beyond.<br/>
	/// Default of ExplosionEntityData.ShockwaveDamage: 0.0 in Beyond.<br/>
	/// Default of ExplosionEntityData.ShockwaveImpulse: 0.0 in Beyond.<br/>
	/// Default of ExplosionEntityData.MaxOcclusionRaycastRadius: 0.0 in Beyond.<br/>
	/// Default of ExplosionEntityData.ShockwaveTime: 0.0 in Beyond.<br/>
	/// Default of ExplosionEntityData.InnerBlastRadius: 0.0 in Beyond.<br/>
	/// Default of ExplosionEntityData.ExplosionLifetime: 0.0 in Beyond.<br/>
	/// Default of ExplosionEntityData.BlastDamage: 0.0 in Beyond.<br/>
	/// Default of ExplosionEntityData.CameraShockwaveRadius: 0.0 in Beyond.<br/>
	/// Default of ExplosionEntityData.TriggerImpairedHearing: false in Beyond.<br/>
	/// Default of ExplosionEntityData.Enabled: false in Beyond.<br/>
	/// </remarks>
	public interface IBeyondExplosionEntityData :
		IExplosionEntityData
	{
		/// <remarks>
		/// ExplosionLifetimeStat: 'StatFloat' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// Default: { Provider: null, Formula: null, DefaultValue: 0.0 } in Beyond.<br/>
		/// </remarks>
		IStatFloat ExplosionLifetimeStat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InnerCoreBlastRadius: 'StatFloat' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// Default: { Provider: null, Formula: null, DefaultValue: 0.0 } in Beyond.<br/>
		/// </remarks>
		IStatFloat InnerCoreBlastRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlastRadiusStat: 'StatFloat' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// Default: { Provider: null, Formula: null, DefaultValue: 5.0 } in Beyond.<br/>
		/// </remarks>
		IStatFloat BlastRadiusStat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraShake: 'ChimeraShakeData' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IChimeraShakeData? CameraShake
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Progenitor: 'BeyondExplosionEntityData' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IBeyondExplosionEntityData? Progenitor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DetonationEffectProvider: 'DataContainerProvider' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IDataContainerProvider? DetonationEffectProvider
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideDamage: 'DamageStatData' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IDamageStatData? OverrideDamage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Damage: 'BeyondDamageData' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IBeyondDamageData? Damage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Condition: 'BoolProvider' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IBoolProvider? Condition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageFallOffCurve: 'Vec3[]' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IList<IVec3> DamageFallOffCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Rumble: 'Vec2' in Beyond.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Beyond.<br/>
		/// </remarks>
		IVec2 Rumble
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InnerSafeZoneRadius: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0.0 in Beyond.<br/>
		/// </remarks>
		float InnerSafeZoneRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxShakeDistance: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 2.0 in Beyond.<br/>
		/// </remarks>
		float MaxShakeDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CapsuleHeight: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0.0 in Beyond.<br/>
		/// </remarks>
		float CapsuleHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RumbleDuration: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0.0 in Beyond.<br/>
		/// </remarks>
		float RumbleDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExplosionDireciton: 'BeyondExplosionDirection' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0 in Beyond.<br/>
		/// </remarks>
		BeyondExplosionDirection ExplosionDireciton
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RumbleCloseRange: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0.0 in Beyond.<br/>
		/// </remarks>
		float RumbleCloseRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExplosionHeight: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0.0 in Beyond.<br/>
		/// </remarks>
		float ExplosionHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RumbleFarRange: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 25.0 in Beyond.<br/>
		/// </remarks>
		float RumbleFarRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OcclusionEnabled: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: true in Beyond.<br/>
		/// </remarks>
		bool OcclusionEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GroupProjectileCollisionHitsWithOwner: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool GroupProjectileCollisionHitsWithOwner
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StopDetonationEffectAtEnd: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool StopDetonationEffectAtEnd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TestProjectileCollisionsOcclusion: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: true in Beyond.<br/>
		/// </remarks>
		bool TestProjectileCollisionsOcclusion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SafeZoneIs2D: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool SafeZoneIs2D
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
