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

/// <summary>MixerNodeData, in Venice, Warsaw.</summary>
public interface IMixerNodeData : IAudioGraphNodeData
{
	/// <summary>In Venice, Warsaw.</summary>
	RefArray<IMixerEntry> Entries { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	IAudioGraphNodePort Out { get; set; }
}
