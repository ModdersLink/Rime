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

/// <summary>VibratoNodeData, in Warsaw.</summary>
public interface IVibratoNodeData : IAudioGraphNodeData
{
	/// <summary>In Warsaw.</summary>
	IAudioGraphNodePort In { get; set; }
	/// <summary>In Warsaw.</summary>
	float MaxModulationDepth { get; set; }
	/// <summary>In Warsaw.</summary>
	IAudioGraphNodePort ModulationDepth { get; set; }
	/// <summary>In Warsaw.</summary>
	IAudioGraphNodePort ModulationFrequency { get; set; }
	/// <summary>In Warsaw.</summary>
	IAudioGraphNodePort Out { get; set; }
	/// <summary>In Warsaw.</summary>
	ISoundGraphPluginRef Plugin { get; set; }
}
