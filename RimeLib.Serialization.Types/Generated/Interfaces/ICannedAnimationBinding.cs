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

/// <summary>CannedAnimationBinding, in Havana, Venice, Warsaw.</summary>
public interface ICannedAnimationBinding : IEbxSerializable
{
	IAntRef ActorIndex { get; set; }
	IAntRef AdvanceScenario { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef AlmostFinished { get; set; }
	IAntRef BlendValue { get; set; }
	IAntRef EnteredLoop { get; set; }
	IAntRef ExitCannedAnimation { get; set; }
	IAntRef ExternalTime { get; set; }
	IAntRef LevelIndex { get; set; }
	IAntRef PartIndex { get; set; }
	IAntRef ScenarioIndex { get; set; }
	IAntRef TriggerCannedAnimation { get; set; }
}
