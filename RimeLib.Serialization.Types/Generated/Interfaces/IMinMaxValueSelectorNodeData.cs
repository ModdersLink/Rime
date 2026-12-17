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

/// <summary>MinMaxValueSelectorNodeData, in Havana, Venice, Warsaw.</summary>
public interface IMinMaxValueSelectorNodeData : IAudioGraphNodeData
{
	RefArray<IMinMaxValueSelectorEntry> Inputs { get; set; }
	IAudioGraphNodePort MaxIndex { get; set; }
	IAudioGraphNodePort MaxValue { get; set; }
	IAudioGraphNodePort MinIndex { get; set; }
	IAudioGraphNodePort MinValue { get; set; }
}
