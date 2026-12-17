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

/// <summary>ConeOutputNodeData, in Havana, Venice, Warsaw.</summary>
public interface IConeOutputNodeData : IOutputNodeData
{
	/// <summary>In Havana, Warsaw.</summary>
	float BleedMaxDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float BleedMinDistance { get; set; }
	IAudioGraphNodePort CenterLevel { get; set; }
	Vec3 Direction { get; set; }
	float HFDampingAngle { get; set; }
	IAudioGraphNodePort InnerAngle { get; set; }
	IAudioGraphNodePort LfeLevel { get; set; }
	IAudioGraphNodePort OuterAngle { get; set; }
	float OutsideGain { get; set; }
	ISoundGraphPluginRef PanPlugin { get; set; }
	float PanSize { get; set; }
	IAudioGraphNodePort PositionX { get; set; }
	IAudioGraphNodePort PositionY { get; set; }
	IAudioGraphNodePort PositionZ { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAudioCurve ReverbAttenuationCurve { get; set; }
	float ReverbGain { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	OutputReverbMode ReverbMode { get; set; }
	CtrRef<ISoundBusData> ReverbSend { get; set; }
	ISoundGraphPluginRef ReverbSendPlugin { get; set; }
}
