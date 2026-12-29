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
	/// GunSwayDispersionMovementSettings, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Casablanca, ValueType in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IGunSwayDispersionMovementSettings
	{
		/// <remarks>
		/// Stationary: 'GunSwayDispersionSettings' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, none in Glacier, Kingston.<br/>
		/// Default: { IncreasePerShot: 0.5, DecreaseCoefficient: 1.8, DecreaseExponent: 0.25, DecreaseOffset: 0.4, FirstShotIncreaseMultiplier: 1.0, IdleTime: 0.2, IdleDecreaseCoefficient: 1.8, IdleDecreaseExponent: 0.25, IdleDecreaseOffset: 0.4, DistributionExponent: 0.5, UseDispersionAsRecoilOnly: 0 } in Casablanca, { IncreasePerShot: 0.5, DecreaseCoefficient: 1.8, DecreaseExponent: 0.25, DecreaseOffset: 0.4, FirstShotIncreaseMultiplier: 1.0, FiringDecreaseCoefficient: 1.8, FiringDecreaseExponent: 0.25, FiringDecreaseOffset: 0.4, NotFiringDecreaseCoefficient: 1.8, NotFiringDecreaseExponent: 0.25, NotFiringDecreaseOffset: 0.4, IdleTime: 0.2, IdleDecreaseCoefficient: 1.8, IdleDecreaseExponent: 0.25, IdleDecreaseOffset: 0.4, DistributionExponent: 0.5, UseDispersionAsRecoilOnly: 0, GunSwayDispersionSettingsAggregateReference: { Item: null } } in Glacier, { GunSwayDispersionSettingsAggregateReference: { Item: null }, IncreasePerShot: 0.5, IdleDecreaseCoefficient: 1.8, IdleTime: 0.2, UseDispersionAsRecoilOnly: 0, DecreaseOffset: 0.4, DecreaseCoefficient: 1.8, DistributionExponent: 0.5, IdleDecreaseOffset: 0.4, DecreaseExponent: 0.25, FirstShotIncreaseMultiplier: 1.0, IdleDecreaseExponent: 0.25 } in Kingston.<br/>
		/// </remarks>
		IGunSwayDispersionSettings Stationary
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MovingJumpingSprinting: 'GunSwayDispersionSettings' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, none in Glacier, Kingston.<br/>
		/// Default: { IncreasePerShot: 0.5, DecreaseCoefficient: 1.8, DecreaseExponent: 0.25, DecreaseOffset: 0.4, FirstShotIncreaseMultiplier: 1.0, IdleTime: 0.2, IdleDecreaseCoefficient: 1.8, IdleDecreaseExponent: 0.25, IdleDecreaseOffset: 0.4, DistributionExponent: 0.5, UseDispersionAsRecoilOnly: 0 } in Casablanca, { IncreasePerShot: 0.5, DecreaseCoefficient: 1.8, DecreaseExponent: 0.25, DecreaseOffset: 0.4, FirstShotIncreaseMultiplier: 1.0, FiringDecreaseCoefficient: 1.8, FiringDecreaseExponent: 0.25, FiringDecreaseOffset: 0.4, NotFiringDecreaseCoefficient: 1.8, NotFiringDecreaseExponent: 0.25, NotFiringDecreaseOffset: 0.4, IdleTime: 0.2, IdleDecreaseCoefficient: 1.8, IdleDecreaseExponent: 0.25, IdleDecreaseOffset: 0.4, DistributionExponent: 0.5, UseDispersionAsRecoilOnly: 0, GunSwayDispersionSettingsAggregateReference: { Item: null } } in Glacier, { GunSwayDispersionSettingsAggregateReference: { Item: null }, IncreasePerShot: 0.5, IdleDecreaseCoefficient: 1.8, IdleTime: 0.2, UseDispersionAsRecoilOnly: 0, DecreaseOffset: 0.4, DecreaseCoefficient: 1.8, DistributionExponent: 0.5, IdleDecreaseOffset: 0.4, DecreaseExponent: 0.25, FirstShotIncreaseMultiplier: 1.0, IdleDecreaseExponent: 0.25 } in Kingston.<br/>
		/// </remarks>
		IGunSwayDispersionSettings MovingJumpingSprinting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GunSwayDispersionMovementSettingsAggregateReference: 'PackedEnumerationInt' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { Item: null } in Glacier, Kingston.<br/>
		/// </remarks>
		IPackedEnumerationInt GunSwayDispersionMovementSettingsAggregateReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
