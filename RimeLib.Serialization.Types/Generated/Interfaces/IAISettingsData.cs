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

/// <summary>AISettingsData, in Venice.</summary>
public interface IAISettingsData : IAsset
{
	/// <summary>In Venice.</summary>
	CtrRef<ICoverConstantData> CoverConstants { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IDebugConstantData> DebugConstants { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IDecisionConstantData> DecisionConstants { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IBehaviourTemplateData> DefaultBehaviourTemplate { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IAIVehicleBehaviourData> DefaultVehicleType { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IPositionEvaluationConstantData> PositionEvaluationConstants { get; set; }
	/// <summary>In Venice.</summary>
	IReadinessLevels ReadinessLevels { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<ISoundEnvironmentConstantData> SoundEnvironmentConstants { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<ITimingConstantData> TimingConstants { get; set; }
}
