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

/// <summary>DecisionConstantData, in Venice.</summary>
public interface IDecisionConstantData : IAsset
{
	/// <summary>In Venice.</summary>
	bool AllowEmergencyGoalInterrupt { get; set; }
	/// <summary>In Venice.</summary>
	bool AllowUninterruptibleBehaviours { get; set; }
	/// <summary>In Venice.</summary>
	float NewEnemyDecideMaxDistance { get; set; }
}
