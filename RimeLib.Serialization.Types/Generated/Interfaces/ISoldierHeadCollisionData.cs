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

/// <summary>SoldierHeadCollisionData, in Venice, Warsaw.</summary>
public interface ISoldierHeadCollisionData : IDataContainer
{
	/// <summary>In Venice, Warsaw.</summary>
	float HeadRadius { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	List<ISoldierHeadCollisionPoseData> PoseStates { get; set; }
}
