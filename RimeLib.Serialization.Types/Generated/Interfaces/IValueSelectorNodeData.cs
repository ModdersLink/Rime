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

/// <summary>ValueSelectorNodeData, in Havana, Venice, Warsaw.</summary>
public interface IValueSelectorNodeData : IAudioGraphNodeData
{
	float DefaultCaseValue { get; set; }
	RefArray<IValueSelectorEntry> Inputs { get; set; }
	IAudioGraphNodePort Out { get; set; }
	IAudioGraphNodePort Value { get; set; }
}
