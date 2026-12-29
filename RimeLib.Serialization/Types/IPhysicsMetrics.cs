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
	/// PhysicsMetrics, declared in PVZGW3, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in PVZGW3, Roboto.<br/>
	/// </remarks>
	public interface IPhysicsMetrics
	{
		/// <remarks>
		/// Breakdown: 'PhysicsWorldBreakdown' in PVZGW3, Roboto.<br/>
		/// Flags: Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { CastQueryBenchmarks: { ImmediateCastQueryIndexNodesTraversed: 0, AsyncCastQueryIndexNodesTraversed: 0, AsyncCastQueryHeightfieldCellHits: 0, AsyncCastQueryHullShapesAccepted: 0, AsyncRayCastQueryZeroRadiusHullsAccepted: 0, ImmediateCastQueryShapesAccepted: 0, AsyncCastQueryShapesAccepted: 0, AsyncCastQueryHullShapeHits: 0, AsyncCastQueryHeightfieldCellsAccepted: 0, ImmediateCastQueryHullShapeHits: 0, AsyncCastQueryIndexResults: 0, ImmediateCastQueryHeightfieldCellsAccepted: 0, ImmediateCastQueryIndexResults: 0, ImmediateRayCastQueryZeroRadiusHullsAccepted: 0, ImmediateCastQueryHullShapesAccepted: 0, ImmediateCastQueryHeightfieldCellHits: 0, ImmediateCastQueryExecutionTime: 0.0 }, CollisionBenchmarks: { CollisionIndexNodePairsTraversed: 0, CollisionIndexResults: 0, CollisionShapePairsAccepted: 0, CollisionHullHullResults: 0, CollisionHullHullPairsAccepted: 0, CollisionHullHeightfieldCellPairsAccepted: 0, CollisionHullHeightfieldCellResults: 0 }, Shapes: { KeyframedShapeCount: 0, StaticShapeCount: 0, DynamicShapeCount: 0, CorrectableStaticShapeCount: 0, SleepingShapeCount: 0, CorrectableKeyframedShapeCount: 0, CorrectableDynamicShapeCount: 0 }, Bodies: { KeyframedBodyCount: 0, StaticBodyCount: 0, DynamicBodyCount: 0, CorrectableStaticBodyCount: 0, SleepingBodyCount: 0, CorrectableKeyframedBodyCount: 0, CorrectableDynamicBodyCount: 0 }, FixedShapes: { RawFixedShapeCount: 0, StaticFixedShapeCount: 0, DynamicFixedShapeCount: 0, KeyframedFixedShapeCount: 0, SleepingFixedShapeCount: 0, DisabledFixedShapeCount: 0 }, DeferredQueries: { DeferredVerticalRayQueryCount: 0, DeferredRayQueryCount: 0, DeferredSphereQueryCount: 0, DeferredCapsuleQueryCount: 0, DeferredHullQueryCount: 0 }, ImmediateQueries: { ImmediateRayQueryCount: 0, ImmediateSphereQueryCount: 0, ImmediateHullQueryCount: 0 }, Partitions: { DynamicPartitionCount: 0, RawFixedPartitionCount: 0, CompressedFixedPartitionCount: 0 }, PopulatedCollisionReportCount: 0, ShapePairsDropped: 0, ContactsDropped: 0 } in PVZGW3, { CastQueryBenchmarks: { AsyncCastQueryIndexNodesTraversed: 0, ImmediateCastQueryIndexNodesTraversed: 0, ImmediateCastQueryHullShapesAccepted: 0, ImmediateCastQueryHullShapeHits: 0, AsyncCastQueryHeightfieldCellsAccepted: 0, AsyncCastQueryHullShapeHits: 0, ImmediateCastQueryIndexResults: 0, AsyncCastQueryHullShapesAccepted: 0, ImmediateCastQueryHeightfieldCellHits: 0, AsyncCastQueryShapesAccepted: 0, ImmediateCastQueryShapesAccepted: 0, ImmediateCastQueryExecutionTime: 0.0, AsyncCastQueryHeightfieldCellHits: 0, ImmediateCastQueryHeightfieldCellsAccepted: 0, AsyncCastQueryIndexResults: 0 }, CollisionBenchmarks: { CollisionIndexNodePairsTraversed: 0, CollisionIndexResults: 0, CollisionHullHullPairsAccepted: 0, CollisionHullHullResults: 0, CollisionHullHeightfieldCellResults: 0, CollisionShapePairsAccepted: 0, CollisionHullHeightfieldCellPairsAccepted: 0 }, Shapes: { KeyframedShapeCount: 0, SleepingShapeCount: 0, CorrectableStaticShapeCount: 0, CorrectableDynamicShapeCount: 0, DynamicShapeCount: 0, CorrectableKeyframedShapeCount: 0, StaticShapeCount: 0 }, Bodies: { KeyframedBodyCount: 0, SleepingBodyCount: 0, CorrectableStaticBodyCount: 0, CorrectableDynamicBodyCount: 0, DynamicBodyCount: 0, CorrectableKeyframedBodyCount: 0, StaticBodyCount: 0 }, FixedShapes: { DynamicFixedShapeCount: 0, StaticFixedShapeCount: 0, DisabledFixedShapeCount: 0, KeyframedFixedShapeCount: 0, SleepingFixedShapeCount: 0, RawFixedShapeCount: 0 }, DeferredQueries: { DeferredSphereQueryCount: 0, DeferredHullQueryCount: 0, DeferredRayQueryCount: 0, DeferredCapsuleQueryCount: 0, DeferredVerticalRayQueryCount: 0 }, Partitions: { CompressedFixedPartitionCount: 0, RawFixedPartitionCount: 0, DynamicPartitionCount: 0 }, ImmediateQueries: { ImmediateHullQueryCount: 0, ImmediateSphereQueryCount: 0, ImmediateRayQueryCount: 0 }, PopulatedCollisionReportCount: 0 } in Roboto.<br/>
		/// </remarks>
		IPhysicsWorldBreakdown Breakdown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Capacity: 'FBPhysicsWorldSize' in PVZGW3, Roboto.<br/>
		/// Flags: Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { ShapePairCount: 5000, CastQueryCount: 1000, HalfEdgeCount: 1000000, CullingTableCount: 128, CastQueryResultCount: 1000, TemporaryDirectionalDriveCount: 750, FaceCount: 2560000, CollisionReportCount: 20000, ContactCount: 10000, ShapePairIndexCount: 10000, ShapePairBatchCount: 1000, TemporaryAngularJointCount: 750, ShapeCount: 10000, EntriesPerCullingTable: 512, FixedShapeCount: 200000, DirectionalDriveCount: 500, FixedPartitionCount: 80, VertexCount: 500000, HeightfieldCount: 16384, GeometryCount: 5000, BodyCount: 4000, LockedLinearJointCount: 500, AngularJointCount: 500, TemporaryLockedLinearJointCount: 750, ResultsPerImmediateQuery: 10, CullingGroupPairCount: 128 } in PVZGW3, { ShapePairIndexCount: 10000, CullingTableCount: 128, GeometryCount: 5000, AngularJointCount: 500, FixedShapeCount: 2000000, HalfEdgeCount: 10000000, CastQueryCount: 1000, CullingGroupPairCount: 128, LockedLinearJointCount: 500, FixedPartitionCount: 40, HeightfieldCount: 16384, TemporaryDirectionalDriveCount: 750, CastQueryResultCount: 1000, EntriesPerCullingTable: 256, CollisionReportCount: 20000, ShapePairBatchCount: 1000, TemporaryLockedLinearJointCount: 750, ShapePairCount: 5000, DirectionalDriveCount: 500, ShapeCount: 10000, TemporaryAngularJointCount: 750, VertexCount: 5000000, ContactCount: 10000, ResultsPerImmediateQuery: 10, BodyCount: 4000 } in Roboto.<br/>
		/// </remarks>
		IFBPhysicsWorldSize Capacity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Usage: 'FBPhysicsWorldSize' in PVZGW3, Roboto.<br/>
		/// Flags: Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { ShapePairCount: 5000, CastQueryCount: 1000, HalfEdgeCount: 1000000, CullingTableCount: 128, CastQueryResultCount: 1000, TemporaryDirectionalDriveCount: 750, FaceCount: 2560000, CollisionReportCount: 20000, ContactCount: 10000, ShapePairIndexCount: 10000, ShapePairBatchCount: 1000, TemporaryAngularJointCount: 750, ShapeCount: 10000, EntriesPerCullingTable: 512, FixedShapeCount: 200000, DirectionalDriveCount: 500, FixedPartitionCount: 80, VertexCount: 500000, HeightfieldCount: 16384, GeometryCount: 5000, BodyCount: 4000, LockedLinearJointCount: 500, AngularJointCount: 500, TemporaryLockedLinearJointCount: 750, ResultsPerImmediateQuery: 10, CullingGroupPairCount: 128 } in PVZGW3, { ShapePairIndexCount: 10000, CullingTableCount: 128, GeometryCount: 5000, AngularJointCount: 500, FixedShapeCount: 2000000, HalfEdgeCount: 10000000, CastQueryCount: 1000, CullingGroupPairCount: 128, LockedLinearJointCount: 500, FixedPartitionCount: 40, HeightfieldCount: 16384, TemporaryDirectionalDriveCount: 750, CastQueryResultCount: 1000, EntriesPerCullingTable: 256, CollisionReportCount: 20000, ShapePairBatchCount: 1000, TemporaryLockedLinearJointCount: 750, ShapePairCount: 5000, DirectionalDriveCount: 500, ShapeCount: 10000, TemporaryAngularJointCount: 750, VertexCount: 5000000, ContactCount: 10000, ResultsPerImmediateQuery: 10, BodyCount: 4000 } in Roboto.<br/>
		/// </remarks>
		IFBPhysicsWorldSize Usage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
