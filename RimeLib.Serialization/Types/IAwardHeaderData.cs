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
	/// AwardHeaderData, declared in Casablanca, Contact, DAI, Glacier, Havana, Incom, Kingston, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, DAI, Glacier, Havana, Incom, Kingston, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IAwardHeaderData :
		IAbstractAwardData
	{
		/// <remarks>
		/// Group: 'AwardGroup' in Contact, DAI, Havana, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, none in NFS12, Venice.<br/>
		/// Default: 0 in Contact, DAI, Havana, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		AwardGroup Group
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Multiplicity: 'StatsMultiplicity' in Contact, DAI, Havana, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Havana, PVZGW1, Warsaw, none in NFS12, Venice.<br/>
		/// Default: 1 in Contact, DAI, Havana, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		StatsMultiplicity Multiplicity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
