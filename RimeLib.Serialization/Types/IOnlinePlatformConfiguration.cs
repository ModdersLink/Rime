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
	/// OnlinePlatformConfiguration, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, MOHW, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, MOHW, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IOnlinePlatformConfiguration
	{
		/// <summary>
		/// The type of OnlinePlatformConfiguration.ServerBackends, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IPresenceBackendData?&gt;: 'PresenceBackendData[]' from Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// IList&lt;IServerBackendData?&gt;: 'ServerBackendData[]' from Casablanca, Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// IList&lt;IDataContainer?&gt;: 'DataContainer[]' from MOHW.<br/>
		/// </remarks>
		public union ServerBackendsUnion(IList<IPresenceBackendData?>, IList<IServerBackendData?>, IList<IDataContainer?>);

		/// <summary>
		/// The type of OnlinePlatformConfiguration.ClientBackends, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IPresenceBackendData?&gt;: 'PresenceBackendData[]' from Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// IList&lt;IDataContainer?&gt;: 'DataContainer[]' from MOHW.<br/>
		/// </remarks>
		public union ClientBackendsUnion(IList<IPresenceBackendData?>, IList<IDataContainer?>);

		/// <summary>
		/// The type of OnlinePlatformConfiguration.Services, which differs between games.
		/// </summary>
		/// <remarks>
		/// IOnlineServicesAsset?: 'OnlineServicesAsset' from Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union ServicesUnion(IOnlineServicesAsset?, IDataContainer?);

		/// <summary>
		/// The type of OnlinePlatformConfiguration.Platform, which differs between games.
		/// </summary>
		/// <remarks>
		/// GamePlatform: 'GamePlatform' from Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, MOHW, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// OnlinePlatform: 'OnlinePlatform' from NFS12.<br/>
		/// </remarks>
		public union PlatformUnion(GamePlatform, OnlinePlatform);

		/// <remarks>
		/// ServerBackends: 'PresenceBackendData[]' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, 'ServerBackendData[]' in Casablanca, Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark, 'DataContainer[]' in MOHW.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, MOHW, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		ServerBackendsUnion ServerBackends
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientBackends: 'PresenceBackendData[]' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark, 'DataContainer[]' in MOHW.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, MOHW, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		ClientBackendsUnion ClientBackends
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Services: 'OnlineServicesAsset' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, MOHW, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		ServicesUnion Services
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerGameBackends: 'PresenceBackendData[]' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		IList<IPresenceBackendData?> ServerGameBackends
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlatformData: 'OnlinePlatformData' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IOnlinePlatformData? PlatformData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerServices: 'OnlineServicesAsset' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		IOnlineServicesAsset? ServerServices
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Platform: 'GamePlatform' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, MOHW, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark, 'OnlinePlatform' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, Genesis, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, Glacier, none in MOHW, NFS12, Venice.<br/>
		/// Default: 12 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, Talladega, 8 in Casablanca, Contact, Incom, Walrus, 9 in DAI, PVZGW3, Roboto, 10 in Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark, 6 in Havana, PVZGW1, Warsaw, 0 in NFS12, 4 in Venice.<br/>
		/// </remarks>
		PlatformUnion Platform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsFallback: 'Boolean' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, MOHW, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, Genesis, Havana, Incom, Kingston, MOHW, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: false in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool IsFallback
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnlinePlatform: 'OnlineProviderPlatform' in Dingo, Dingo_1.0.32.5, Glacier, Incom.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier, Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 2 in Dingo, Dingo_1.0.32.5, Glacier, Incom.<br/>
		/// </remarks>
		OnlineProviderPlatform OnlinePlatform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Backends: 'PresenceBackendData[]' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IList<IPresenceBackendData?> Backends
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
