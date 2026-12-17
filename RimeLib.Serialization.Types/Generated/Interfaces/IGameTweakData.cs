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

/// <summary>GameTweakData, in Havana, Warsaw.</summary>
public interface IGameTweakData : IGameAIDifficultyData
{
	/// <summary>In Havana, Warsaw.</summary>
	IGameTweakAIDamage AIDamage { get; set; }
	/// <summary>In Havana.</summary>
	IBFAISoundDefaults AISoundDefaults { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IGameTweakAITargeting AITargeting { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IGameTweakBlindedBehavior Blinded { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IGameTweakBucketDamage BucketDamage { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IGameTweakCommon Common { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IGameTweakPanicBehavior Panic { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IGameTweakSniper Sniper { get; set; }
	/// <summary>In Havana.</summary>
	IGameTweakTensionTime TensionTimeSettings { get; set; }
}
