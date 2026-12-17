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

/// <summary>LimiterNodeData, in Havana, Venice, Warsaw.</summary>
public interface ILimiterNodeData : IAudioGraphNodeData
{
	LimiterChannelMode ChannelMode { get; set; }
	IAudioGraphNodePort In { get; set; }
	IAudioGraphNodePort Out { get; set; }
	ISoundGraphPluginRef Plugin { get; set; }
	IAudioGraphNodePort ReleaseTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAudioGraphNodePort Sidechain { get; set; }
	IAudioGraphNodePort Threshold { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAudioGraphNodePort UseSidechain { get; set; }
}
