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
	/// StatSpamSetting, declared in Contact, DAI, Havana, Incom, MOHW, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Contact, DAI, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, Blittable | Homogeneous | ValueType in Incom, Walrus, ValueType in MOHW, Venice.<br/>
	/// </remarks>
	public interface IStatSpamSetting
	{
		/// <remarks>
		/// Event: 'StatEvent' in Contact, DAI, Havana, MOHW, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, none in MOHW, Venice.<br/>
		/// Default: 3 in Contact, DAI, 356 in Havana, 203 in PVZGW1, Warsaw, 213 in PVZGW2, 248 in Tunguska, 108 in Venice.<br/>
		/// </remarks>
		StatEvent Event
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AmountLimit: 'UInt32' in Contact, DAI, Havana, Incom, MOHW, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Havana, Incom, MOHW, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0 in Contact, DAI, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		uint AmountLimit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeLimit: 'Float32' in Contact, DAI, Havana, Incom, MOHW, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Havana, Incom, MOHW, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0.0 in Contact, DAI, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float TimeLimit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerToPlayer: 'Boolean' in Contact, DAI, Havana, Incom, MOHW, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Havana, Incom, MOHW, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: false in Contact, DAI, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool PlayerToPlayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatEvent: 'StatEvent' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: 109 in Incom, 87 in Walrus, 67 in Whiteshark.<br/>
		/// </remarks>
		StatEvent StatEvent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
