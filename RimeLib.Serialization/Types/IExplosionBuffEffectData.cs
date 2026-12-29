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
	/// ExplosionBuffEffectData, declared in PVZGW1, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW1, PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IExplosionBuffEffectData :
		IBuffEffectData
	{
		/// <remarks>
		/// WeaponUnlock: 'WeaponUnlockAsset' in PVZGW1, PVZGW2.<br/>
		/// Flags: none in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		IWeaponUnlockAsset? WeaponUnlock
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ApplicationExplosion: 'ExplosionEntityData' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IExplosionEntityData? ApplicationExplosion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggeredExplosion: 'ExplosionEntityData' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IExplosionEntityData? TriggeredExplosion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RemovalExplosion: 'ExplosionEntityData' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IExplosionEntityData? RemovalExplosion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Offset: 'Vec3' in PVZGW3.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in PVZGW3.<br/>
		/// Default: { x: 0.0, y: 0.3, z: 0.0 } in PVZGW3.<br/>
		/// </remarks>
		IVec3 Offset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponAsset: 'WeaponAsset' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IWeaponAsset? WeaponAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseRootTransform: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		bool UseRootTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggerRemovalExplosionOnPrematureBuffRemoval: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: true in PVZGW3.<br/>
		/// </remarks>
		bool TriggerRemovalExplosionOnPrematureBuffRemoval
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
