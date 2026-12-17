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

/// <summary>AudioSystemAsset, in Havana, Venice, Warsaw.</summary>
public interface IAudioSystemAsset : IAsset
{
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<ISoundDataPolicy> DataPolicies { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IHdrSetting> DefaultHdrSetting { get; set; }
	CtrRef<IAudioLanguage> DefaultLanguage { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IStreamPoolPreset> DefaultStreamPoolPreset { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<ISoundWaveAsset> DefaultWave { get; set; }
	/// <summary>In Venice.</summary>
	float DopplerFactor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IHdrSetting> HdrSettings { get; set; }
	RefArray<IAudioLanguageSetting> LanguageSettings { get; set; }
	RefArray<IAudioLanguage> Languages { get; set; }
	CtrRef<ISoundMasterPatchAsset> MasterPatch { get; set; }
	CtrRef<IMixerSystemAsset> MixerSystem { get; set; }
	uint SampleRate { get; set; }
	RefArray<ISoundScopeSetupData> ScopeSetups { get; set; }
	RefArray<ISoundScopeStrategyData> ScopeStrategies { get; set; }
	RefArray<ISoundScopeData> Scopes { get; set; }
	/// <summary>In Venice.</summary>
	float SoundSpeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IStreamPoolPreset> StreamPoolPresets { get; set; }
	/// <summary>In Venice.</summary>
	RefArray<IStreamPoolAsset> StreamPools { get; set; }
	CtrRef<ISoundTestAsset> Tests { get; set; }
}
