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
	/// ScatterProjectileInfo, declared in Casablanca, Glacier, Incom, Kingston, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Glacier, Incom, Kingston, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IScatterProjectileInfo
	{
		/// <remarks>
		/// Offset: 'Vec3' in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Casablanca, Incom, Walrus, { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 Offset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Pitch: 'Float32' in Casablanca, Glacier, Incom, Kingston, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Glacier, Incom, Kingston, Walrus, Whiteshark.<br/>
		/// </remarks>
		float Pitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Yaw: 'Float32' in Casablanca, Glacier, Incom, Kingston, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Glacier, Incom, Kingston, Walrus, Whiteshark.<br/>
		/// </remarks>
		float Yaw
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProjectileData: 'ProjectileEntityData' in Casablanca, Glacier, Incom, Kingston, Walrus, Whiteshark.<br/>
		/// Flags: none in Casablanca, Glacier, Incom, Kingston, Walrus, Whiteshark.<br/>
		/// </remarks>
		IProjectileEntityData? ProjectileData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Projectile: 'ProjectileBlueprint' in Casablanca, Glacier, Incom, Kingston, Walrus, Whiteshark.<br/>
		/// Flags: none in Casablanca, Glacier, Incom, Kingston, Walrus, Whiteshark.<br/>
		/// </remarks>
		IProjectileBlueprint? Projectile
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EffectParameters: 'ProjectileEffectParameter[]' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// </remarks>
		IList<IProjectileEffectParameter> EffectParameters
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
		/// CustomFireType: 'UInt32' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 0 in Whiteshark.<br/>
		/// </remarks>
		uint CustomFireType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
