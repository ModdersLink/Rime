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

/// <summary>TransformSnapToGroundEntityData, in Havana, Venice, Warsaw.</summary>
public interface ITransformSnapToGroundEntityData : IEntityData
{
	bool AlignWithGroundNormal { get; set; }
	float DistanceToGround { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IgnoreWater { get; set; }
	LinearTransform In { get; set; }
	float RayCastLength { get; set; }
	float RayCastUpOffset { get; set; }
	Realm Realm { get; set; }
}
