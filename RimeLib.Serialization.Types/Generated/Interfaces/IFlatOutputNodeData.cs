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

/// <summary>FlatOutputNodeData, in Havana, Venice, Warsaw.</summary>
public interface IFlatOutputNodeData : IOutputNodeData
{
	float Angle { get; set; }
	IAudioGraphNodePort CenterLevel { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsWorldAligned { get; set; }
	IAudioGraphNodePort LfeLevel { get; set; }
	ISoundGraphPluginRef PanPlugin { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAudioCurve ReverbAttenuationCurve { get; set; }
	float ReverbGain { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	OutputReverbMode ReverbMode { get; set; }
	CtrRef<ISoundBusData> ReverbSend { get; set; }
	ISoundGraphPluginRef ReverbSendPlugin { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float WorldAngle { get; set; }
}
