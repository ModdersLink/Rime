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

/// <summary>TabletCommanderSquadRequest, in Warsaw.</summary>
public interface ITabletCommanderSquadRequest : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	byte ActionType { get; set; }
	/// <summary>In Warsaw.</summary>
	uint ControlPointId { get; set; }
	/// <summary>In Warsaw.</summary>
	SquadId SquadId { get; set; }
	/// <summary>In Warsaw.</summary>
	ushort TargetX { get; set; }
	/// <summary>In Warsaw.</summary>
	ushort TargetY { get; set; }
}
