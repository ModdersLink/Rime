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

/// <summary>ConditionGroup, in Havana, Venice, Warsaw.</summary>
public interface IConditionGroup : IAudioGraphNodePortGroup
{
	ConditionType Condition { get; set; }
	IAudioGraphNodePort True { get; set; }
	IAudioGraphNodePort X { get; set; }
	IAudioGraphNodePort Y { get; set; }
}
