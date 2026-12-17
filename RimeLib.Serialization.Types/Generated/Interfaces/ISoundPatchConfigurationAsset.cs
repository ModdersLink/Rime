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

/// <summary>SoundPatchConfigurationAsset, in Havana, Venice, Warsaw.</summary>
public interface ISoundPatchConfigurationAsset : ISoundAsset
{
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> DebugData { get; set; }
	/// <summary>In Havana.</summary>
	bool DoNotExpel { get; set; }
	/// <summary>In Warsaw.</summary>
	bool EnableObstructionOverrides { get; set; }
	/// <summary>In Venice.</summary>
	RefArray<ISoundPatchConfigurationEntry> Entries { get; set; }
	float Loudness { get; set; }
	/// <summary>In Warsaw.</summary>
	float MaxObstructionValue { get; set; }
	/// <summary>In Warsaw.</summary>
	float MinObstructionValue { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IMixerAsset> Mixer { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IAudioGraphNodeConfigData> NodeConfigs { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IAudioGraphParameterConfigData> ParameterConfigs { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Radius { get; set; }
	/// <summary>In Warsaw.</summary>
	float RadiusFalloffScalar { get; set; }
	CtrRef<ISoundPatchAsset> Sound { get; set; }
}
