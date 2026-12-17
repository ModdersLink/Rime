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

/// <summary>PhysicsHingeConstraintData, in Havana, Venice, Warsaw.</summary>
public interface IPhysicsHingeConstraintData : IPhysicsConstraintData
{
	float AngularFriction { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float AngularStiffness { get; set; }
	bool HasLimits { get; set; }
	float MaxAngle { get; set; }
	float MinAngle { get; set; }
}
