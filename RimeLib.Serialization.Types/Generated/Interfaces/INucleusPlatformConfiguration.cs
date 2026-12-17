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

/// <summary>NucleusPlatformConfiguration, in Havana, Warsaw.</summary>
public interface INucleusPlatformConfiguration : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	string BlazeServerClientId { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string BlazeServerRedirectUrl { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string ClientId { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string ClientRedirectUrl { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string ClientSecret { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string DisplayType { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string LoginScope { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	GamePlatform Platform { get; set; }
}
