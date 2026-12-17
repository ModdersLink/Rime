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

/// <summary>AIDifficultyData, in Venice, Warsaw.</summary>
public interface IAIDifficultyData : IGameAIDifficultyData
{
	/// <summary>In Venice.</summary>
	float AccuracyIncreaseTimeModifier { get; set; }
	/// <summary>In Venice.</summary>
	float FinalAccuracyModifierCrouching { get; set; }
	/// <summary>In Venice.</summary>
	float FinalAccuracyModifierStanding { get; set; }
	/// <summary>In Venice.</summary>
	string Name { get; set; }
	/// <summary>In Venice.</summary>
	float ReadinessReactionTimeMultiplier { get; set; }
	/// <summary>In Venice.</summary>
	float StartAccuracyModifierCrouching { get; set; }
	/// <summary>In Venice.</summary>
	float StartAccuracyModifierStanding { get; set; }
}
