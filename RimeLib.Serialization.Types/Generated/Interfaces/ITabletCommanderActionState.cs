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

/// <summary>TabletCommanderActionState, in Warsaw.</summary>
public interface ITabletCommanderActionState : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	byte ActionState { get; set; }
	/// <summary>In Warsaw.</summary>
	byte ActionType { get; set; }
	/// <summary>In Warsaw.</summary>
	bool IsExcluded { get; set; }
	/// <summary>In Warsaw.</summary>
	float Radius { get; set; }
	/// <summary>In Warsaw.</summary>
	float StateDuration { get; set; }
	/// <summary>In Warsaw.</summary>
	ushort TargetX { get; set; }
	/// <summary>In Warsaw.</summary>
	ushort TargetY { get; set; }
	/// <summary>In Warsaw.</summary>
	TeamId TeamId { get; set; }
}
