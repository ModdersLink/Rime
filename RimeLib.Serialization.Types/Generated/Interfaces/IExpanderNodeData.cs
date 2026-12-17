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

/// <summary>ExpanderNodeData, in Venice, Warsaw.</summary>
public interface IExpanderNodeData : IAudioGraphNodeData
{
	/// <summary>In Venice, Warsaw.</summary>
	IAudioGraphNodePort AttackTime { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	ExpanderChannelMode ChannelMode { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	IAudioGraphNodePort In { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	IAudioGraphNodePort Out { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	ISoundGraphPluginRef Plugin { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	IAudioGraphNodePort Ratio { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	IAudioGraphNodePort ReleaseTime { get; set; }
	/// <summary>In Warsaw.</summary>
	IAudioGraphNodePort Sidechain { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	IAudioGraphNodePort Threshold { get; set; }
	/// <summary>In Warsaw.</summary>
	IAudioGraphNodePort UseSidechain { get; set; }
}
