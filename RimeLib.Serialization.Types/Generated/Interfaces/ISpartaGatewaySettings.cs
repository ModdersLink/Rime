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

/// <summary>SpartaGatewaySettings, in Warsaw.</summary>
public interface ISpartaGatewaySettings : ISystemSettings
{
	/// <summary>In Warsaw.</summary>
	string GatewayHostOverride { get; set; }
	/// <summary>In Warsaw.</summary>
	uint ManifestDownloadNumRetries { get; set; }
	/// <summary>In Warsaw.</summary>
	List<ISpartaGatewayToOnlineEnvironmentMapping> ManifestSettings { get; set; }
	/// <summary>In Warsaw.</summary>
	bool RemoteManifestFeatureEnabled { get; set; }
}
