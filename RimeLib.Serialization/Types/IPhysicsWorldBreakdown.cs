///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// PhysicsWorldBreakdown, declared in PVZGW3, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in PVZGW3, Roboto.<br/>
	/// </remarks>
	public interface IPhysicsWorldBreakdown
	{
		/// <remarks>
		/// CastQueryBenchmarks: 'PhysicsCastQueryBenchmarks' in PVZGW3, Roboto.<br/>
		/// Flags: Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { ImmediateCastQueryIndexNodesTraversed: 0, AsyncCastQueryIndexNodesTraversed: 0, AsyncCastQueryHeightfieldCellHits: 0, AsyncCastQueryHullShapesAccepted: 0, AsyncRayCastQueryZeroRadiusHullsAccepted: 0, ImmediateCastQueryShapesAccepted: 0, AsyncCastQueryShapesAccepted: 0, AsyncCastQueryHullShapeHits: 0, AsyncCastQueryHeightfieldCellsAccepted: 0, ImmediateCastQueryHullShapeHits: 0, AsyncCastQueryIndexResults: 0, ImmediateCastQueryHeightfieldCellsAccepted: 0, ImmediateCastQueryIndexResults: 0, ImmediateRayCastQueryZeroRadiusHullsAccepted: 0, ImmediateCastQueryHullShapesAccepted: 0, ImmediateCastQueryHeightfieldCellHits: 0, ImmediateCastQueryExecutionTime: 0.0 } in PVZGW3, { AsyncCastQueryIndexNodesTraversed: 0, ImmediateCastQueryIndexNodesTraversed: 0, ImmediateCastQueryHullShapesAccepted: 0, ImmediateCastQueryHullShapeHits: 0, AsyncCastQueryHeightfieldCellsAccepted: 0, AsyncCastQueryHullShapeHits: 0, ImmediateCastQueryIndexResults: 0, AsyncCastQueryHullShapesAccepted: 0, ImmediateCastQueryHeightfieldCellHits: 0, AsyncCastQueryShapesAccepted: 0, ImmediateCastQueryShapesAccepted: 0, ImmediateCastQueryExecutionTime: 0.0, AsyncCastQueryHeightfieldCellHits: 0, ImmediateCastQueryHeightfieldCellsAccepted: 0, AsyncCastQueryIndexResults: 0 } in Roboto.<br/>
		/// </remarks>
		IPhysicsCastQueryBenchmarks CastQueryBenchmarks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollisionBenchmarks: 'PhysicsCollisionBenchmarks' in PVZGW3, Roboto.<br/>
		/// Flags: Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { CollisionIndexNodePairsTraversed: 0, CollisionIndexResults: 0, CollisionShapePairsAccepted: 0, CollisionHullHullResults: 0, CollisionHullHullPairsAccepted: 0, CollisionHullHeightfieldCellPairsAccepted: 0, CollisionHullHeightfieldCellResults: 0 } in PVZGW3, { CollisionIndexNodePairsTraversed: 0, CollisionIndexResults: 0, CollisionHullHullPairsAccepted: 0, CollisionHullHullResults: 0, CollisionHullHeightfieldCellResults: 0, CollisionShapePairsAccepted: 0, CollisionHullHeightfieldCellPairsAccepted: 0 } in Roboto.<br/>
		/// </remarks>
		IPhysicsCollisionBenchmarks CollisionBenchmarks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Shapes: 'PhysicsShapesByType' in PVZGW3, Roboto.<br/>
		/// Flags: Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { KeyframedShapeCount: 0, StaticShapeCount: 0, DynamicShapeCount: 0, CorrectableStaticShapeCount: 0, SleepingShapeCount: 0, CorrectableKeyframedShapeCount: 0, CorrectableDynamicShapeCount: 0 } in PVZGW3, { KeyframedShapeCount: 0, SleepingShapeCount: 0, CorrectableStaticShapeCount: 0, CorrectableDynamicShapeCount: 0, DynamicShapeCount: 0, CorrectableKeyframedShapeCount: 0, StaticShapeCount: 0 } in Roboto.<br/>
		/// </remarks>
		IPhysicsShapesByType Shapes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Bodies: 'PhysicsBodiesByType' in PVZGW3, Roboto.<br/>
		/// Flags: Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { KeyframedBodyCount: 0, StaticBodyCount: 0, DynamicBodyCount: 0, CorrectableStaticBodyCount: 0, SleepingBodyCount: 0, CorrectableKeyframedBodyCount: 0, CorrectableDynamicBodyCount: 0 } in PVZGW3, { KeyframedBodyCount: 0, SleepingBodyCount: 0, CorrectableStaticBodyCount: 0, CorrectableDynamicBodyCount: 0, DynamicBodyCount: 0, CorrectableKeyframedBodyCount: 0, StaticBodyCount: 0 } in Roboto.<br/>
		/// </remarks>
		IPhysicsBodiesByType Bodies
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FixedShapes: 'PhysicsFixedShapesByType' in PVZGW3, Roboto.<br/>
		/// Flags: Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { RawFixedShapeCount: 0, StaticFixedShapeCount: 0, DynamicFixedShapeCount: 0, KeyframedFixedShapeCount: 0, SleepingFixedShapeCount: 0, DisabledFixedShapeCount: 0 } in PVZGW3, { DynamicFixedShapeCount: 0, StaticFixedShapeCount: 0, DisabledFixedShapeCount: 0, KeyframedFixedShapeCount: 0, SleepingFixedShapeCount: 0, RawFixedShapeCount: 0 } in Roboto.<br/>
		/// </remarks>
		IPhysicsFixedShapesByType FixedShapes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeferredQueries: 'PhysicsDeferredQueriesByType' in PVZGW3, Roboto.<br/>
		/// Flags: Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { DeferredVerticalRayQueryCount: 0, DeferredRayQueryCount: 0, DeferredSphereQueryCount: 0, DeferredCapsuleQueryCount: 0, DeferredHullQueryCount: 0 } in PVZGW3, { DeferredSphereQueryCount: 0, DeferredHullQueryCount: 0, DeferredRayQueryCount: 0, DeferredCapsuleQueryCount: 0, DeferredVerticalRayQueryCount: 0 } in Roboto.<br/>
		/// </remarks>
		IPhysicsDeferredQueriesByType DeferredQueries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImmediateQueries: 'PhysicsImmediateQueriesByType' in PVZGW3, Roboto.<br/>
		/// Flags: Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { ImmediateRayQueryCount: 0, ImmediateSphereQueryCount: 0, ImmediateHullQueryCount: 0 } in PVZGW3, { ImmediateHullQueryCount: 0, ImmediateSphereQueryCount: 0, ImmediateRayQueryCount: 0 } in Roboto.<br/>
		/// </remarks>
		IPhysicsImmediateQueriesByType ImmediateQueries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Partitions: 'PhysicsPartitionsByType' in PVZGW3, Roboto.<br/>
		/// Flags: Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { DynamicPartitionCount: 0, RawFixedPartitionCount: 0, CompressedFixedPartitionCount: 0 } in PVZGW3, { CompressedFixedPartitionCount: 0, RawFixedPartitionCount: 0, DynamicPartitionCount: 0 } in Roboto.<br/>
		/// </remarks>
		IPhysicsPartitionsByType Partitions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PopulatedCollisionReportCount: 'UInt32' in PVZGW3, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3, Roboto.<br/>
		/// Default: 0 in PVZGW3, Roboto.<br/>
		/// </remarks>
		uint PopulatedCollisionReportCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShapePairsDropped: 'UInt32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0 in PVZGW3.<br/>
		/// </remarks>
		uint ShapePairsDropped
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContactsDropped: 'UInt32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0 in PVZGW3.<br/>
		/// </remarks>
		uint ContactsDropped
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
