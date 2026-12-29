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
	/// GunSwayStanceTransition, declared in Contact, Havana, Incom, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, Blittable | Homogeneous | ValueType in Incom, Walrus, ValueType in MOHW, NFS12, Venice.<br/>
	/// </remarks>
	public interface IGunSwayStanceTransition
	{
		/// <remarks>
		/// MaxPenaltyValue: 'GunSwayDispersionData' in Contact, Havana, Incom, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, Blittable | Homogeneous in Incom, Walrus, none in MOHW, NFS12, Venice.<br/>
		/// Default: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0 } in Contact, Havana, PVZGW1, PVZGW2, Venice, Whiteshark, { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0, NoFireDecreasePerSecond: 15.0, NoFireTimeThreshold: 0.2 } in Incom, Tunguska, Walrus, Warsaw, { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 11.0 } in NFS12.<br/>
		/// </remarks>
		IGunSwayDispersionData MaxPenaltyValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CoolDown: 'Float32' in Contact, Havana, Incom, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Havana, Incom, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0.0 in Contact, Havana, Incom, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float CoolDown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
