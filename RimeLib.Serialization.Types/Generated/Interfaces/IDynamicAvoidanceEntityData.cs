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

/// <summary>DynamicAvoidanceEntityData, in Havana, Venice, Warsaw.</summary>
public interface IDynamicAvoidanceEntityData : IEntityData
{
	bool AffectedByRepellingForce { get; set; }
	IAntDynamicAvoidanceBinding AntBinding { get; set; }
	float CollisionRadius { get; set; }
	bool PredictedByOthers { get; set; }
	Realm Realm { get; set; }
	DynamicAvoidanceMode RepelOthers { get; set; }
	DynamicAvoidanceMode ReportPredictedCollision { get; set; }
}
