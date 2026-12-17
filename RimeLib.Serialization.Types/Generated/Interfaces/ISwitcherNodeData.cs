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

/// <summary>SwitcherNodeData, in Havana, Venice, Warsaw.</summary>
public interface ISwitcherNodeData : IAudioGraphNodeData
{
	float DefaultCaseValue { get; set; }
	RefArray<ISwitcherEntry> Outputs { get; set; }
	IAudioGraphNodePort Trigger { get; set; }
	IAudioGraphNodePort Value { get; set; }
}
