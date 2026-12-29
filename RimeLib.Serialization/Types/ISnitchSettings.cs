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
	/// SnitchSettings, declared in Casablanca, Excalibur, Genesis, Incom, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Excalibur, Genesis, Incom, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Whiteshark.<br/>
	/// Default of SystemSettings.Name: "Snitch" in Genesis, PVZGW2, Whiteshark.<br/>
	/// Default of SystemSettings.Platform: 1 in PVZGW2, Whiteshark.<br/>
	/// </remarks>
	public interface ISnitchSettings :
		ISystemSettings
	{
		/// <remarks>
		/// Url: 'CString' in Casablanca, Incom, PVZGW3, Walrus.<br/>
		/// Flags: LayoutImmutable in Casablanca, Incom, PVZGW3, Walrus.<br/>
		/// Default: "" in Casablanca, Incom, PVZGW3, Walrus.<br/>
		/// </remarks>
		string Url
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LogTransmitterProvider: 'LogTransmitterProviderSettings' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// Default: { Url: "", Enabled: true, SSL: true } in Casablanca.<br/>
		/// </remarks>
		ILogTransmitterProviderSettings LogTransmitterProvider
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContactProvider: 'ContactProviderSettings' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// Default: { Url: "", SnapshotRefreshFrequency: 10.0, Enabled: true, SSL: true, GzipCompression: true } in Casablanca.<br/>
		/// </remarks>
		IContactProviderSettings ContactProvider
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatsDProvider: 'StatsDProviderSettings' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// Default: { Url: "127.0.0.1:8125", SnapshotRefreshFrequency: 10.0, Enabled: true } in Casablanca.<br/>
		/// </remarks>
		IStatsDProviderSettings StatsDProvider
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistroProvider: 'DistroProviderSettings' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// Default: { Url: "127.0.0.1:8183/api/gameserver/", SnapshotRefreshFrequency: 10.0, Enabled: false, SSL: false, GzipCompression: true } in Casablanca.<br/>
		/// </remarks>
		IDistroProviderSettings DistroProvider
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LiveScoreboardProvider: 'LiveScoreboardProviderSettings' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// Default: { Url: "", SnapshotRefreshFrequency: 3.0, RolloutModulo: 0, Enabled: true, SSL: true, GzipCompression: true } in Casablanca.<br/>
		/// </remarks>
		ILiveScoreboardProviderSettings LiveScoreboardProvider
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameName: 'CString' in Casablanca, Excalibur, Roboto, Talladega.<br/>
		/// Flags: LayoutImmutable in Casablanca, Excalibur, Roboto, Talladega.<br/>
		/// Default: "" in Casablanca, Excalibur, Roboto, Talladega.<br/>
		/// </remarks>
		string GameName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Casablanca, Excalibur, Genesis, Incom, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Excalibur, Genesis, Incom, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Whiteshark.<br/>
		/// Default: true in Casablanca, Excalibur, Genesis, Incom, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SSL: 'Boolean' in Casablanca, Incom, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, PVZGW3, Walrus.<br/>
		/// Default: true in Casablanca, Incom, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool SSL
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EditorialConfigEnabled: 'Boolean' in Casablanca, Excalibur, Genesis, Incom, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Excalibur, Genesis, Incom, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Whiteshark.<br/>
		/// Default: true in Casablanca, Excalibur, Genesis, Incom, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool EditorialConfigEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DataProviders: 'URLConfigData[]' in Incom, PVZGW3, Walrus.<br/>
		/// Flags: none in Incom, PVZGW3, Walrus.<br/>
		/// </remarks>
		IList<IURLConfigData?> DataProviders
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
