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

/// <summary>CannedScenarioEntityData, in Havana, Venice, Warsaw.</summary>
public interface ICannedScenarioEntityData : IEntityData
{
	bool AlwaysClearEntitySpaceWhenInScenario { get; set; }
	int AnimationEntitySpacePriority { get; set; }
	ICannedAnimationBinding CannedAnimBinding { get; set; }
}
