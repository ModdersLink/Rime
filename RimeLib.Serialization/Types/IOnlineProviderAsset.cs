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
	/// OnlineProviderAsset, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, MOHW, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, MOHW, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IOnlineProviderAsset :
		IAsset
	{
		/// <summary>
		/// The type of OnlineProviderAsset.Configurations, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IOnlineProviderConfiguration&gt;: 'OnlineProviderConfiguration[]' from Beyond, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Incom, Kingston, MOHW, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// IList&lt;IPlatformOnlineProviderConfiguration&gt;: 'PlatformOnlineProviderConfiguration[]' from Casablanca.<br/>
		/// IList&lt;IOnlineProviderConfigurationList&gt;: 'OnlineProviderConfigurationList[]' from Havana.<br/>
		/// </remarks>
		public union ConfigurationsUnion(IList<IOnlineProviderConfiguration>, IList<IPlatformOnlineProviderConfiguration>, IList<IOnlineProviderConfigurationList>);

		/// <remarks>
		/// Configurations: 'OnlineProviderConfiguration[]' in Beyond, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Incom, Kingston, MOHW, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark, 'PlatformOnlineProviderConfiguration[]' in Casablanca, 'OnlineProviderConfigurationList[]' in Havana.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, MOHW, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		ConfigurationsUnion Configurations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Client: 'CString' in Casablanca.<br/>
		/// Flags: LayoutImmutable in Casablanca.<br/>
		/// Default: "" in Casablanca.<br/>
		/// </remarks>
		string Client
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerSocketPacketSize: 'UInt32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0 in Casablanca.<br/>
		/// </remarks>
		uint ServerSocketPacketSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlatformBindings: 'PlatformBinding[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<IPlatformBinding> PlatformBindings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultConfiguration: 'OnlineProviderConfiguration' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// Default: { ServiceName: "", Client: "", SKU: "", ServerSocketPacketSize: 0 } in Casablanca.<br/>
		/// </remarks>
		IOnlineProviderConfiguration DefaultConfiguration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
