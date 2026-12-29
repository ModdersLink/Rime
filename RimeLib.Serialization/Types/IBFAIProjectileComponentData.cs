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
	/// BFAIProjectileComponentData, declared in Havana, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana, Warsaw.<br/>
	/// </remarks>
	public interface IBFAIProjectileComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// TargetPosition: 'Vec3' in Havana, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Havana, Warsaw.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Havana, Warsaw.<br/>
		/// </remarks>
		IVec3 TargetPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProjectileSpawnTransform: 'LinearTransform' in Havana, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Havana, Warsaw.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Havana, Warsaw.<br/>
		/// </remarks>
		ILinearTransform ProjectileSpawnTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Projectiles: 'BFAIProjectile[]' in Havana, Warsaw.<br/>
		/// Flags: none in Havana, Warsaw.<br/>
		/// </remarks>
		IList<IBFAIProjectile> Projectiles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProjectileGamestates: 'BFAIProjectileBinding' in Havana, Warsaw.<br/>
		/// Flags: none in Havana, Warsaw.<br/>
		/// Default: { FireProjectile: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Havana, Warsaw.<br/>
		/// </remarks>
		IBFAIProjectileBinding ProjectileGamestates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
