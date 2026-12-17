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

/// <summary>TabletCommanderLevolutionState, in Warsaw.</summary>
public interface ITabletCommanderLevolutionState : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	bool Activated { get; set; }
	/// <summary>In Warsaw.</summary>
	string LevolutionId { get; set; }
	/// <summary>In Warsaw.</summary>
	LevolutionType LevolutionType { get; set; }
	/// <summary>In Warsaw.</summary>
	ushort X { get; set; }
	/// <summary>In Warsaw.</summary>
	ushort Y { get; set; }
}
