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
	/// Ps3ParentalLockAgeSettingsForCountry, declared in Casablanca, Contact, DAI, Genesis, Havana, MOHW, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Contact, DAI, Genesis, Havana, MOHW, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IPs3ParentalLockAgeSettingsForCountry
	{
		/// <remarks>
		/// CountryCode: 'CString' in Casablanca, Contact, DAI, Genesis, Havana, MOHW, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, MOHW, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Default: "" in Casablanca, Contact, DAI, Genesis, Havana, MOHW, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		string CountryCode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AgeLevels: 'Ps3AgeLevels' in Casablanca, Contact, DAI, Genesis, Havana, MOHW, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark, none in MOHW, Venice.<br/>
		/// Default: { AgeLevel7: 0, AgeLevel8: 0, AgeLevel9: 0, AgeLevel10: 0 } in Casablanca, Contact, DAI, Genesis, Havana, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark, { AgeLevel3: 0, AgeLevel4: 0, AgeLevel5: 0, AgeLevel7: 0 } in PVZGW1.<br/>
		/// </remarks>
		IPs3AgeLevels AgeLevels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
