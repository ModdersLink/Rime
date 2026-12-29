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
	/// StarshipProjectileParameters, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Incom.<br/>
	/// </remarks>
	public interface IStarshipProjectileParameters
	{
		/// <remarks>
		/// LocalFireEffect: 'StarshipWeaponEffectData' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// Default: { Offset: { x: 0.0, y: 0.0, z: 0.0 }, Rotation: { x: 0.0, y: 0.0, z: 0.0 }, Effect: null } in Incom.<br/>
		/// </remarks>
		IStarshipWeaponEffectData LocalFireEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RemoteFireEffect: 'StarshipWeaponEffectData' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// Default: { Offset: { x: 0.0, y: 0.0, z: 0.0 }, Rotation: { x: 0.0, y: 0.0, z: 0.0 }, Effect: null } in Incom.<br/>
		/// </remarks>
		IStarshipWeaponEffectData RemoteFireEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnlockAsset: 'UnlockAssetBase' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IUnlockAssetBase? UnlockAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShotSoundOverride: 'SoundAsset' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		ISoundAsset? ShotSoundOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RemoteShotSoundOverride: 'SoundAsset' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		ISoundAsset? RemoteShotSoundOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProjectileData: 'ProjectileEntityData' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IProjectileEntityData? ProjectileData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProjectileBlueprint: 'ProjectileBlueprint' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IProjectileBlueprint? ProjectileBlueprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InheritWeaponSpeedAmount: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0.0 in Incom.<br/>
		/// </remarks>
		float InheritWeaponSpeedAmount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
