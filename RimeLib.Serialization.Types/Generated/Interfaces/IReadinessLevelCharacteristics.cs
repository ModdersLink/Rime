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

/// <summary>ReadinessLevelCharacteristics, in Venice.</summary>
public interface IReadinessLevelCharacteristics : IEbxSerializable
{
	/// <summary>In Venice.</summary>
	float MaxReactionTime { get; set; }
	/// <summary>In Venice.</summary>
	float MinReactionTime { get; set; }
	/// <summary>In Venice.</summary>
	float ReductionTime { get; set; }
}
