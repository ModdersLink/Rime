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

/// <summary>EventSwitcherNodeData, in Havana, Venice, Warsaw.</summary>
public interface IEventSwitcherNodeData : IAudioGraphNodeData
{
	/// <summary>In Havana, Warsaw.</summary>
	float DefaultValue { get; set; }
	RefArray<IEventSwitcherEntry> Inputs { get; set; }
	IAudioGraphNodePort Value { get; set; }
}
