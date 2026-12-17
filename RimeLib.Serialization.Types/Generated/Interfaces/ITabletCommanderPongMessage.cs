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

/// <summary>TabletCommanderPongMessage, in Warsaw.</summary>
public interface ITabletCommanderPongMessage : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	float PingTime { get; set; }
	/// <summary>In Warsaw.</summary>
	float PongTime { get; set; }
}
