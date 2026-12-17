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

/// <summary>GinsuPlayerNodeData, in Havana.</summary>
public interface IGinsuPlayerNodeData : IAudioGraphNodeData
{
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Asset { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Gain { get; set; }
	/// <summary>In Havana.</summary>
	ISoundGraphPluginRef GainPlugin { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> GinsuAsset { get; set; }
	/// <summary>In Havana.</summary>
	ISoundGraphPluginRef GinsuPlugin { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort MaxRpm { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort MinRpm { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Output { get; set; }
	/// <summary>In Havana.</summary>
	ISoundGraphPluginRef PausePlugin { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Pitch { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> PitchSource { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Release { get; set; }
	/// <summary>In Havana.</summary>
	ISoundGraphPluginRef ResamplePlugin { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Rpm { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Shuffle { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort SlewTime { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Trigger { get; set; }
}
