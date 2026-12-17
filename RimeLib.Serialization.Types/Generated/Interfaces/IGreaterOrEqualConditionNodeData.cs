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

/// <summary>GreaterOrEqualConditionNodeData, in Havana.</summary>
public interface IGreaterOrEqualConditionNodeData : IAudioGraphNodeData
{
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort True { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort X { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Y { get; set; }
}
