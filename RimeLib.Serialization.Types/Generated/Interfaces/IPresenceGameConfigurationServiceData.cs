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

/// <summary>PresenceGameConfigurationServiceData, in Havana, Venice, Warsaw.</summary>
public interface IPresenceGameConfigurationServiceData : IPresenceServiceData
{
	IOnlineEnvironmentConsoleUrl ConfigUrl { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<IGameConfigurationContentMapping> ContentMappings { get; set; }
}
