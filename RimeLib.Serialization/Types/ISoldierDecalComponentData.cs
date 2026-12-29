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
	/// SoldierDecalComponentData, declared in Casablanca, Glacier, Havana, Kingston, MOHW, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Havana, Kingston, MOHW, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface ISoldierDecalComponentData :
		IGameComponentData,
		IComponentData
	{
		/// <summary>
		/// The type of SoldierDecalComponentData.BulletHitDecal, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDecalTemplateAsset?: 'DecalTemplateAsset' from Casablanca.<br/>
		/// IDecalTemplateData?: 'DecalTemplateData' from Havana, Tunguska, Warsaw.<br/>
		/// IDecalTemplateBaseAsset?: 'DecalTemplateBaseAsset' from Kingston.<br/>
		/// </remarks>
		public union BulletHitDecalUnion(IDecalTemplateAsset?, IDecalTemplateData?, IDecalTemplateBaseAsset?);

		/// <summary>
		/// The type of SoldierDecalComponentData.SplashDecal, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDecalTemplateAsset?: 'DecalTemplateAsset' from Casablanca.<br/>
		/// IDecalTemplateData?: 'DecalTemplateData' from Havana, Tunguska, Venice, Warsaw.<br/>
		/// IDecalTemplateBaseAsset?: 'DecalTemplateBaseAsset' from Kingston.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union SplashDecalUnion(IDecalTemplateAsset?, IDecalTemplateData?, IDecalTemplateBaseAsset?, IDataContainer?);

		/// <summary>
		/// The type of SoldierDecalComponentData.PoolDecal, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDecalTemplateAsset?: 'DecalTemplateAsset' from Casablanca, Glacier, Kingston.<br/>
		/// IDecalTemplateData?: 'DecalTemplateData' from Havana, Tunguska, Venice, Warsaw.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union PoolDecalUnion(IDecalTemplateAsset?, IDecalTemplateData?, IDataContainer?);

		/// <remarks>
		/// BulletHitDecal: 'DecalTemplateAsset' in Casablanca, 'DecalTemplateData' in Havana, Tunguska, Warsaw, 'DecalTemplateBaseAsset' in Kingston.<br/>
		/// Flags: none in Casablanca, Havana, Kingston, Tunguska, Warsaw.<br/>
		/// </remarks>
		BulletHitDecalUnion BulletHitDecal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SplashDecal: 'DecalTemplateAsset' in Casablanca, 'DecalTemplateData' in Havana, Tunguska, Venice, Warsaw, 'DecalTemplateBaseAsset' in Kingston, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Casablanca, Havana, Kingston, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		SplashDecalUnion SplashDecal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SplashRayLength: 'Float32' in Casablanca, Glacier, Havana, Kingston, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, MOHW, Tunguska, Venice, Warsaw, Blittable in Glacier.<br/>
		/// Default: 2.0 in Casablanca, Havana, Kingston, Tunguska, Venice, Warsaw, 3.0 in Glacier.<br/>
		/// </remarks>
		float SplashRayLength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PoolDecal: 'DecalTemplateAsset' in Casablanca, Glacier, Kingston, 'DecalTemplateData' in Havana, Tunguska, Venice, Warsaw, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Casablanca, Glacier, Havana, Kingston, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		PoolDecalUnion PoolDecal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PoolRayYOffset: 'Float32' in Casablanca, Glacier, Havana, Kingston, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, MOHW, Tunguska, Venice, Warsaw, Blittable in Glacier.<br/>
		/// Default: 0.1 in Casablanca, Glacier, Havana, Kingston, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float PoolRayYOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PoolRayLength: 'Float32' in Casablanca, Glacier, Havana, Kingston, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, MOHW, Tunguska, Venice, Warsaw, Blittable in Glacier.<br/>
		/// Default: 0.5 in Casablanca, Glacier, Havana, Kingston, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float PoolRayLength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HitDecals: 'DecalTemplateBaseAsset[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IDecalTemplateBaseAsset?> HitDecals
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LethalHitDecals: 'DecalTemplateBaseAsset[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IDecalTemplateBaseAsset?> LethalHitDecals
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LethalHitDecalsOverride: 'DecalTemplateBaseAsset[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IDecalTemplateBaseAsset?> LethalHitDecalsOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HitDecalsOverride: 'DecalTemplateBaseAsset[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IDecalTemplateBaseAsset?> HitDecalsOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PoolDecalSpawnDelay: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 3.0 in Glacier.<br/>
		/// </remarks>
		float PoolDecalSpawnDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DecalCooldown: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 3.0 in Glacier.<br/>
		/// </remarks>
		float DecalCooldown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideHitReaction: 'HitReactionType' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 1 in Glacier.<br/>
		/// </remarks>
		HitReactionType OverrideHitReaction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseOverride: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool UseOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x0fe08695: '_type_0xc87fdc8e[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<I_type_0xc87fdc8e> _field_0x0fe08695
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
