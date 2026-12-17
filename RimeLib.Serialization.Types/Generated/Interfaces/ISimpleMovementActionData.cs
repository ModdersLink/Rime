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

/// <summary>SimpleMovementActionData, in Venice, Warsaw.</summary>
public interface ISimpleMovementActionData : ISimpleMovementActionBaseData
{
	/// <summary>In Venice, Warsaw.</summary>
	float Level { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Respawn { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int SpecialAnimationIndex { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Teleport { get; set; }
}
