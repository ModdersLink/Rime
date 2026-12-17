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

/// <summary>TabletCommanderPacketBase, in Warsaw.</summary>
public interface ITabletCommanderPacketBase : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	byte PacketFrequency { get; set; }
	/// <summary>In Warsaw.</summary>
	TabletCommanderPacketType PacketType { get; set; }
	/// <summary>In Warsaw.</summary>
	float ServerTime { get; set; }
}
