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

/// <summary>LevelData, in Havana, Venice, Warsaw.</summary>
public interface ILevelData : IWorldData
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IGameAISystem> AI2System { get; set; }
	CtrRef<IGameAISystem> AISystem { get; set; }
	string AerialHeightmapData { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IAnimatedSkeletonDatabase> AnimatedSkeletonDatabase { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IAntProjectAsset> AntProjectAsset { get; set; }
	/// <summary>In Venice.</summary>
	RefArray<IAntProjectAsset> AntProjectAssets { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<ILevelAudioObstructionAsset> AudioObstructionInfo { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<string> AutoLoadBundles { get; set; }
	RefArray<ICameraModeAsset> CameraModes { get; set; }
	RefArray<ICameraTransition> CameraTransitions { get; set; }
	float DefaultFOV { get; set; }
	/// <summary>In Venice.</summary>
	RefArray<IEmitterExclusionVolumeData> EmitterExclusionVolumes { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IEmitterSystemAsset> EmitterSystemAsset { get; set; }
	CtrRef<IEnlightenShaderDatabaseAsset> EnlightenShaderDatabase { get; set; }
	CtrRef<IFaceAnimationWaveMappings> FaceAnimationsWaveMappings { get; set; }
	bool FreeStreamingEnable { get; set; }
	string GameConfigurationName { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IAsset> HackForceBuild { get; set; }
	bool HugeBroadPhase { get; set; }
	float InfantryFOVMultiplier { get; set; }
	ILevelDescription LevelDescription { get; set; }
	CtrRef<ISubWorldReferenceObjectData> LevelReference { get; set; }
	/// <summary>In Venice.</summary>
	uint MaxEntityBusNetworkCount { get; set; }
	/// <summary>In Warsaw.</summary>
	float MaxFreeCameraHeight { get; set; }
	float MaxVehicleHeight { get; set; }
	/// <summary>In Venice.</summary>
	IPathfindingBlob PathfindingBlobInfo { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IPathfindingBlobAsset> PathfindingBlobs { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ILevelPreloadInfo PreloadInfo { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<ISoundStateSettingsAsset> SoundStates { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IStreamPoolPreset> StreamPoolPreset { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUnlockIdTable UnlockIdTable { get; set; }
	RefArray<IVoiceOverLogicAsset> VoiceOverLogic { get; set; }
	CtrRef<IVoiceOverSystemAsset> VoiceOverSystem { get; set; }
	float WorldSizeXZ { get; set; }
}
