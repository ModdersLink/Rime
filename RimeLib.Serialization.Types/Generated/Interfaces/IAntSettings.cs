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

/// <summary>AntSettings, in Venice, Warsaw.</summary>
public interface IAntSettings : IDataContainer
{
	/// <summary>In Venice, Warsaw.</summary>
	bool AllowVariableTickLength { get; set; }
	/// <summary>In Warsaw.</summary>
	int AutoCullPixelSize { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool BlockOnJobs { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float CheckGiantSoldiers { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool ClientEmulatesServer { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float DetailedCollisionSpeedLimit { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DisableAILodFeature { get; set; }
	/// <summary>In Venice.</summary>
	bool DisableAnimManagerSceneOps { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DisableModelAnimationCulling { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool EnableDebugLogFile { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool EnableJobs { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool EnablePA { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool EnablePackageCache { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool EnablePoseJobs { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float ForceLodDistance { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool ForcePoseUpdate { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool InterpolatePoses { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float LeanSignalClamp { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float LeanSignalScale { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int MaxAnimatablesPerPoseJob { get; set; }
	/// <summary>In Warsaw.</summary>
	float MaxInterpolationDistance { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int MaxInterpolationSlots { get; set; }
	/// <summary>In Warsaw.</summary>
	int MaxInterpolationTicks { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int MaxSingleBoneInterpolationSlots { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float ReducedInterpolationDistance { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool RunAsHighPriority { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float TrajectoryInterpolationDistance { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool UpdateEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool UpdateLoddingEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool UseCameraFov { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool UseHIK { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool UsePA { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool UseWeaponFov { get; set; }
}
