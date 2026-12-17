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

/// <summary>OutputNodeData, in Havana, Venice, Warsaw.</summary>
public interface IOutputNodeData : IAudioGraphNodeData
{
	IAudioCurve AttenuationCurve { get; set; }
	IAudioGraphNodePort BypassHeadroom { get; set; }
	bool EnableHdr { get; set; }
	float Gain { get; set; }
	float HFDampingDistance { get; set; }
	float HFDampingObstruction { get; set; }
	float HFDampingOcclusion { get; set; }
	/// <summary>In Warsaw.</summary>
	float HFObstructionAmplitudeReduction { get; set; }
	IAudioGraphNodePort In { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort LowPassFreq { get; set; }
	ISoundGraphPluginRef LowPassPlugin { get; set; }
	CtrRef<ISoundBusData> MainSend { get; set; }
	/// <summary>In Havana.</summary>
	float MainSendGainDamping { get; set; }
	ISoundGraphPluginRef MainSendPlugin { get; set; }
	float MinDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IMixGroup> MixGroup { get; set; }
	string OutputName { get; set; }
	uint OutputNameHash { get; set; }
	/// <summary>In Havana.</summary>
	float ReverbSendGainDamping { get; set; }
	bool Solo { get; set; }
	OutputTransformSource TransformSource { get; set; }
	ISoundGraphPluginRef VuPlugin { get; set; }
}
