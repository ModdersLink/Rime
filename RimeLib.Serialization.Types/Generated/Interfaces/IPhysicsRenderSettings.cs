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

/// <summary>PhysicsRenderSettings, in Venice, Warsaw.</summary>
public interface IPhysicsRenderSettings : IDataContainer
{
	/// <summary>In Venice, Warsaw.</summary>
	bool CollisionSpawnDebug { get; set; }
	/// <summary>In Warsaw.</summary>
	bool RenderActions { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool RenderActiveConstraintCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool RenderBroadphaseHandles { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool RenderCenterOfMass { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool RenderCharacterCollision { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool RenderClient { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool RenderCollidesWithTerrain { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool RenderCollisionSpheres { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool RenderConstraintCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool RenderConstraints { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool RenderDestructionConnections { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool RenderDetail { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool RenderEffectWorld { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool RenderEntityStats { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool RenderGroup { get; set; }
	/// <summary>In Warsaw.</summary>
	bool RenderHeatMap { get; set; }
	/// <summary>In Warsaw.</summary>
	bool RenderHeatMapFromToi { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool RenderInertia { get; set; }
	/// <summary>In Warsaw.</summary>
	bool RenderInteractingShapeCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool RenderLinearVelocity { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool RenderMemoryUsed { get; set; }
	/// <summary>In Warsaw.</summary>
	bool RenderMidphaseCheckCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool RenderOnlyBoundingBoxes { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool RenderOnlyContactConstraints { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool RenderPartBoundingBoxes { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool RenderPhantoms { get; set; }
	/// <summary>In Warsaw.</summary>
	bool RenderQualityType { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool RenderRagdoll { get; set; }
	/// <summary>In Warsaw.</summary>
	bool RenderRigidBodyTransform { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool RenderServer { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool RenderSimulationIslands { get; set; }
	/// <summary>In Warsaw.</summary>
	bool RenderSleepStatus { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool RenderSolidGeometry { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int RenderSpecificPart { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool RenderStatic { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool RenderUngrouped { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool RenderWater { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool RenderWorldStats { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool ShowContactsInWorldStats { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool ShowFixedObjectsInWorldStats { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool ShowInactiveContactsInWorldStats { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool ShowPhantomsInWorldStats { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool UseShapeCache { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float ViewDistance { get; set; }
}
