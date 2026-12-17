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

/// <summary>SoundState, in Venice.</summary>
public interface ISoundState : IDataContainer
{
	/// <summary>In Venice.</summary>
	CtrRef<ISoundAsset> BypassSound { get; set; }
	/// <summary>In Venice.</summary>
	float Duration { get; set; }
	/// <summary>In Venice.</summary>
	float FadeInTime { get; set; }
	/// <summary>In Venice.</summary>
	float FadeOutTime { get; set; }
	/// <summary>In Venice.</summary>
	bool FadeSound { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IHdrSetting> HdrSetting { get; set; }
	/// <summary>In Venice.</summary>
	float LpCutoffFrequency { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IMixerAsset> Mixer { get; set; }
	/// <summary>In Venice.</summary>
	string Name { get; set; }
}
