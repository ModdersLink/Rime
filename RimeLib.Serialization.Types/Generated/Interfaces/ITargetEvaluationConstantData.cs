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

/// <summary>TargetEvaluationConstantData, in Venice.</summary>
public interface ITargetEvaluationConstantData : IAsset
{
	/// <summary>In Venice.</summary>
	float DefaultHumanTargetPreference { get; set; }
	/// <summary>In Venice.</summary>
	float MaxBattleStrength { get; set; }
	/// <summary>In Venice.</summary>
	float OtherSquadAttackerFactorUsage { get; set; }
	/// <summary>In Venice.</summary>
	float TargetFlipFactorUsage { get; set; }
}
