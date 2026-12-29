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
	/// DiceOnlineSettings, declared in Casablanca, Glacier, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston, Walrus.<br/>
	/// </remarks>
	public interface IDiceOnlineSettings :
		ISystemSettings
	{
		/// <remarks>
		/// LogLevel: 'DiceOnlineLogLevelT' in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: 4 in Casablanca, Glacier, Kingston, 0 in Walrus.<br/>
		/// </remarks>
		DiceOnlineLogLevelT LogLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableProtobufPayloadLogging: 'Boolean' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		bool EnableProtobufPayloadLogging
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AsyncGatewayRpcResponseProcessing: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: true in Casablanca.<br/>
		/// </remarks>
		bool AsyncGatewayRpcResponseProcessing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Ps5PremiumContentMarker: 'CString' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: "CONTENTMARKER001" in Glacier.<br/>
		/// </remarks>
		string Ps5PremiumContentMarker
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SteamBetaBranchNamePrefix: 'CString' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: "int-" in Glacier.<br/>
		/// </remarks>
		string SteamBetaBranchNamePrefix
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SteamEnvironment: 'CString' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: "PROD" in Glacier.<br/>
		/// </remarks>
		string SteamEnvironment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Ps5GraniteContentMarker: 'CString' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: "CONTENTMARKER002" in Glacier.<br/>
		/// </remarks>
		string Ps5GraniteContentMarker
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PcGroupName: 'CString' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: "GLACIERPC" in Glacier.<br/>
		/// </remarks>
		string PcGroupName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EaPremiumMarkerEntitlementTag: 'CString' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: "bf_marker001" in Glacier.<br/>
		/// </remarks>
		string EaPremiumMarkerEntitlementTag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// XboxPremiumDurable: 'CString' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: "9N01DS1SN5TT" in Glacier.<br/>
		/// </remarks>
		string XboxPremiumDurable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// XboxPremiumDiscDurable: 'CString' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: "9P95MKQFGHQK" in Glacier.<br/>
		/// </remarks>
		string XboxPremiumDiscDurable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DirtySockMaxConnectionCount: 'UInt32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 134 in Glacier, Kingston.<br/>
		/// </remarks>
		uint DirtySockMaxConnectionCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SteamPremiumMarkerAppId: 'UInt32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 3028320 in Glacier.<br/>
		/// </remarks>
		uint SteamPremiumMarkerAppId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EadpLogLevel: 'EadpLogLevel' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 4 in Glacier, Kingston.<br/>
		/// </remarks>
		EadpLogLevel EadpLogLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GrpcMessageCutOff: 'Int32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 500 in Glacier, Kingston.<br/>
		/// </remarks>
		int GrpcMessageCutOff
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SteamAppId: 'UInt32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 2807960 in Glacier.<br/>
		/// </remarks>
		uint SteamAppId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlatformAchievementsEnabled: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: true in Glacier, Kingston.<br/>
		/// </remarks>
		bool PlatformAchievementsEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableDirtySockAndBlazeSDK: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool DisableDirtySockAndBlazeSDK
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IdleEadpHubEnabled: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool IdleEadpHubEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PresenceUpdatesEnabled: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool PresenceUpdatesEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableOnlineExtensionService: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool DisableOnlineExtensionService
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnablePhotonLogging: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool EnablePhotonLogging
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GrpcMessageLog: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool GrpcMessageLog
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReportAuthLicenseCheckError: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool ReportAuthLicenseCheckError
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoggingToConsoleEnabled: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: true in Glacier, Kingston.<br/>
		/// </remarks>
		bool LoggingToConsoleEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoadGeneratedErrors: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool LoadGeneratedErrors
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
