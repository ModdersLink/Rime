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

/// <summary>SubsystemTimingConfigData, in Venice.</summary>
public interface ISubsystemTimingConfigData : IEbxSerializable
{
	/// <summary>In Venice.</summary>
	float BehaviourExecution { get; set; }
	/// <summary>In Venice.</summary>
	float BehaviourSelection { get; set; }
	/// <summary>In Venice.</summary>
	float Evaluation { get; set; }
	/// <summary>In Venice.</summary>
	float GoalUpdates { get; set; }
	/// <summary>In Venice.</summary>
	float IntentUpdates { get; set; }
	/// <summary>In Venice.</summary>
	float Sensing { get; set; }
}
