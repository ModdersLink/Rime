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

/// <summary>EventSequenceGateEntry, in Havana.</summary>
public interface IEventSequenceGateEntry : IAudioGraphNodePortGroup
{
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort OnOpen { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Open { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Trigger { get; set; }
}
