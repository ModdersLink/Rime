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

/// <summary>AudioSettings, in Venice, Warsaw.</summary>
public interface IAudioSettings : IDataContainer
{
	/// <summary>In Venice, Warsaw.</summary>
	float AudioCoreCpuLoadLimit { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float AudioCoreCpuLoadRecovery { get; set; }
	/// <summary>In Warsaw.</summary>
	uint AudioCoreMaxChannelCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int AudioCoreMaxMixJobThreadCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int AudioCoreMinProcStageVoicesToGoWide { get; set; }
	/// <summary>In Warsaw.</summary>
	float AudioCoreMiniumMixAhead { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int AudioCoreMixJobThreadCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool AudioCoreMultipleMixJobsEnabled { get; set; }
	/// <summary>In Warsaw.</summary>
	bool AudioCoreSystemJobsEnabled { get; set; }
	/// <summary>In Warsaw.</summary>
	float AudioCoreTargetMixAhead { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int AudioCoreThread { get; set; }
	/// <summary>In Warsaw.</summary>
	bool AudioCoreWatchDogThreadEnabled { get; set; }
	/// <summary>In Warsaw.</summary>
	float DacAmplitude { get; set; }
	/// <summary>In Warsaw.</summary>
	uint DacDelay { get; set; }
	/// <summary>In Warsaw.</summary>
	uint DataManagerCacheRsxSize { get; set; }
	/// <summary>In Warsaw.</summary>
	uint DataManagerCacheSize { get; set; }
	/// <summary>In Warsaw.</summary>
	uint DataManagerMaxReadActiveCount { get; set; }
	/// <summary>In Warsaw.</summary>
	uint DataManagerMaxReadIssueCount { get; set; }
	/// <summary>In Warsaw.</summary>
	uint DataManagerMaxTrimSize { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint DelayLineAllocSize { get; set; }
	/// <summary>In Warsaw.</summary>
	float HdrEnableSuspensionThreshold { get; set; }
	/// <summary>In Warsaw.</summary>
	float HdrSuspensionThreshold { get; set; }
	/// <summary>In Warsaw.</summary>
	float HdrZombieThreshold { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint MaxAudibleSoundCount { get; set; }
	/// <summary>In Warsaw.</summary>
	float MusicRequestBufferTime { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint ReverbAllocSize { get; set; }
	/// <summary>In Warsaw.</summary>
	float SoundDopplerFactor { get; set; }
	/// <summary>In Warsaw.</summary>
	float SoundDopplerSmoothFactor { get; set; }
	/// <summary>In Warsaw.</summary>
	float SoundSpeed { get; set; }
	/// <summary>In Venice.</summary>
	uint WaveCacheHeadroom { get; set; }
	/// <summary>In Venice.</summary>
	uint WaveCacheMaxReadActiveCount { get; set; }
	/// <summary>In Venice.</summary>
	uint WaveCacheMaxReadIssueCount { get; set; }
	/// <summary>In Venice.</summary>
	float WaveCachePruneTimeLimit { get; set; }
	/// <summary>In Venice.</summary>
	float WaveCacheRsxPruneTimeLimit { get; set; }
	/// <summary>In Venice.</summary>
	uint WaveCacheRsxSize { get; set; }
	/// <summary>In Venice.</summary>
	uint WaveCacheSize { get; set; }
}
