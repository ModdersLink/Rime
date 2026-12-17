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

/// <summary>LiveServerProxySettings, in Havana, Warsaw.</summary>
public interface ILiveServerProxySettings : ISystemSettings
{
	/// <summary>In Warsaw.</summary>
	bool DistroDataProviderEnabled { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DistroDataProviderGzipCompressionEnabled { get; set; }
	/// <summary>In Warsaw.</summary>
	float DistroDataProviderSnapshotRefreshFrequency { get; set; }
	/// <summary>In Warsaw.</summary>
	string DistroDataProviderUrl { get; set; }
	/// <summary>In Warsaw.</summary>
	float DnsRefreshFrequency { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool EditorialConfigEnabled { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool Enabled { get; set; }
	/// <summary>In Warsaw.</summary>
	string Host { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool LiveScoreboardProviderEnabled { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int LiveScoreboardProviderRolloutModulo { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float LiveScoreboardProviderSnapshotRefreshFrequency { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string LiveScoreboardProviderUrl { get; set; }
	/// <summary>In Warsaw.</summary>
	bool LiveScoreboardProviderUseUDP { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool MetricsProviderEnabled { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool MetricsProviderGzipCompressionEnabled { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool MetricsProviderKeyConflictDetectionEnabled { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MetricsProviderSnapshotRefreshFrequency { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string MetricsProviderUrl { get; set; }
	/// <summary>In Warsaw.</summary>
	int Port { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ServerQueryProviderEnabled { get; set; }
	/// <summary>In Warsaw.</summary>
	int ServerQueryProviderMaxQueriesPerSecond { get; set; }
	/// <summary>In Warsaw.</summary>
	float ServerQueryProviderSnapshotRefreshFrequency { get; set; }
}
