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
	/// EventScaleData, declared in Contact, DAI, Havana, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Contact, DAI, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, ValueType in NFS12, Venice.<br/>
	/// </remarks>
	public interface IEventScaleData
	{
		/// <remarks>
		/// Event: 'StatEvent' in Contact, DAI, Havana, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, none in NFS12, Venice.<br/>
		/// Default: 3 in Contact, DAI, 356 in Havana, 97 in NFS12, 203 in PVZGW1, Warsaw, 213 in PVZGW2, 248 in Tunguska, 108 in Venice.<br/>
		/// </remarks>
		StatEvent Event
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Scale: 'Float32' in Contact, DAI, Havana, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Havana, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// Default: 1.0 in Contact, DAI, Havana, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float Scale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
