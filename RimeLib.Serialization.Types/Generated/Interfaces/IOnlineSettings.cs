///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System.Collections.Generic;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.Serialization.Types;

/// <summary>OnlineSettings, in Havana, Venice, Warsaw.</summary>
public interface IOnlineSettings : ISystemSettings
{
	BackendType Backend { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int BlazeClientConnectionTimeout { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int BlazeClientTimeout { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int BlazeLogLevel { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int BlazeServerConnectionTimeout { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int BlazeServerTimeout { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IChatSettings> ChatSettings { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ClientIsPresenceEnabled { get; set; }
	string Country { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int DirtySockLogLevel { get; set; }
	/// <summary>In Havana.</summary>
	bool DirtySockServerHandleICMP { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int DirtySockServerPacketQueueCapacity { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool EnableQoS { get; set; }
	OnlineEnvironment Environment { get; set; }
	bool IsSecure { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ILicenseConfiguration> LicenseConfig { get; set; }
	/// <summary>In Havana.</summary>
	uint LoadoutFormat { get; set; }
	bool MatchmakeImmediately { get; set; }
	string MatchmakingMode { get; set; }
	string MatchmakingOptions { get; set; }
	string MatchmakingToken { get; set; }
	uint NegativeUserCacheRefreshPeriod { get; set; }
	BackendType PeerBackend { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string PingSite { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<IOnlinePlatformConfiguration> Platforms { get; set; }
	CtrRef<IOnlineProviderAsset> Provider { get; set; }
	string Region { get; set; }
	/// <summary>In Havana.</summary>
	MatchmakingReputationRequirement ReputationRequirement { get; set; }
	/// <summary>In Warsaw.</summary>
	OnlineEnvironment ResolvedEnvironment { get; set; }
	CtrRef<IRichPresenceData> RichPresence { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ServerAllowAnyReputation { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ServerIsPresenceEnabled { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ServerIsReconfigurable { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string ServerLoginEmail { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string ServerLoginPassword { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string ServerLoginPersonaName { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string ServiceNameOverride { get; set; }
	bool SupportHostMigration { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UseExternalLoginFlow { get; set; }
}
