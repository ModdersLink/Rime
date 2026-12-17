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

/// <summary>TabletCommanderMessageListPacket, in Warsaw.</summary>
public interface ITabletCommanderMessageListPacket : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	IList<TabletCommanderMessageType> MessageTypeList { get; set; }
	/// <summary>In Warsaw.</summary>
	ITabletCommanderPacketBase PacketBase { get; set; }
}
