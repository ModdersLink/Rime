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
	/// NucleusPresenceBackendData, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
	/// Default of PresenceBackendData.BackendType: -577343834 in Beyond, Dingo, Excalibur, Glacier, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
	/// </remarks>
	public interface INucleusPresenceBackendData :
		IPresenceBackendData
	{
		/// <remarks>
		/// Platforms: 'NucleusPlatformConfiguration[]' in Beyond, Casablanca, Contact, DAI, Genesis, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, DAI, Genesis, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<INucleusPlatformConfiguration> Platforms
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PsnClientId: 'CString' in Casablanca, PVZGW2, Pamplona, Tunguska.<br/>
		/// Flags: LayoutImmutable in Casablanca, PVZGW2, Pamplona, Tunguska.<br/>
		/// Default: "" in Casablanca, PVZGW2, Pamplona, Tunguska.<br/>
		/// </remarks>
		string PsnClientId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Environments: 'NucleusEnvironmentConfiguration[]' in Contact, DAI, Genesis, Havana, PVZGW1, Warsaw, Whiteshark.<br/>
		/// Flags: none in Contact, DAI, Genesis, Havana, PVZGW1, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<INucleusEnvironmentConfiguration> Environments
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
