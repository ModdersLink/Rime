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

/// <summary>TimeStretchNodeData, in Warsaw.</summary>
public interface ITimeStretchNodeData : IAudioGraphNodeData
{
	/// <summary>In Warsaw.</summary>
	TimeStretchEfficiency Efficiency { get; set; }
	/// <summary>In Warsaw.</summary>
	IAudioGraphNodePort In { get; set; }
	/// <summary>In Warsaw.</summary>
	TimeStretchMultiChannelMode MultiChannelMode { get; set; }
	/// <summary>In Warsaw.</summary>
	IAudioGraphNodePort Out { get; set; }
	/// <summary>In Warsaw.</summary>
	ISoundGraphPluginRef Plugin { get; set; }
	/// <summary>In Warsaw.</summary>
	IAudioGraphNodePort StretchRatio { get; set; }
	/// <summary>In Warsaw.</summary>
	float WindowSize { get; set; }
}
