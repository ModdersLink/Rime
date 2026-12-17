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

/// <summary>DialogSamplerNodeData, in Havana, Venice, Warsaw.</summary>
public interface IDialogSamplerNodeData : IAudioGraphNodeData
{
	IAudioGraphNodePort Amplitude { get; set; }
	IAudioGraphNodePort Continue { get; set; }
	IAudioGraphNodePort Finished { get; set; }
	ISoundGraphPluginRef GainPlugin { get; set; }
	IAudioGraphNodePort Output { get; set; }
	ISoundGraphPluginRef PausePlugin { get; set; }
	IAudioGraphNodePort Pitch { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IOutputNodeData> PitchSource { get; set; }
	ISoundGraphPluginRef ResamplePlugin { get; set; }
	ISoundGraphPluginRef SndPlayerPlugin { get; set; }
	float TailLength { get; set; }
	IAudioGraphNodePort Triggered { get; set; }
}
