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
	/// BFAIProjectile, declared in Havana, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Havana, Warsaw.<br/>
	/// </remarks>
	public interface IBFAIProjectile
	{
		/// <remarks>
		/// Curve: 'BFAIProjectileCurveType' in Havana, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Warsaw.<br/>
		/// Default: 1 in Havana, Warsaw.<br/>
		/// </remarks>
		BFAIProjectileCurveType Curve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Minimum: 'LinearTime' in Havana, Warsaw.<br/>
		/// Flags: Blittable in Havana, Warsaw.<br/>
		/// Default: { Distance: 20.0, Time: 1.5 } in Havana, Warsaw.<br/>
		/// </remarks>
		ILinearTime Minimum
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Maximum: 'LinearTime' in Havana, Warsaw.<br/>
		/// Flags: Blittable in Havana, Warsaw.<br/>
		/// Default: { Distance: 20.0, Time: 1.5 } in Havana, Warsaw.<br/>
		/// </remarks>
		ILinearTime Maximum
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Dispersion: 'Dispersion' in Havana, Warsaw.<br/>
		/// Flags: Blittable in Havana, Warsaw.<br/>
		/// Default: { MinimumHorizontal: 0.0, MaximumHorizontal: 0.0, MinimumVertical: 0.0, MaximumVertical: 0.0, ScalingDistance: 5.0, ScaleWithDistance: false } in Havana, Warsaw.<br/>
		/// </remarks>
		IDispersion Dispersion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Projectile: 'ProjectileBlueprint' in Havana, Warsaw.<br/>
		/// Flags: none in Havana, Warsaw.<br/>
		/// </remarks>
		IProjectileBlueprint? Projectile
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Sound: 'SoundAsset' in Havana, Warsaw.<br/>
		/// Flags: none in Havana, Warsaw.<br/>
		/// </remarks>
		ISoundAsset? Sound
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
