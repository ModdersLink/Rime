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

/// <summary>CinematicInstance, in Havana.</summary>
public interface ICinematicInstance : IDataContainerPolicyAsset
{
	/// <summary>In Havana.</summary>
	CMAudioBufferOption BufferOption { get; set; }
	/// <summary>In Havana.</summary>
	bool DestroyDynamicObjects { get; set; }
	/// <summary>In Havana.</summary>
	bool DisableAI { get; set; }
	/// <summary>In Havana.</summary>
	bool ForceDisableAnimationInterpolation { get; set; }
	/// <summary>In Havana.</summary>
	ECMPose ForcePose { get; set; }
	/// <summary>In Havana.</summary>
	bool IgnorePrepTimeout { get; set; }
	/// <summary>In Havana.</summary>
	bool IsChaining { get; set; }
	/// <summary>In Havana.</summary>
	bool IsMovie { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> MasterSoundAsset { get; set; }
	/// <summary>In Havana.</summary>
	uint MasterTimeHash { get; set; }
	/// <summary>In Havana.</summary>
	int MixerActivateFrame { get; set; }
	/// <summary>In Havana.</summary>
	int MixerDeactivateFrame { get; set; }
	/// <summary>In Havana.</summary>
	RefArray<IDataContainer> Mixers { get; set; }
	/// <summary>In Havana.</summary>
	bool MotionBlurOff { get; set; }
	/// <summary>In Havana.</summary>
	float OnFadeOutTime { get; set; }
	/// <summary>In Havana.</summary>
	float PrepFadeTime { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> Settings { get; set; }
	/// <summary>In Havana.</summary>
	RefArray<IDataContainer> SoundAssets { get; set; }
	/// <summary>In Havana.</summary>
	bool UnspawnTeam { get; set; }
	/// <summary>In Havana.</summary>
	TeamId UnspawnTeamId { get; set; }
	/// <summary>In Havana.</summary>
	bool VisualFrameInterpolationOff { get; set; }
	/// <summary>In Havana.</summary>
	bool ZeroTemporalLoddingDeltaTimes { get; set; }
}
