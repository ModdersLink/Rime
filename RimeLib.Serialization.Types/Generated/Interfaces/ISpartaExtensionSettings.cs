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

/// <summary>SpartaExtensionSettings, in Warsaw.</summary>
public interface ISpartaExtensionSettings : ISystemSettings
{
	/// <summary>In Warsaw.</summary>
	string GatewayHost { get; set; }
	/// <summary>In Warsaw.</summary>
	string GatewayProtocol { get; set; }
	/// <summary>In Warsaw.</summary>
	bool OnlineDebugEnabled { get; set; }
	/// <summary>In Warsaw.</summary>
	bool OriginAccountAssocWorkaroundsEnabled { get; set; }
	/// <summary>In Warsaw.</summary>
	string ServiceOverride { get; set; }
	/// <summary>In Warsaw.</summary>
	string SpartaBundleAssePath { get; set; }
	/// <summary>In Warsaw.</summary>
	string SpartaSuperBundleAssetPath { get; set; }
}
