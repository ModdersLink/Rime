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

/// <summary>SoldierSuppressionComponentData, in Havana, Venice, Warsaw.</summary>
public interface ISoldierSuppressionComponentData : IComponentData
{
	bool CheckLineOfSight { get; set; }
	float FallOffDelay { get; set; }
	float FallOffMultiplier { get; set; }
	/// <summary>In Havana.</summary>
	float GasSuppressionDamageMultiplier { get; set; }
	/// <summary>In Havana.</summary>
	bool IgnoreGasSuppression { get; set; }
	ISuppressionReactionData ReactionToSuppression { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SuppressedEffectTimescale { get; set; }
	bool SuppressionAbortsHealthRegeneration { get; set; }
	float SuppressionBoostModifier { get; set; }
	float SuppressionDecay { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool SuppressionLevelWriteEnabled { get; set; }
	float SuppressionResistModifier { get; set; }
	float SuppressionSphereRadius { get; set; }
}
