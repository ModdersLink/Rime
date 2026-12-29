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
	/// OnlineSettings, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// Default of SystemSettings.Name: "Online" in Contact, DAI, Genesis, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IOnlineSettings :
		ISystemSettings
	{
		/// <summary>
		/// The type of OnlineSettings.Provider, which differs between games.
		/// </summary>
		/// <remarks>
		/// IOnlineProviderAsset?: 'OnlineProviderAsset' from Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union ProviderUnion(IOnlineProviderAsset?, IDataContainer?);

		/// <summary>
		/// The type of OnlineSettings.RichPresence, which differs between games.
		/// </summary>
		/// <remarks>
		/// IRichPresenceData?: 'RichPresenceData' from DAI, Genesis, Havana, PVZGW1, Venice, Warsaw.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union RichPresenceUnion(IRichPresenceData?, IDataContainer?);

		/// <summary>
		/// The type of OnlineSettings.ChatSettings, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// IChatSettings?: 'ChatSettings' from NFS12, Venice.<br/>
		/// </remarks>
		public union ChatSettingsUnion(IDataContainer?, IChatSettings?);

		/// <remarks>
		/// Country: 'CString' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, MOHW, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, Genesis, Havana, Incom, Kingston, MOHW, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark, none in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: "AQ" in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark, "" in MOHW.<br/>
		/// </remarks>
		string Country
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RichPresenceData: 'OnlineRichPresenceData' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IOnlineRichPresenceData? RichPresenceData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TrustedLoginPath: 'CString' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Tunguska, Walrus.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, Genesis, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Tunguska, Walrus, none in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: "/server/instance/" in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW3, Roboto, Tunguska, Walrus.<br/>
		/// </remarks>
		string TrustedLoginPath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugMessageCallstackTypeList: 'CString' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: LayoutImmutable in Beyond, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, none in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: "" in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		string DebugMessageCallstackTypeList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Provider: 'OnlineProviderAsset' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, MOHW, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		ProviderUnion Provider
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PingSite: 'CString' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, Genesis, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, none in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: "" in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		string PingSite
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerLoginPersonaName: 'CString' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, Genesis, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, none in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: "" in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		string ServerLoginPersonaName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Platforms: 'OnlinePlatformConfiguration[]' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<IOnlinePlatformConfiguration> Platforms
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerLoginPassword: 'CString' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, Genesis, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, none in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: "" in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		string ServerLoginPassword
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TrustedLoginCertFilename: 'CString' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Roboto, Talladega, Tunguska, Walrus.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, Genesis, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Roboto, Talladega, Tunguska, Walrus, none in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: "server.crt" in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW3, Roboto, Tunguska, Walrus, "" in PVZGW2.<br/>
		/// </remarks>
		string TrustedLoginCertFilename
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerLoginEmail: 'CString' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, Genesis, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, none in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: "" in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		string ServerLoginEmail
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Region: 'CString' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, MOHW, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, Genesis, Havana, Incom, Kingston, MOHW, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark, none in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: "AC" in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark, "" in MOHW.<br/>
		/// </remarks>
		string Region
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerLoginProjectTag: 'CString' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Tunguska, Walrus.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Tunguska, Walrus, none in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: "" in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, PVZGW3, Roboto, Tunguska, Walrus.<br/>
		/// </remarks>
		string ServerLoginProjectTag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugMessageCallstackNameList: 'CString' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, Talladega.<br/>
		/// Flags: Homogeneous | LayoutImmutable in Beyond, Excalibur, Morrison, Homogeneous in Dingo, Dingo_1.0.32.5, Glacier, LayoutImmutable in Kingston, Talladega.<br/>
		/// Default: "" in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison.<br/>
		/// </remarks>
		string DebugMessageCallstackNameList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TrustedLoginKeyFilename: 'CString' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Roboto, Talladega, Tunguska, Walrus.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, Genesis, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Roboto, Talladega, Tunguska, Walrus, none in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: "server.key" in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW3, Roboto, Tunguska, Walrus, "" in PVZGW2.<br/>
		/// </remarks>
		string TrustedLoginKeyFilename
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServiceNameOverride: 'CString' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, Genesis, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, none in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: "" in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		string ServiceNameOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MatchmakingToken: 'CString' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, MOHW, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, Genesis, Havana, Incom, Kingston, MOHW, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark, none in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: "" in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, MOHW, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		string MatchmakingToken
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlazeClientTunnelSocketSendBufSize: 'UInt32' in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 0 in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		uint BlazeClientTunnelSocketSendBufSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlazeServerTimeout: 'Int32' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, Genesis, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 10000 in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		int BlazeServerTimeout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NegativeUserCacheRefreshPeriod: 'UInt32' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, MOHW, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, Genesis, Havana, Incom, Kingston, MOHW, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 3600 in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		uint NegativeUserCacheRefreshPeriod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Environment: 'OnlineEnvironment' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, MOHW, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, Genesis, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, Glacier, none in MOHW, Venice.<br/>
		/// Default: 0 in Beyond, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Venice, Walrus, Warsaw, Whiteshark, 3 in Casablanca, Contact, Tunguska.<br/>
		/// </remarks>
		OnlineEnvironment Environment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlazeClientTunnelSocketRecvBufSize: 'UInt32' in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 0 in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		uint BlazeClientTunnelSocketRecvBufSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DirtySockLogLevel: 'Int32' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, Genesis, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 0 in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark, 3 in Warsaw.<br/>
		/// </remarks>
		int DirtySockLogLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DirtySockMaxLogSize: 'UInt32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, Talladega, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 512 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison.<br/>
		/// </remarks>
		uint DirtySockMaxLogSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlazeClientTimeout: 'Int32' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, Genesis, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 13000 in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		int BlazeClientTimeout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinPlayerCapacity: 'UInt32' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 1 in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		uint MinPlayerCapacity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DirtySockMaxConnectionCount: 'UInt32' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 70 in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, PVZGW3, Roboto, Tunguska, Walrus.<br/>
		/// </remarks>
		uint DirtySockMaxConnectionCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LogLevel: 'LogLevelType' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 0 in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		LogLevelType LogLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PeerPort: 'Int32' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, Genesis, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: -1 in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		int PeerPort
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlazeCachedUserRefreshInterval: 'UInt32' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 1000 in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		uint BlazeCachedUserRefreshInterval
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlazeServerTunnelSocketSendBufSize: 'UInt32' in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 524288 in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		uint BlazeServerTunnelSocketSendBufSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DirtySockServerNetGameLinkQueueLength: 'Int32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: -1 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto.<br/>
		/// </remarks>
		int DirtySockServerNetGameLinkQueueLength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlazeServerTunnelSocketRecvBufSize: 'UInt32' in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 524288 in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		uint BlazeServerTunnelSocketRecvBufSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlazeLogLevel: 'Int32' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, Genesis, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 0 in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		int BlazeLogLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DirtySockServerPacketQueueCapacity: 'Int32' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Havana, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, Havana, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: -1 in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Walrus, Whiteshark, 128 in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		int DirtySockServerPacketQueueCapacity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlazeServerConnectionTimeout: 'Int32' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, Genesis, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 10000 in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		int BlazeServerConnectionTimeout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DirtySockClientPacketQueueCapacity: 'Int32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, Talladega, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: -1 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison.<br/>
		/// </remarks>
		int DirtySockClientPacketQueueCapacity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlazeOutgoingBufferSize: 'UInt32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		uint BlazeOutgoingBufferSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxLocalUserCount: 'UInt32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 1 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto.<br/>
		/// </remarks>
		uint MaxLocalUserCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerBackend: 'OnlineBackend' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: -1208664095 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto.<br/>
		/// </remarks>
		OnlineBackend ServerBackend
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlazeClientConnectionTimeout: 'Int32' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, Genesis, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 13000 in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		int BlazeClientConnectionTimeout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AssertOnPresenceRequestFailures: 'Boolean' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: false in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool AssertOnPresenceRequestFailures
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlazeClientAutoAccountCreation: 'Boolean' in Beyond, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, Morrison, Blittable | Homogeneous in Dingo_1.0.32.5, Glacier, Blittable | LayoutImmutable in Kingston, Talladega.<br/>
		/// Default: false in Beyond, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison.<br/>
		/// </remarks>
		bool BlazeClientAutoAccountCreation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoSetPorts: 'Boolean' in Beyond, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, Morrison, Blittable | Homogeneous in Dingo_1.0.32.5, Glacier, Blittable | LayoutImmutable in Kingston, Talladega.<br/>
		/// Default: false in Beyond, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison.<br/>
		/// </remarks>
		bool AutoSetPorts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DirtySockSingleThreaded: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, Talladega, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: false in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison.<br/>
		/// </remarks>
		bool DirtySockSingleThreaded
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShouldControlBlaze: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: true in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto.<br/>
		/// </remarks>
		bool ShouldControlBlaze
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlazeClientAutoAccountCreationUseHash: 'Boolean' in Beyond, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, Morrison, Blittable | Homogeneous in Dingo_1.0.32.5, Glacier, Blittable | LayoutImmutable in Kingston, Talladega.<br/>
		/// Default: false in Beyond, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison.<br/>
		/// </remarks>
		bool BlazeClientAutoAccountCreationUseHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WaitForQoS: 'Boolean' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: true in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, PVZGW3, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool WaitForQoS
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableNucleusLtOverride: 'Boolean' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: false in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool EnableNucleusLtOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientIsPresenceEnabled: 'Boolean' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, Genesis, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: true in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool ClientIsPresenceEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsSecure: 'Boolean' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, MOHW, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, Genesis, Havana, Incom, Kingston, MOHW, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: true in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool IsSecure
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShouldControlDirtySock: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: true in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		bool ShouldControlDirtySock
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableGamegroupInvites: 'Boolean' in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Excalibur, Genesis, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: false in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		bool EnableGamegroupInvites
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerAllowAnyReputation: 'Boolean' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, Genesis, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: false in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool ServerAllowAnyReputation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerIsReconfigurable: 'Boolean' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, Genesis, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: false in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool ServerIsReconfigurable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoRegisterResources: 'Boolean' in Beyond, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, Morrison, Blittable | Homogeneous in Dingo_1.0.32.5, Glacier, Blittable | LayoutImmutable in Kingston, Talladega.<br/>
		/// Default: false in Beyond, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison.<br/>
		/// </remarks>
		bool AutoRegisterResources
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceAdvertiseLocalAddress: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Talladega, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: false in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, PVZGW3.<br/>
		/// </remarks>
		bool ForceAdvertiseLocalAddress
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableQoS: 'Boolean' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, Genesis, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: true in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool EnableQoS
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerIsPresenceEnabled: 'Boolean' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, Genesis, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: true in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark, false in DAI.<br/>
		/// </remarks>
		bool ServerIsPresenceEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SupportHostMigration: 'Boolean' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, MOHW, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, Genesis, Havana, Incom, Kingston, MOHW, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: false in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool SupportHostMigration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Backend: 'BackendType' in Casablanca, Contact, DAI, Genesis, Havana, MOHW, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark, none in MOHW, Venice.<br/>
		/// Default: 0 in Casablanca, Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		BackendType Backend
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PeerBackend: 'BackendType' in Casablanca, Contact, DAI, Genesis, Havana, MOHW, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark, none in MOHW, Venice.<br/>
		/// Default: 2 in Casablanca, Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		BackendType PeerBackend
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResolvedEnvironment: 'OnlineEnvironment' in Casablanca, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska, Warsaw.<br/>
		/// Default: 3 in Casablanca, Tunguska, Warsaw.<br/>
		/// </remarks>
		OnlineEnvironment ResolvedEnvironment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LicenseConfig: 'LicenseConfiguration' in Casablanca, Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		ILicenseConfiguration LicenseConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerMaxProtoSyncRecvPollCount: 'UInt32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 512 in Casablanca.<br/>
		/// </remarks>
		uint ServerMaxProtoSyncRecvPollCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerProtoIdleTime: 'UInt32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 200 in Casablanca.<br/>
		/// </remarks>
		uint ServerProtoIdleTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TrustedLoginId: 'CString' in Casablanca, Tunguska.<br/>
		/// Flags: LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: "server-$platform-$environment" in Casablanca, Tunguska.<br/>
		/// </remarks>
		string TrustedLoginId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlazeService: 'CString' in Casablanca, Tunguska.<br/>
		/// Flags: LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: "" in Casablanca, Tunguska.<br/>
		/// </remarks>
		string BlazeService
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideCreateGameTemplateName: 'CString' in Casablanca, Walrus.<br/>
		/// Flags: LayoutImmutable in Casablanca, Walrus.<br/>
		/// Default: "" in Casablanca, Walrus.<br/>
		/// </remarks>
		string OverrideCreateGameTemplateName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResettablePool: 'CString' in Casablanca, Walrus.<br/>
		/// Flags: LayoutImmutable in Casablanca, Walrus.<br/>
		/// Default: "" in Casablanca, Walrus.<br/>
		/// </remarks>
		string ResettablePool
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableBlazeTDFLogging: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: true in Casablanca.<br/>
		/// </remarks>
		bool EnableBlazeTDFLogging
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CASLogging: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: false in Casablanca.<br/>
		/// </remarks>
		bool CASLogging
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DirtySockUseSyncInfo: 'Boolean' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: true in Casablanca, false in Tunguska.<br/>
		/// </remarks>
		bool DirtySockUseSyncInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerUseAsyncReceive: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: true in Casablanca.<br/>
		/// </remarks>
		bool ServerUseAsyncReceive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DirtySockVoipEnabled: 'Boolean' in Casablanca, Contact, PVZGW1, Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, PVZGW1, Pamplona, Tunguska, Whiteshark.<br/>
		/// Default: true in Casablanca, Contact, PVZGW1, Pamplona, Tunguska, Whiteshark.<br/>
		/// </remarks>
		bool DirtySockVoipEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MatchmakingRoleEnabled: 'Boolean' in Casablanca, Contact, Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Pamplona, Tunguska, Whiteshark.<br/>
		/// Default: true in Casablanca, Contact, Pamplona, Tunguska, Whiteshark.<br/>
		/// </remarks>
		bool MatchmakingRoleEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DirtySockServerHandleICMP: 'Boolean' in Casablanca, Havana, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Tunguska.<br/>
		/// Default: false in Casablanca, Havana, Tunguska.<br/>
		/// </remarks>
		bool DirtySockServerHandleICMP
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableOfflineCatalogItems: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: true in Casablanca.<br/>
		/// </remarks>
		bool EnableOfflineCatalogItems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceEntireCatalogOffline: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: false in Casablanca.<br/>
		/// </remarks>
		bool ForceEntireCatalogOffline
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlazeForceLocalPersistedInfo: 'Boolean' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: false in Casablanca, Tunguska.<br/>
		/// </remarks>
		bool BlazeForceLocalPersistedInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideCreateGameTemplate: 'Boolean' in Casablanca, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Walrus.<br/>
		/// Default: false in Casablanca, true in Walrus.<br/>
		/// </remarks>
		bool OverrideCreateGameTemplate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TelemetryEnabled: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: true in Contact.<br/>
		/// </remarks>
		bool TelemetryEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QueueCapacityOverride: 'Int32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: -1 in DAI.<br/>
		/// </remarks>
		int QueueCapacityOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RichPresence: 'RichPresenceData' in DAI, Genesis, Havana, PVZGW1, Venice, Warsaw, 'DataContainer' in MOHW.<br/>
		/// Flags: none in DAI, Genesis, Havana, MOHW, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		RichPresenceUnion RichPresence
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MatchmakingOptions: 'CString' in DAI, Genesis, Havana, MOHW, NFS12, PVZGW1, Pamplona, Venice, Warsaw.<br/>
		/// Flags: LayoutImmutable in DAI, Genesis, Havana, MOHW, NFS12, PVZGW1, Pamplona, Venice, Warsaw.<br/>
		/// Default: "" in DAI, Genesis, Havana, MOHW, NFS12, PVZGW1, Pamplona, Venice, Warsaw.<br/>
		/// </remarks>
		string MatchmakingOptions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MatchmakingMode: 'CString' in DAI, Genesis, Havana, MOHW, NFS12, PVZGW1, Pamplona, Venice, Warsaw.<br/>
		/// Flags: LayoutImmutable in DAI, Genesis, Havana, MOHW, NFS12, PVZGW1, Pamplona, Venice, Warsaw.<br/>
		/// Default: "" in DAI, Genesis, Havana, MOHW, NFS12, PVZGW1, Pamplona, Venice, Warsaw.<br/>
		/// </remarks>
		string MatchmakingMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientGameConfigurationOverride: 'CString' in DAI.<br/>
		/// Flags: LayoutImmutable in DAI.<br/>
		/// Default: "" in DAI.<br/>
		/// </remarks>
		string ClientGameConfigurationOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EntitlementQueries: 'EntitlementQuery[]' in DAI, Jupiter.<br/>
		/// Flags: none in DAI, Jupiter.<br/>
		/// </remarks>
		IList<IEntitlementQuery?> EntitlementQueries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PingPeriod: 'UInt32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 10 in DAI.<br/>
		/// </remarks>
		uint PingPeriod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WebFeedUnreadCountFetchPeriod: 'UInt32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 300000 in DAI.<br/>
		/// </remarks>
		uint WebFeedUnreadCountFetchPeriod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WebFeedMaxFetchAttempts: 'UInt32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 3 in DAI.<br/>
		/// </remarks>
		uint WebFeedMaxFetchAttempts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WebFeedMaxItems: 'UInt32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 64 in DAI.<br/>
		/// </remarks>
		uint WebFeedMaxItems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WebFeedMinimumMillisecondsBetweenRequests: 'UInt32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 10000 in DAI.<br/>
		/// </remarks>
		uint WebFeedMinimumMillisecondsBetweenRequests
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WebFeedMillisecondsBetweenNewRequestAttempt: 'UInt32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 10000 in DAI.<br/>
		/// </remarks>
		uint WebFeedMillisecondsBetweenNewRequestAttempt
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WebFeedUrlPrefix: 'CString' in DAI.<br/>
		/// Flags: LayoutImmutable in DAI.<br/>
		/// Default: "/consolefeed/feed/" in DAI.<br/>
		/// </remarks>
		string WebFeedUrlPrefix
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WebFeedCountUrlPrefix: 'CString' in DAI.<br/>
		/// Flags: LayoutImmutable in DAI.<br/>
		/// Default: "/consolefeed/feedcount/" in DAI.<br/>
		/// </remarks>
		string WebFeedCountUrlPrefix
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseExternalLoginFlow: 'Boolean' in DAI, Havana, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, PVZGW1, Warsaw.<br/>
		/// Default: false in DAI, Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		bool UseExternalLoginFlow
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MatchmakeImmediately: 'Boolean' in DAI, Genesis, Havana, MOHW, NFS12, PVZGW1, Pamplona, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Genesis, Havana, MOHW, NFS12, PVZGW1, Pamplona, Venice, Warsaw.<br/>
		/// Default: false in DAI, Genesis, Havana, NFS12, PVZGW1, Pamplona, Venice, Warsaw.<br/>
		/// </remarks>
		bool MatchmakeImmediately
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseFallback: 'Boolean' in DAI, Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Excalibur.<br/>
		/// Default: false in DAI, Excalibur.<br/>
		/// </remarks>
		bool UseFallback
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConnApiAdapterConfigBindIp: 'CString' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: "" in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		string ConnApiAdapterConfigBindIp
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DirtySockInitSocket: 'Boolean' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		bool DirtySockInitSocket
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseDefaultBlazeSdkLoggingCallback: 'Boolean' in Dingo, Dingo_1.0.32.5, Excalibur.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: true in Dingo, Dingo_1.0.32.5, Excalibur.<br/>
		/// </remarks>
		bool UseDefaultBlazeSdkLoggingCallback
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x4ea7986f: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable | Homogeneous in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x4ea7986f
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x14591748: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable | Homogeneous in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x14591748
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlazeLoginWithJwt: 'Boolean' in Dingo, Dingo_1.0.32.5, Excalibur, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier, Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, Excalibur, Glacier.<br/>
		/// </remarks>
		bool BlazeLoginWithJwt
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseDefaultDirtySdkLoggingCallback: 'Boolean' in Dingo, Dingo_1.0.32.5, Excalibur.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: true in Dingo, Dingo_1.0.32.5, Excalibur.<br/>
		/// </remarks>
		bool UseDefaultDirtySdkLoggingCallback
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x343de0d6: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable | Homogeneous in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x343de0d6
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerListensToGameSessionTypeOnly: 'Boolean' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		bool ServerListensToGameSessionTypeOnly
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x6a53b19f: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable | Homogeneous in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x6a53b19f
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerShouldAutoConnectToBlaze: 'Boolean' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: true in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool ServerShouldAutoConnectToBlaze
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerEntitlementQueries: 'EntitlementQuery[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IEntitlementQuery?> ServerEntitlementQueries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoadoutFormat: 'UInt32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 1 in Havana.<br/>
		/// </remarks>
		uint LoadoutFormat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReputationRequirement: 'MatchmakingReputationRequirement' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 1 in Havana.<br/>
		/// </remarks>
		MatchmakingReputationRequirement ReputationRequirement
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlazeEnvironment: 'CString' in Jupiter.<br/>
		/// Flags: LayoutImmutable in Jupiter.<br/>
		/// Default: "" in Jupiter.<br/>
		/// </remarks>
		string BlazeEnvironment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlazeServiceName: 'CString' in Jupiter.<br/>
		/// Flags: LayoutImmutable in Jupiter.<br/>
		/// Default: "" in Jupiter.<br/>
		/// </remarks>
		string BlazeServiceName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlazeClientName: 'CString' in Jupiter.<br/>
		/// Flags: LayoutImmutable in Jupiter.<br/>
		/// Default: "" in Jupiter.<br/>
		/// </remarks>
		string BlazeClientName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlazeClientVersion: 'CString' in Jupiter.<br/>
		/// Flags: LayoutImmutable in Jupiter.<br/>
		/// Default: "" in Jupiter.<br/>
		/// </remarks>
		string BlazeClientVersion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlazeClientSkuId: 'CString' in Jupiter.<br/>
		/// Flags: LayoutImmutable in Jupiter.<br/>
		/// Default: "" in Jupiter.<br/>
		/// </remarks>
		string BlazeClientSkuId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlazeClientId: 'CString' in Jupiter.<br/>
		/// Flags: LayoutImmutable in Jupiter.<br/>
		/// Default: "" in Jupiter.<br/>
		/// </remarks>
		string BlazeClientId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlazeClientSecret: 'CString' in Jupiter.<br/>
		/// Flags: LayoutImmutable in Jupiter.<br/>
		/// Default: "" in Jupiter.<br/>
		/// </remarks>
		string BlazeClientSecret
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlazeServerClientId: 'CString' in Jupiter.<br/>
		/// Flags: LayoutImmutable in Jupiter.<br/>
		/// Default: "" in Jupiter.<br/>
		/// </remarks>
		string BlazeServerClientId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PS3TitleId: 'CString' in Jupiter.<br/>
		/// Flags: LayoutImmutable in Jupiter.<br/>
		/// Default: "" in Jupiter.<br/>
		/// </remarks>
		string PS3TitleId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PS3SpId: 'CString' in Jupiter.<br/>
		/// Flags: LayoutImmutable in Jupiter.<br/>
		/// Default: "" in Jupiter.<br/>
		/// </remarks>
		string PS3SpId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PS3NpCommId: 'CString' in Jupiter.<br/>
		/// Flags: LayoutImmutable in Jupiter.<br/>
		/// Default: "" in Jupiter.<br/>
		/// </remarks>
		string PS3NpCommId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PS3SaveTitleId: 'CString' in Jupiter.<br/>
		/// Flags: LayoutImmutable in Jupiter.<br/>
		/// Default: "" in Jupiter.<br/>
		/// </remarks>
		string PS3SaveTitleId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AgeRating: 'Int32' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: 0 in Jupiter.<br/>
		/// </remarks>
		int AgeRating
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AgeRatingUSK: 'Int32' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: 0 in Jupiter.<br/>
		/// </remarks>
		int AgeRatingUSK
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AgeRatingOFLC: 'Int32' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: 0 in Jupiter.<br/>
		/// </remarks>
		int AgeRatingOFLC
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AgeRatingFPB: 'Int32' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: 0 in Jupiter.<br/>
		/// </remarks>
		int AgeRatingFPB
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AgeRatingDJCTQ: 'Int32' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: 0 in Jupiter.<br/>
		/// </remarks>
		int AgeRatingDJCTQ
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AgeRatingKGRB: 'Int32' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: 0 in Jupiter.<br/>
		/// </remarks>
		int AgeRatingKGRB
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KettleTitleId: 'CString' in Jupiter.<br/>
		/// Flags: LayoutImmutable in Jupiter.<br/>
		/// Default: "" in Jupiter.<br/>
		/// </remarks>
		string KettleTitleId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KettleNpCommId: 'CString' in Jupiter.<br/>
		/// Flags: LayoutImmutable in Jupiter.<br/>
		/// Default: "" in Jupiter.<br/>
		/// </remarks>
		string KettleNpCommId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KettlePSNClientId: 'CString' in Jupiter.<br/>
		/// Flags: LayoutImmutable in Jupiter.<br/>
		/// Default: "" in Jupiter.<br/>
		/// </remarks>
		string KettlePSNClientId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KettlePSNClientSecret: 'CString' in Jupiter.<br/>
		/// Flags: LayoutImmutable in Jupiter.<br/>
		/// Default: "" in Jupiter.<br/>
		/// </remarks>
		string KettlePSNClientSecret
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NucleusBaseUri: 'CString' in Jupiter.<br/>
		/// Flags: LayoutImmutable in Jupiter.<br/>
		/// Default: "" in Jupiter.<br/>
		/// </remarks>
		string NucleusBaseUri
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NucleusBaseProxyUri: 'CString' in Jupiter.<br/>
		/// Flags: LayoutImmutable in Jupiter.<br/>
		/// Default: "" in Jupiter.<br/>
		/// </remarks>
		string NucleusBaseProxyUri
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NucleusWaitingUri: 'CString' in Jupiter.<br/>
		/// Flags: LayoutImmutable in Jupiter.<br/>
		/// Default: "" in Jupiter.<br/>
		/// </remarks>
		string NucleusWaitingUri
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NucleusRedirectUri: 'CString' in Jupiter.<br/>
		/// Flags: LayoutImmutable in Jupiter.<br/>
		/// Default: "" in Jupiter.<br/>
		/// </remarks>
		string NucleusRedirectUri
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NucleusScope: 'CString' in Jupiter.<br/>
		/// Flags: LayoutImmutable in Jupiter.<br/>
		/// Default: "" in Jupiter.<br/>
		/// </remarks>
		string NucleusScope
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// XboxOneTitleId: 'CString' in Jupiter.<br/>
		/// Flags: LayoutImmutable in Jupiter.<br/>
		/// Default: "" in Jupiter.<br/>
		/// </remarks>
		string XboxOneTitleId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SCID: 'CString' in Jupiter.<br/>
		/// Flags: LayoutImmutable in Jupiter.<br/>
		/// Default: "" in Jupiter.<br/>
		/// </remarks>
		string SCID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ByteVaultLicenseQueries: 'ByteVaultLicenseQuery[]' in Jupiter.<br/>
		/// Flags: none in Jupiter.<br/>
		/// </remarks>
		IList<IByteVaultLicenseQuery?> ByteVaultLicenseQueries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ByteVaultHostNameDev: 'CString' in Jupiter.<br/>
		/// Flags: LayoutImmutable in Jupiter.<br/>
		/// Default: "" in Jupiter.<br/>
		/// </remarks>
		string ByteVaultHostNameDev
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ByteVaultPortDev: 'Int32' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: 0 in Jupiter.<br/>
		/// </remarks>
		int ByteVaultPortDev
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ByteVaultHostNameTest: 'CString' in Jupiter.<br/>
		/// Flags: LayoutImmutable in Jupiter.<br/>
		/// Default: "" in Jupiter.<br/>
		/// </remarks>
		string ByteVaultHostNameTest
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ByteVaultPortTest: 'Int32' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: 0 in Jupiter.<br/>
		/// </remarks>
		int ByteVaultPortTest
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ByteVaultPlatformContext: 'CString' in Jupiter.<br/>
		/// Flags: LayoutImmutable in Jupiter.<br/>
		/// Default: "" in Jupiter.<br/>
		/// </remarks>
		string ByteVaultPlatformContext
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ByteVaultCrossPlatformContext: 'CString' in Jupiter.<br/>
		/// Flags: LayoutImmutable in Jupiter.<br/>
		/// Default: "" in Jupiter.<br/>
		/// </remarks>
		string ByteVaultCrossPlatformContext
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ByteVaultPicturesCategory: 'CString' in Jupiter.<br/>
		/// Flags: LayoutImmutable in Jupiter.<br/>
		/// Default: "" in Jupiter.<br/>
		/// </remarks>
		string ByteVaultPicturesCategory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ByteVaultScreenshotsCategory: 'CString' in Jupiter.<br/>
		/// Flags: LayoutImmutable in Jupiter.<br/>
		/// Default: "" in Jupiter.<br/>
		/// </remarks>
		string ByteVaultScreenshotsCategory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ByteVaultPicturesContentType: 'CString' in Jupiter.<br/>
		/// Flags: LayoutImmutable in Jupiter.<br/>
		/// Default: "" in Jupiter.<br/>
		/// </remarks>
		string ByteVaultPicturesContentType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ByteVaultDownloadablePicturesCategory: 'CString' in Jupiter.<br/>
		/// Flags: LayoutImmutable in Jupiter.<br/>
		/// Default: "" in Jupiter.<br/>
		/// </remarks>
		string ByteVaultDownloadablePicturesCategory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OriginContentId: 'CString' in Jupiter.<br/>
		/// Flags: LayoutImmutable in Jupiter.<br/>
		/// Default: "" in Jupiter.<br/>
		/// </remarks>
		string OriginContentId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OriginTitle: 'CString' in Jupiter.<br/>
		/// Flags: LayoutImmutable in Jupiter.<br/>
		/// Default: "" in Jupiter.<br/>
		/// </remarks>
		string OriginTitle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OriginMultiplayerId: 'CString' in Jupiter.<br/>
		/// Flags: LayoutImmutable in Jupiter.<br/>
		/// Default: "" in Jupiter.<br/>
		/// </remarks>
		string OriginMultiplayerId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OriginLanguage: 'CString' in Jupiter.<br/>
		/// Flags: LayoutImmutable in Jupiter.<br/>
		/// Default: "" in Jupiter.<br/>
		/// </remarks>
		string OriginLanguage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChatSettings: 'DataContainer' in MOHW, 'ChatSettings' in NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// </remarks>
		ChatSettingsUnion ChatSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsCharacterCreator: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool IsCharacterCreator
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DataCenterId: 'CString' in NFS12.<br/>
		/// Flags: LayoutImmutable in NFS12.<br/>
		/// Default: "" in NFS12.<br/>
		/// </remarks>
		string DataCenterId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DataCenterCountryCode: 'CString' in NFS12.<br/>
		/// Flags: LayoutImmutable in NFS12.<br/>
		/// Default: "" in NFS12.<br/>
		/// </remarks>
		string DataCenterCountryCode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnablePersistenceMemCard: 'Boolean' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: false in NFS12.<br/>
		/// </remarks>
		bool EnablePersistenceMemCard
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShowOnscreenDiagnostics: 'Boolean' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: false in NFS12.<br/>
		/// </remarks>
		bool ShowOnscreenDiagnostics
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SendTestMessages: 'Boolean' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: false in NFS12.<br/>
		/// </remarks>
		bool SendTestMessages
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MultipleVirtualMachines: 'Boolean' in PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1.<br/>
		/// Default: false in PVZGW1.<br/>
		/// </remarks>
		bool MultipleVirtualMachines
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugSkipSignIn: 'Boolean' in PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1.<br/>
		/// Default: false in PVZGW1.<br/>
		/// </remarks>
		bool DebugSkipSignIn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsOriginEnvProd: 'Boolean' in PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1.<br/>
		/// Default: false in PVZGW1.<br/>
		/// </remarks>
		bool IsOriginEnvProd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MatchmakingTokenSuffix: 'CString' in PVZGW2.<br/>
		/// Flags: LayoutImmutable in PVZGW2.<br/>
		/// Default: "" in PVZGW2.<br/>
		/// </remarks>
		string MatchmakingTokenSuffix
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MatchmakingTokenPatchSuffix: 'CString' in PVZGW2.<br/>
		/// Flags: LayoutImmutable in PVZGW2.<br/>
		/// Default: "" in PVZGW2.<br/>
		/// </remarks>
		string MatchmakingTokenPatchSuffix
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlazeClientSettingsRetryTime: 'Int32' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2.<br/>
		/// Default: 5 in PVZGW2.<br/>
		/// </remarks>
		int BlazeClientSettingsRetryTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsTrialMode: 'Boolean' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2.<br/>
		/// Default: false in PVZGW2.<br/>
		/// </remarks>
		bool IsTrialMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientVersionOverride: 'CString' in Pamplona.<br/>
		/// Flags: LayoutImmutable in Pamplona.<br/>
		/// Default: "" in Pamplona.<br/>
		/// </remarks>
		string ClientVersionOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VaultData: 'VaultData' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// Default: { VaultSecretDataPath: "server-$platform-$environment", VaultSecretUrlPath: "secrets/kv/data/", VaultLoginPath: "/native_data/VaultLogin/", VaultBaseUrl: "https://ess.ea.com/v1/", VaultGameNamespace: "org-project-env", VaultLoginSecretFilename: "server.secret", VaultAppRoleLoginUrlPath: "auth/approle/login", VaultLoginAppRoleFilename: "server.approle", VaultServerLoginEnabled: false } in Roboto.<br/>
		/// </remarks>
		IVaultData VaultData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MatchmakingScenario: 'CString' in Whiteshark.<br/>
		/// Flags: LayoutImmutable in Whiteshark.<br/>
		/// Default: "" in Whiteshark.<br/>
		/// </remarks>
		string MatchmakingScenario
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MatchmakingScenarioWithLevel: 'CString' in Whiteshark.<br/>
		/// Flags: LayoutImmutable in Whiteshark.<br/>
		/// Default: "" in Whiteshark.<br/>
		/// </remarks>
		string MatchmakingScenarioWithLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxPlayerCapacity: 'UInt32' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 66 in Whiteshark.<br/>
		/// </remarks>
		uint MaxPlayerCapacity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameQueueCapacity: 'UInt32' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 0 in Whiteshark.<br/>
		/// </remarks>
		uint GameQueueCapacity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
