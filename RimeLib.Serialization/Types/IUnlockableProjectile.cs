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
	/// UnlockableProjectile, declared in Venice.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Venice.<br/>
	/// </remarks>
	public interface IUnlockableProjectile
	{
		/// <remarks>
		/// InitialSpeed: 'Vec3' in Venice.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Venice.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Venice.<br/>
		/// </remarks>
		IVec3 InitialSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProjectileData: 'ProjectileEntityData' in Venice.<br/>
		/// Flags: none in Venice.<br/>
		/// </remarks>
		IProjectileEntityData? ProjectileData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Projectile: 'ProjectileBlueprint' in Venice.<br/>
		/// Flags: none in Venice.<br/>
		/// </remarks>
		IProjectileBlueprint? Projectile
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Unlock: 'UnlockAssetBase' in Venice.<br/>
		/// Flags: none in Venice.<br/>
		/// </remarks>
		IUnlockAssetBase? Unlock
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
