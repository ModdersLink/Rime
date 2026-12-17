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

/// <summary>VegetationSystemSettings, in Venice, Warsaw.</summary>
public interface IVegetationSystemSettings : IDataContainer
{
	/// <summary>In Venice, Warsaw.</summary>
	bool BatchDrawEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DestructionEnabled { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DissolveEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawActiveInstanceBoxesEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawDamageDebugInfoEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawEffectDebugInfoEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawNodeIDs { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawNodeStiffness { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawNodes { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawNonSimulatedAsRigid { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawStatsEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Enable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool EnableJobs { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int ForceShadowLod { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint JobCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float JointTensionLimit { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int JointTensionLimitIndex { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool LocalInfluencesEnabled { get; set; }
	/// <summary>In Warsaw.</summary>
	uint MaxActiveBones { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float MaxActiveDistance { get; set; }
	/// <summary>In Warsaw.</summary>
	float MaxEffectDistance { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint MaxPreSimsPerJob { get; set; }
	/// <summary>In Warsaw.</summary>
	float MaxWiggleDistance { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ProceduralAnimationEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool ShadowMeshEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool SimulateServerSide { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint SimulationMemKbClient { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint SimulationMemKbServer { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool SubDestructionEnabled { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float TimeScale { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool UseShadowLodOffset { get; set; }
	/// <summary>In Warsaw.</summary>
	float WindMicroVariation { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float WindStrength { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float WindVariation { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float WindVariationRate { get; set; }
}
