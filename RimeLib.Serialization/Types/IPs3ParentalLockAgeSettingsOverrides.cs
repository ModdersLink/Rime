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
	/// Ps3ParentalLockAgeSettingsOverrides, declared in Casablanca, Contact, DAI, Genesis, Havana, MOHW, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, DAI, Genesis, Havana, MOHW, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IPs3ParentalLockAgeSettingsOverrides :
		IDataContainer
	{
		/// <remarks>
		/// Overrides: 'Ps3ParentalLockAgeSettingsForCountry[]' in Casablanca, Contact, DAI, Genesis, Havana, MOHW, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Contact, DAI, Genesis, Havana, MOHW, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<IPs3ParentalLockAgeSettingsForCountry> Overrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
