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
	/// StarshipHealthComponentData, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface IStarshipHealthComponentData :
		IControllableHealthComponentData
	{
		/// <remarks>
		/// ShieldsCenterPosition: 'Vec3' in Incom.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Incom.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Incom.<br/>
		/// </remarks>
		IVec3 ShieldsCenterPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HealthDamageDataAsset: 'StarshipHealthDamageData' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IStarshipHealthDamageData? HealthDamageDataAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShieldDataAsset: 'StarshipShieldData' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IStarshipShieldData? ShieldDataAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShieldBuffAffector: 'StarshipShieldBuffAffectorAsset' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IStarshipShieldBuffAffectorAsset? ShieldBuffAffector
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubSystemsDataAsset: 'StarshipSubSystemsData' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IStarshipSubSystemsData? SubSystemsDataAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShieldRegenLevelNormalized: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0.5 in Incom.<br/>
		/// </remarks>
		float ShieldRegenLevelNormalized
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShieldRegenDelayMultiplier: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 1.0 in Incom.<br/>
		/// </remarks>
		float ShieldRegenDelayMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShieldPriority: 'StarshipShieldPriority' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0 in Incom.<br/>
		/// </remarks>
		StarshipShieldPriority ShieldPriority
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShieldBuffMaterial: 'MaterialDecl' in Incom.<br/>
		/// Flags: Blittable in Incom.<br/>
		/// Default: { Packed: 0 } in Incom.<br/>
		/// </remarks>
		IMaterialDecl ShieldBuffMaterial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LowHealthThreshold: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0.01 in Incom.<br/>
		/// </remarks>
		float LowHealthThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelfHealingMinLowHealthRatio: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0.1 in Incom.<br/>
		/// </remarks>
		float SelfHealingMinLowHealthRatio
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelfHealingMaxLowHealthRatio: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0.2 in Incom.<br/>
		/// </remarks>
		float SelfHealingMaxLowHealthRatio
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelfHealingMinHighHealthRatio: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0.77 in Incom.<br/>
		/// </remarks>
		float SelfHealingMinHighHealthRatio
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelfHealingMaxHighHealthRatio: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0.92 in Incom.<br/>
		/// </remarks>
		float SelfHealingMaxHighHealthRatio
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelfHealingMinDelay: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 5.0 in Incom.<br/>
		/// </remarks>
		float SelfHealingMinDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelfHealingMaxDelay: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 7.0 in Incom.<br/>
		/// </remarks>
		float SelfHealingMaxDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelfHealingRateNormalized: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0.1 in Incom.<br/>
		/// </remarks>
		float SelfHealingRateNormalized
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShieldBuffEnabled: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: true in Incom.<br/>
		/// </remarks>
		bool ShieldBuffEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelfHealingEnabled: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: false in Incom.<br/>
		/// </remarks>
		bool SelfHealingEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
