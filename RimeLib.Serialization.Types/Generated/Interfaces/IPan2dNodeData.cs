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

/// <summary>Pan2dNodeData, in Havana, Warsaw.</summary>
public interface IPan2dNodeData : IAudioGraphNodeData
{
	/// <summary>In Havana, Warsaw.</summary>
	IAudioGraphNodePort CenterAmplitude { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAudioGraphNodePort In { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAudioGraphNodePort LfeAmplitude { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAudioGraphNodePort MainAmplitude { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAudioGraphNodePort Out { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Pan2dOutputChannelCount OutputChannelCount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAudioGraphNodePort PanAngle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAudioGraphNodePort PanDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAudioGraphNodePort PanSize { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAudioGraphNodePort PanTwist { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ISoundGraphPluginRef Plugin { get; set; }
}
