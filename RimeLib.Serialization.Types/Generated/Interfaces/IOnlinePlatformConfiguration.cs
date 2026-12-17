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

/// <summary>OnlinePlatformConfiguration, in Havana, Venice, Warsaw.</summary>
public interface IOnlinePlatformConfiguration : IEbxSerializable
{
	RefArray<IPresenceBackendData> ClientBackends { get; set; }
	bool IsFallback { get; set; }
	GamePlatform Platform { get; set; }
	RefArray<IServerBackendData> ServerBackends { get; set; }
	CtrRef<IOnlineServicesAsset> Services { get; set; }
}
