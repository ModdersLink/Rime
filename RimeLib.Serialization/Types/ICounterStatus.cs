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
	/// CounterStatus, declared in Contact, DAI, Havana, Incom, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Contact, DAI, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, Blittable | Homogeneous | ValueType in Incom, PVZGW3, Walrus, ValueType in Venice.<br/>
	/// </remarks>
	public interface ICounterStatus
	{
		/// <remarks>
		/// CurrentValue: 'Float32' in Contact, DAI, Havana, Incom, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Havana, Incom, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0.0 in Contact, DAI, Havana, Incom, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float CurrentValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OriginalValue: 'Float32' in Contact, DAI, Havana, Incom, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Havana, Incom, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0.0 in Contact, DAI, Havana, Incom, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float OriginalValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CodeHash: 'UInt32' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: 0 in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		uint CodeHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
