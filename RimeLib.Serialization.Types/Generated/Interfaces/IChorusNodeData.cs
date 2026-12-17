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

/// <summary>ChorusNodeData, in Havana, Warsaw.</summary>
public interface IChorusNodeData : IAudioGraphNodeData
{
	/// <summary>In Havana, Warsaw.</summary>
	IAudioGraphNodePort DelayTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAudioGraphNodePort In { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MaxDelay { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MaxModulationDepth { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAudioGraphNodePort ModulationDepth { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAudioGraphNodePort ModulationFrequency { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAudioGraphNodePort Out { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ISoundGraphPluginRef Plugin { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAudioGraphNodePort TapCount { get; set; }
}
