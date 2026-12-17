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

/// <summary>OnlineProviderConfigurationList, in Havana.</summary>
public interface IOnlineProviderConfigurationList : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	List<IOnlineProviderConfiguration> ConfigurationData { get; set; }
	/// <summary>In Havana.</summary>
	OnlineEnvironment Environment { get; set; }
}
