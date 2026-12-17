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

/// <summary>Pan3DNodeData, in Havana.</summary>
public interface IPan3DNodeData : IAudioGraphNodeData
{
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Azimuth { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Delay { get; set; }
	/// <summary>In Havana.</summary>
	float FrontAngle { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort In { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort MainLevel { get; set; }
	/// <summary>In Havana.</summary>
	float MaxDelay { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Out { get; set; }
	/// <summary>In Havana.</summary>
	Pan3dOutputChannelCount OutputChannelCount { get; set; }
	/// <summary>In Havana.</summary>
	ISoundGraphPluginRef Plugin { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Radius { get; set; }
	/// <summary>In Havana.</summary>
	float RearAngle { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Reset { get; set; }
}
