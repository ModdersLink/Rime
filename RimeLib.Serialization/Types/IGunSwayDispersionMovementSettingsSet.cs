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
	/// GunSwayDispersionMovementSettingsSet, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Casablanca, ValueType in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IGunSwayDispersionMovementSettingsSet
	{
		/// <remarks>
		/// Unzoomed: 'GunSwayDispersionMovementSettings' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, none in Glacier, Kingston.<br/>
		/// Default: { Stationary: { IncreasePerShot: 0.5, DecreaseCoefficient: 1.8, DecreaseExponent: 0.25, DecreaseOffset: 0.4, FirstShotIncreaseMultiplier: 1.0, IdleTime: 0.2, IdleDecreaseCoefficient: 1.8, IdleDecreaseExponent: 0.25, IdleDecreaseOffset: 0.4, DistributionExponent: 0.5, UseDispersionAsRecoilOnly: 0 }, MovingJumpingSprinting: { IncreasePerShot: 0.5, DecreaseCoefficient: 1.8, DecreaseExponent: 0.25, DecreaseOffset: 0.4, FirstShotIncreaseMultiplier: 1.0, IdleTime: 0.2, IdleDecreaseCoefficient: 1.8, IdleDecreaseExponent: 0.25, IdleDecreaseOffset: 0.4, DistributionExponent: 0.5, UseDispersionAsRecoilOnly: 0 } } in Casablanca, { Stationary: { IncreasePerShot: 0.5, DecreaseCoefficient: 1.8, DecreaseExponent: 0.25, DecreaseOffset: 0.4, FirstShotIncreaseMultiplier: 1.0, FiringDecreaseCoefficient: 1.8, FiringDecreaseExponent: 0.25, FiringDecreaseOffset: 0.4, NotFiringDecreaseCoefficient: 1.8, NotFiringDecreaseExponent: 0.25, NotFiringDecreaseOffset: 0.4, IdleTime: 0.2, IdleDecreaseCoefficient: 1.8, IdleDecreaseExponent: 0.25, IdleDecreaseOffset: 0.4, DistributionExponent: 0.5, UseDispersionAsRecoilOnly: 0, GunSwayDispersionSettingsAggregateReference: { Item: null } }, MovingJumpingSprinting: { IncreasePerShot: 0.5, DecreaseCoefficient: 1.8, DecreaseExponent: 0.25, DecreaseOffset: 0.4, FirstShotIncreaseMultiplier: 1.0, FiringDecreaseCoefficient: 1.8, FiringDecreaseExponent: 0.25, FiringDecreaseOffset: 0.4, NotFiringDecreaseCoefficient: 1.8, NotFiringDecreaseExponent: 0.25, NotFiringDecreaseOffset: 0.4, IdleTime: 0.2, IdleDecreaseCoefficient: 1.8, IdleDecreaseExponent: 0.25, IdleDecreaseOffset: 0.4, DistributionExponent: 0.5, UseDispersionAsRecoilOnly: 0, GunSwayDispersionSettingsAggregateReference: { Item: null } }, GunSwayDispersionMovementSettingsAggregateReference: { Item: null } } in Glacier, { Stationary: { GunSwayDispersionSettingsAggregateReference: { Item: null }, IncreasePerShot: 0.5, IdleDecreaseCoefficient: 1.8, IdleTime: 0.2, UseDispersionAsRecoilOnly: 0, DecreaseOffset: 0.4, DecreaseCoefficient: 1.8, DistributionExponent: 0.5, IdleDecreaseOffset: 0.4, DecreaseExponent: 0.25, FirstShotIncreaseMultiplier: 1.0, IdleDecreaseExponent: 0.25 }, MovingJumpingSprinting: { GunSwayDispersionSettingsAggregateReference: { Item: null }, IncreasePerShot: 0.5, IdleDecreaseCoefficient: 1.8, IdleTime: 0.2, UseDispersionAsRecoilOnly: 0, DecreaseOffset: 0.4, DecreaseCoefficient: 1.8, DistributionExponent: 0.5, IdleDecreaseOffset: 0.4, DecreaseExponent: 0.25, FirstShotIncreaseMultiplier: 1.0, IdleDecreaseExponent: 0.25 }, GunSwayDispersionMovementSettingsAggregateReference: { Item: null } } in Kingston.<br/>
		/// </remarks>
		IGunSwayDispersionMovementSettings Unzoomed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Zoomed: 'GunSwayDispersionMovementSettings' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, none in Glacier, Kingston.<br/>
		/// Default: { Stationary: { IncreasePerShot: 0.5, DecreaseCoefficient: 1.8, DecreaseExponent: 0.25, DecreaseOffset: 0.4, FirstShotIncreaseMultiplier: 1.0, IdleTime: 0.2, IdleDecreaseCoefficient: 1.8, IdleDecreaseExponent: 0.25, IdleDecreaseOffset: 0.4, DistributionExponent: 0.5, UseDispersionAsRecoilOnly: 0 }, MovingJumpingSprinting: { IncreasePerShot: 0.5, DecreaseCoefficient: 1.8, DecreaseExponent: 0.25, DecreaseOffset: 0.4, FirstShotIncreaseMultiplier: 1.0, IdleTime: 0.2, IdleDecreaseCoefficient: 1.8, IdleDecreaseExponent: 0.25, IdleDecreaseOffset: 0.4, DistributionExponent: 0.5, UseDispersionAsRecoilOnly: 0 } } in Casablanca, { Stationary: { IncreasePerShot: 0.5, DecreaseCoefficient: 1.8, DecreaseExponent: 0.25, DecreaseOffset: 0.4, FirstShotIncreaseMultiplier: 1.0, FiringDecreaseCoefficient: 1.8, FiringDecreaseExponent: 0.25, FiringDecreaseOffset: 0.4, NotFiringDecreaseCoefficient: 1.8, NotFiringDecreaseExponent: 0.25, NotFiringDecreaseOffset: 0.4, IdleTime: 0.2, IdleDecreaseCoefficient: 1.8, IdleDecreaseExponent: 0.25, IdleDecreaseOffset: 0.4, DistributionExponent: 0.5, UseDispersionAsRecoilOnly: 0, GunSwayDispersionSettingsAggregateReference: { Item: null } }, MovingJumpingSprinting: { IncreasePerShot: 0.5, DecreaseCoefficient: 1.8, DecreaseExponent: 0.25, DecreaseOffset: 0.4, FirstShotIncreaseMultiplier: 1.0, FiringDecreaseCoefficient: 1.8, FiringDecreaseExponent: 0.25, FiringDecreaseOffset: 0.4, NotFiringDecreaseCoefficient: 1.8, NotFiringDecreaseExponent: 0.25, NotFiringDecreaseOffset: 0.4, IdleTime: 0.2, IdleDecreaseCoefficient: 1.8, IdleDecreaseExponent: 0.25, IdleDecreaseOffset: 0.4, DistributionExponent: 0.5, UseDispersionAsRecoilOnly: 0, GunSwayDispersionSettingsAggregateReference: { Item: null } }, GunSwayDispersionMovementSettingsAggregateReference: { Item: null } } in Glacier, { Stationary: { GunSwayDispersionSettingsAggregateReference: { Item: null }, IncreasePerShot: 0.5, IdleDecreaseCoefficient: 1.8, IdleTime: 0.2, UseDispersionAsRecoilOnly: 0, DecreaseOffset: 0.4, DecreaseCoefficient: 1.8, DistributionExponent: 0.5, IdleDecreaseOffset: 0.4, DecreaseExponent: 0.25, FirstShotIncreaseMultiplier: 1.0, IdleDecreaseExponent: 0.25 }, MovingJumpingSprinting: { GunSwayDispersionSettingsAggregateReference: { Item: null }, IncreasePerShot: 0.5, IdleDecreaseCoefficient: 1.8, IdleTime: 0.2, UseDispersionAsRecoilOnly: 0, DecreaseOffset: 0.4, DecreaseCoefficient: 1.8, DistributionExponent: 0.5, IdleDecreaseOffset: 0.4, DecreaseExponent: 0.25, FirstShotIncreaseMultiplier: 1.0, IdleDecreaseExponent: 0.25 }, GunSwayDispersionMovementSettingsAggregateReference: { Item: null } } in Kingston.<br/>
		/// </remarks>
		IGunSwayDispersionMovementSettings Zoomed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GunSwayDispersionMovementSettingsSetAggregateReference: 'PackedEnumerationInt' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { Item: null } in Glacier, Kingston.<br/>
		/// </remarks>
		IPackedEnumerationInt GunSwayDispersionMovementSettingsSetAggregateReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
