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

/// <summary>OnlineProviderConfiguration, in Havana, Venice, Warsaw.</summary>
public interface IOnlineProviderConfiguration : IEbxSerializable
{
	string Client { get; set; }
	bool IsServer { get; set; }
	GamePlatform Platform { get; set; }
	string SKU { get; set; }
	uint ServerSocketPacketSize { get; set; }
	string ServiceName { get; set; }
	string Version { get; set; }
}
