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

/// <summary>TabletCommanderOrder, in Warsaw.</summary>
public interface ITabletCommanderOrder : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	uint ControlPointId { get; set; }
	/// <summary>In Warsaw.</summary>
	uint ControllableId { get; set; }
	/// <summary>In Warsaw.</summary>
	uint IssuedToPlayerId { get; set; }
	/// <summary>In Warsaw.</summary>
	byte OrderType { get; set; }
	/// <summary>In Warsaw.</summary>
	byte ReplyType { get; set; }
	/// <summary>In Warsaw.</summary>
	ushort TargetX { get; set; }
	/// <summary>In Warsaw.</summary>
	ushort TargetY { get; set; }
}
