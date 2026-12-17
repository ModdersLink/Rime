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

/// <summary>PhysicsConstraintData, in Havana, Venice, Warsaw.</summary>
public interface IPhysicsConstraintData : IGameObjectData
{
	float BreakThreshold { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IReferenceObjectData> ConstrainedObject { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool EnableContinuousSimulation { get; set; }
	bool IsBreakable { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Realm Realm { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool Stabilized { get; set; }
	LinearTransform Transform { get; set; }
}
