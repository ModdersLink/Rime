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
	/// GameTweakBucketDamage, declared in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IGameTweakBucketDamage
	{
		/// <remarks>
		/// PlayerDamageBucketTimes: 'Float32[]' in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<float> PlayerDamageBucketTimes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EvasiveBucketTimeSettings: 'EvasiveBucketTimeSettings' in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: { SprintDamageBucketTimes: null, CrouchDamageBucketTimes: null, ProneDamageBucketTimes: null, MovingVehicleDamageBucketTimes: null, VehicleStillDamageBucketTimes: null, SprintSpeed: 5.0, MovingVehicleSpeed: 5.0 } in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IEvasiveBucketTimeSettings EvasiveBucketTimeSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageMultiplier: 'Float32' in Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus.<br/>
		/// Default: 1.0 in Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		float DamageMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
