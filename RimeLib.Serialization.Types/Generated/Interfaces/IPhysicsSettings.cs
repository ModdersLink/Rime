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

/// <summary>PhysicsSettings, in Venice, Warsaw.</summary>
public interface IPhysicsSettings : IDataContainer
{
	/// <summary>In Warsaw.</summary>
	uint ClientClothWorldThreadCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint ClientEffectWorldThreadCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint ClientWorldThreadCount { get; set; }
	/// <summary>In Warsaw.</summary>
	uint ClientWorldWorkerThreadCount { get; set; }
	/// <summary>In Warsaw.</summary>
	uint ClothJobCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint CollideJobCount { get; set; }
	/// <summary>In Warsaw.</summary>
	uint EffectWorldWorkerThreadCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Enable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool EnableAIRigidBody { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool EnableASyncWheelRaycasts { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool EnableClientWheelRaycasts { get; set; }
	/// <summary>In Warsaw.</summary>
	bool EnableClothInterpolationJobs { get; set; }
	/// <summary>In Warsaw.</summary>
	bool EnableClothUpdateJob { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool EnableFollowWheelRaycasts { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool EnableJobs { get; set; }
	/// <summary>In Warsaw.</summary>
	bool EnablePlayerVSAICollisions { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool ForceSingleStepCharacterInSP { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool ForestEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint IntegrateJobCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool RemoveFromWorldOnCollisionOverflow { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool RemoveRagdollWhenWoken { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint ServerWorldThreadCount { get; set; }
	/// <summary>In Warsaw.</summary>
	uint ServerWorldWorkerThreadCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool SingleStepCharacter { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool SuppressDebrisSpawnUntilReady { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool UseDelayedWakeUpClient { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool UseDelayedWakeUpServer { get; set; }
	/// <summary>In Warsaw.</summary>
	float WindManagerAwakeningRadius { get; set; }
}
