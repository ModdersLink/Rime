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

/// <summary>VisualInterpolationComponentData, in Havana.</summary>
public interface IVisualInterpolationComponentData : IGameComponentData
{
	/// <summary>In Havana.</summary>
	float MaxCollidableAngle { get; set; }
	/// <summary>In Havana.</summary>
	uint MaxEntitiesToCheck { get; set; }
}
