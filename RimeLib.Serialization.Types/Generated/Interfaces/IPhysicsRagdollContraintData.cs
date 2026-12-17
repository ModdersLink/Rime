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

/// <summary>PhysicsRagdollContraintData, in Warsaw.</summary>
public interface IPhysicsRagdollContraintData : IPhysicsConstraintData, IEntityData, IDataBusPeer
{
	/// <summary>In Warsaw.</summary>
	float AngularFriction { get; set; }
	/// <summary>In Warsaw.</summary>
	float AngularStiffness { get; set; }
	/// <summary>In Warsaw.</summary>
	float ConeAngularLimit { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Warsaw.</summary>
	bool HasLimits { get; set; }
	/// <summary>In Warsaw.</summary>
	float PlaneMaxAngularLimit { get; set; }
	/// <summary>In Warsaw.</summary>
	float PlaneMinAngularLimit { get; set; }
	/// <summary>In Warsaw.</summary>
	float TwistMaxAngularLimit { get; set; }
	/// <summary>In Warsaw.</summary>
	float TwistMinAngularLimit { get; set; }
}
