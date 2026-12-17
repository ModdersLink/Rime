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

/// <summary>TabletCommanderTryConnectMessage, in Warsaw.</summary>
public interface ITabletCommanderTryConnectMessage : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	string DeviceModel { get; set; }
	/// <summary>In Warsaw.</summary>
	string DeviceNetworkConnection { get; set; }
	/// <summary>In Warsaw.</summary>
	string DeviceOsVersion { get; set; }
	/// <summary>In Warsaw.</summary>
	TabletCommanderPlatform Platform { get; set; }
	/// <summary>In Warsaw.</summary>
	ulong PlayerId { get; set; }
	/// <summary>In Warsaw.</summary>
	string PlayerName { get; set; }
	/// <summary>In Warsaw.</summary>
	uint TCClientProtocolVersion { get; set; }
}
