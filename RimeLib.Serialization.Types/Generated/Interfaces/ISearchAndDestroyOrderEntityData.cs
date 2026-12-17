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

/// <summary>SearchAndDestroyOrderEntityData, in Venice.</summary>
public interface ISearchAndDestroyOrderEntityData : IBFOrderEntityData
{
	/// <summary>In Venice.</summary>
	bool Aggressive { get; set; }
	/// <summary>In Venice.</summary>
	float FindTargetTime { get; set; }
	/// <summary>In Venice.</summary>
	bool TargetAreaFollowsTarget { get; set; }
	/// <summary>In Venice.</summary>
	TargetPosKnowledgeType TargetPosKnowledge { get; set; }
}
