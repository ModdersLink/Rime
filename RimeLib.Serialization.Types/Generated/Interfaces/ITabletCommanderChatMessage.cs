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

/// <summary>TabletCommanderChatMessage, in Warsaw.</summary>
public interface ITabletCommanderChatMessage : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	TabletCommanderChatChannel Channel { get; set; }
	/// <summary>In Warsaw.</summary>
	string ChatMessage { get; set; }
	/// <summary>In Warsaw.</summary>
	uint SenderPlayerId { get; set; }
}
