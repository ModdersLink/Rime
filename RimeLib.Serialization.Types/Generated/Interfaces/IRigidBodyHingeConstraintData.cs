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

/// <summary>RigidBodyHingeConstraintData, in Venice.</summary>
public interface IRigidBodyHingeConstraintData : IRigidBodyConstraintData
{
	/// <summary>In Venice.</summary>
	float AngularFriction { get; set; }
	/// <summary>In Venice.</summary>
	bool HasLimits { get; set; }
	/// <summary>In Venice.</summary>
	float MaxAngle { get; set; }
	/// <summary>In Venice.</summary>
	float MinAngle { get; set; }
}
