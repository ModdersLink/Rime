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

/// <summary>MaterialContainerPair, in Venice.</summary>
public interface IMaterialContainerPair : IDataContainer
{
	/// <summary>In Venice.</summary>
	uint FlagsAndIndex { get; set; }
	/// <summary>In Venice.</summary>
	sbyte PhysicsMaterialIndex { get; set; }
	/// <summary>In Venice.</summary>
	sbyte PhysicsPropertyIndex { get; set; }
}
