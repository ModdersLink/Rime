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

/// <summary>VeniceOnlineConfiguration, in Venice.</summary>
public interface IVeniceOnlineConfiguration : IOnlineConfiguration
{
	/// <summary>In Venice.</summary>
	RefArray<IEntitlementQuery> EntitlementQueries { get; set; }
	/// <summary>In Venice.</summary>
	List<IOnlinePlatformConfiguration> Platforms { get; set; }
	/// <summary>In Venice.</summary>
	bool UseFallback { get; set; }
}
