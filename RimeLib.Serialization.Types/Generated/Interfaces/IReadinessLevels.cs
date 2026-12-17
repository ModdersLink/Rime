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

/// <summary>ReadinessLevels, in Venice.</summary>
public interface IReadinessLevels : IEbxSerializable
{
	/// <summary>In Venice.</summary>
	IReadinessLevelCharacteristics Combat { get; set; }
	/// <summary>In Venice.</summary>
	IReadinessLevelCharacteristics Patrol { get; set; }
	/// <summary>In Venice.</summary>
	IReadinessLevelCharacteristics Ready { get; set; }
}
