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
	/// FBPhysicsWorldData, declared in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
	/// </remarks>
	public interface IFBPhysicsWorldData :
		ISubWorldDataComponent
	{
		/// <remarks>
		/// Platforms: 'GamePlatform[]' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IList<GamePlatform> Platforms
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Gravity: 'Vec3' in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Contact, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 0.0, y: -9.8, z: 0.0 } in Beyond, Contact, Dingo, Excalibur, FC25, FC26, Incom, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus, { X: 0.0, Y: -9.8, Z: 0.0 } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 Gravity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Capacity: 'FBPhysicsWorldSize' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega, Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { ConvexHullCount: 250000, BreakableJointCount: 100, CullingGroupPairCount: 128, GeometryCount: 5000, AggregateShapeCount: 10000, BodyCount: 4000, LinearJointCount: 500, ShapeCount: 10000, TemporaryAngularJointCount: 752, DirectionalDriveCount: 500, OverlapQueryResultCount: 5000, ShapePairHullHullCount: 5000, OverlapQueryCount: 1000, ShapePairHullHeightfieldCount: 10000, ContactCount: 10000, EntriesPerCullingTable: 4096, ShapePairHullMeshFaceCount: 10000, CastQueryCount: 1000, HeightfieldCount: 16384, PersistentSpatialIndexCount: 100, ShapePairHullHeightfieldIndexCount: 10000, BodiesWithHistoryCount: 4000, ChangedRegionQueryResultCount: 1000, ShapePairHullHullIndexCount: 10000, AngularJointCount: 500, FixedPartitionCount: 40, OwnerCount: 20000, CastQueryResultCount: 10000, ShapePairHullMeshCount: 5000, ShapePairHullMeshFaceIndexCount: 10000, ResultsPerImmediateQuery: 10, TemporaryBreakableJointCount: 256, TemporaryDirectionalDriveCount: 752, FixedShapeCount: 200000, MeshCount: 5000, CullingTableCount: 128, ChangedRegionQueryCount: 1000, VirtualShapeCount: 100000, ShapePairBatchCount: 1000, TemporaryLinearJointCount: 752 } in Beyond, FC25, Kingston, Madden25, { ShapePairHullHeightfieldCount: 10000, EntriesPerCullingTable: 4096, FixedShapeCount: 200000, AngularJointCount: 500, CullingTableCount: 128, TemporaryBreakableJointCount: 256, HeightfieldCount: 16384, OverlapQueryResultCount: 5000, TemporaryLinearJointCount: 752, CastQueryResultCount: 10000, BreakableJointCount: 100, CastQueryCount: 1000, BodiesWithHistoryCount: 4000, BodyCount: 4000, GridChangeQueryCount: 10, ContactCount: 5000, ShapeCount: 10000, DirectionalDriveCount: 500, ShapePairHullHullIndexCount: 10000, SpatialMapPairCount: 512, ShapePairHullHeightfieldIndexCount: 10000, VirtualShapeCount: 100000, TemporaryDirectionalDriveCount: 752, TriggerSpatialMapPairCount: 512, GeometryCount: 5000, ShapePairHullHullCount: 5000, ShapePairHullMeshFaceIndexCount: 10000, ResultsPerImmediateQuery: 10, LinearJointCount: 500, AggregateShapeCount: 10000, OwnerCount: 20000, PersistentSpatialIndexCount: 100, CullingGroupPairCount: 128, FixedPartitionCount: 40, TemporaryContactCount: 10000, ShapePairHullMeshFaceCount: 10000, TemporaryAngularJointCount: 752, ShapePairHullMeshCount: 5000, HullAndMeshCount: 255000, OverlapQueryCount: 1000, MaterialCount: 1024 } in Dingo, { BodiesWithHistoryCount: 4000, TemporaryDirectionalDriveCount: 752, GeometryCount: 5000, TemporaryContactCount: 10000, ShapePairHullHullIndexCount: 10000, FixedPartitionCount: 40, ShapePairHullMeshFaceIndexCount: 10000, OverlapQueryResultCount: 5000, TemporaryLinearJointCount: 752, OverlapQueryCount: 1000, AngularJointCount: 500, ShapePairHullMeshFaceCount: 10000, ShapeCount: 10000, TriggerSpatialMapPairCount: 512, TemporaryBreakableJointCount: 256, ShapePairBatchCount: 0, CastQueryResultCount: 10000, ShapePairHullMeshCount: 5000, OwnerCount: 20000, HeightfieldCount: 16384, FixedShapeCount: 200000, CastQueryCount: 1000, DirectionalDriveCount: 500, LinearJointCount: 500, PersistentSpatialIndexCount: 100, CullingGroupPairCount: 128, CullingTableCount: 128, TemporaryAngularJointCount: 752, BodyCount: 4000, VirtualShapeCount: 100000, BreakableJointCount: 100, ShapePairHullHeightfieldIndexCount: 10000, MaterialCount: 1024, GridChangeQueryCount: 10, ContactCount: 5000, AggregateShapeCount: 10000, EntriesPerCullingTable: 4096, SpatialMapPairCount: 512, HullAndMeshCount: 255000, ShapePairHullHeightfieldCount: 10000, ShapePairHullHullCount: 5000, ResultsPerImmediateQuery: 10 } in Dingo_1.0.32.5, { ConvexHullCount: 2048, BreakableJointCount: 16, CullingGroupPairCount: 128, GeometryCount: 1024, AggregateShapeCount: 1024, BodyCount: 4096, LinearJointCount: 16, ShapeCount: 4096, TemporaryAngularJointCount: 16, DirectionalDriveCount: 64, OverlapQueryResultCount: 1024, ShapePairHullHullCount: 2048, OverlapQueryCount: 1, ShapePairHullHeightfieldCount: 2048, ContactCount: 2048, EntriesPerCullingTable: 1024, ShapePairHullMeshFaceCount: 2048, CastQueryCount: 1024, HeightfieldCount: 8192, PersistentSpatialIndexCount: 64, ShapePairHullHeightfieldIndexCount: 2048, BodiesWithHistoryCount: 0, ChangedRegionQueryResultCount: 0, ShapePairHullHullIndexCount: 2048, AngularJointCount: 16, FixedPartitionCount: 128, OwnerCount: 4096, CastQueryResultCount: 1024, ShapePairHullMeshCount: 2048, ShapePairHullMeshFaceIndexCount: 2048, ResultsPerImmediateQuery: 8, TemporaryBreakableJointCount: 16, TemporaryDirectionalDriveCount: 64, FixedShapeCount: 98304, MeshCount: 8192, CullingTableCount: 128, ChangedRegionQueryCount: 0, VirtualShapeCount: 0, ShapePairBatchCount: 512, TemporaryLinearJointCount: 16 } in Excalibur, { TemporaryContactCount: 10000, ShapeCount: 10000, CastQueryCount: 1000, AggregateShapeCount: 10000, PersistentSpatialIndexCount: 100, ShapePairHullHullCount: 5000, GeometryCount: 5000, ShapePairHullMeshCount: 5000, TemporaryDirectionalDriveCount: 752, TemporaryBreakableJointCount: 256, FixedShapeCount: 200000, TemporaryAngularJointCount: 752, EntriesPerCullingTable: 4096, BodyCount: 4000, TriggerSpatialMapPairCount: 512, ShapePairHullMeshFaceIndexCount: 10000, OverlapQueryResultCount: 5000, ResultsPerImmediateQuery: 10, HeightfieldCount: 16384, ShapePairBatchCount: 1000, ShapePairHullHeightfieldCount: 10000, ConvexHullCount: 250000, TemporaryLinearJointCount: 752, ContactCount: 5000, BodiesWithHistoryCount: 4000, ChangedRegionQueryResultCount: 1000, ShapePairHullHeightfieldIndexCount: 10000, AngularJointCount: 500, OverlapQueryCount: 1000, OwnerCount: 20000, CastQueryResultCount: 10000, ShapePairHullMeshFaceCount: 10000, SpatialMapPairCount: 512, ShapePairHullHullIndexCount: 10000, BreakableJointCount: 100, DirectionalDriveCount: 500, CullingGroupPairCount: 128, MeshCount: 5000, CullingTableCount: 128, ChangedRegionQueryCount: 1000, VirtualShapeCount: 100000, FixedPartitionCount: 40, LinearJointCount: 500 } in FC26, Madden26, { CastQueryCount: 1000, PersistentSpatialIndexCount: 100, TemporaryDirectionalDriveCount: 752, GridChangeQueryCount: 10, ShapePairHullMeshCount: 5000, TemporaryLinearJointCount: 752, LinearJointCount: 500, SpatialMapPairCount: 512, CullingTableCount: 128, ShapePairHullHullCount: 5000, ConvexHullCount: 250000, ShapePairHullMeshFaceIndexCount: 10000, MeshCount: 5000, BodiesWithHistoryCount: 4000, AggregateShapeCount: 10000, ShapePairHullHeightfieldCount: 10000, HeightfieldCount: 16384, EntriesPerCullingTable: 4096, AngularJointCount: 500, BodyCount: 4000, TemporaryAngularJointCount: 752, ResultsPerImmediateQuery: 10, OverlapQueryResultCount: 5000, OverlapQueryCount: 1000, OwnerCount: 20000, GeometryCount: 5000, ShapePairHullHeightfieldIndexCount: 10000, ShapePairHullHullIndexCount: 10000, ShapeCount: 10000, DirectionalDriveCount: 500, TemporaryContactCount: 10000, BreakableJointCount: 100, ShapePairBatchCount: 1000, TemporaryBreakableJointCount: 256, VirtualShapeCount: 100000, ChangedRegionQueryResultCount: 1000, FixedShapeCount: 200000, FixedPartitionCount: 40, CullingGroupPairCount: 128, CastQueryResultCount: 10000, TriggerSpatialMapPairCount: 512, ChangedRegionQueryCount: 1000, ShapePairHullMeshFaceCount: 10000, ContactCount: 5000 } in Glacier, { GeometryCount: 5000, OwnerCount: 20000, BodyCount: 4000, BodiesWithHistoryCount: 4000, HeightfieldCount: 16384, ConvexHullCount: 250000, ShapeCount: 10000, AggregateShapeCount: 10000, FaceCount: 2560000, FixedShapeCount: 200000, VirtualShapeCount: 100000, ShapePairHullHullCount: 5000, ShapePairHullMeshCount: 5000, ShapePairHullMeshFaceCount: 10000, ShapePairHullHeightfieldCount: 10000, ShapePairBatchCount: 1000, FixedPartitionCount: 40, ShapePairHullHullIndexCount: 10000, ShapePairHullMeshFaceIndexCount: 10000, ShapePairHullHeightfieldIndexCount: 10000, ContactCount: 10000, DirectionalDriveCount: 500, TemporaryDirectionalDriveCount: 752, LinearJointCount: 500, TemporaryLinearJointCount: 752, AngularJointCount: 500, BreakableJointCount: 100, TemporaryBreakableJointCount: 256, TemporaryAngularJointCount: 752, CastQueryCount: 1000, Win64CastQueryCount: 3000, CastQueryResultCount: 10000, Win64CastQueryResultCount: 36000, OverlapQueryCount: 1000, OverlapQueryResultCount: 5000, ChangedRegionQueryCount: 1000, ChangedRegionQueryResultCount: 1000, ResultsPerImmediateQuery: 10, CullingTableCount: 128, EntriesPerCullingTable: 4096, CullingGroupPairCount: 128, MeshCount: 5000, PersistentSpatialIndexCount: 100 } in Morrison, { ShapePairCount: 5000, CastQueryCount: 1000, HalfEdgeCount: 1000000, CullingTableCount: 128, CastQueryResultCount: 1000, TemporaryDirectionalDriveCount: 750, FaceCount: 2560000, CollisionReportCount: 20000, ContactCount: 10000, ShapePairIndexCount: 10000, ShapePairBatchCount: 1000, TemporaryAngularJointCount: 750, ShapeCount: 10000, EntriesPerCullingTable: 512, FixedShapeCount: 200000, DirectionalDriveCount: 500, FixedPartitionCount: 80, VertexCount: 500000, HeightfieldCount: 16384, GeometryCount: 5000, BodyCount: 4000, LockedLinearJointCount: 500, AngularJointCount: 500, TemporaryLockedLinearJointCount: 750, ResultsPerImmediateQuery: 10, CullingGroupPairCount: 128 } in PVZGW3, { ShapePairIndexCount: 10000, CullingTableCount: 128, GeometryCount: 5000, AngularJointCount: 500, FixedShapeCount: 2000000, HalfEdgeCount: 10000000, CastQueryCount: 1000, CullingGroupPairCount: 128, LockedLinearJointCount: 500, FixedPartitionCount: 40, HeightfieldCount: 16384, TemporaryDirectionalDriveCount: 750, CastQueryResultCount: 1000, EntriesPerCullingTable: 256, CollisionReportCount: 20000, ShapePairBatchCount: 1000, TemporaryLockedLinearJointCount: 750, ShapePairCount: 5000, DirectionalDriveCount: 500, ShapeCount: 10000, TemporaryAngularJointCount: 750, VertexCount: 5000000, ContactCount: 10000, ResultsPerImmediateQuery: 10, BodyCount: 4000 } in Roboto, { EntriesPerCullingTable: 4096, DirectionalDriveCount: 500, GeometryCount: 5000, HeightfieldCount: 16384, ConvexHullCount: 250000, TemporaryAngularJointCount: 750, ContactCount: 10000, CastQueryCount: 1000, OverlapQueryCount: 1000, CullingTableCount: 128, BodyCount: 4000, ShapePairHullHeightfieldCount: 10000, ChangedRegionQueryResultCount: 1000, TemporaryLinearJointCount: 750, ShapeCount: 10000, LinearJointCount: 500, OverlapQueryResultCount: 5000, CastQueryResultCount: 10000, OwnerCount: 20000, ShapePairHullHullIndexCount: 10000, ShapePairHullHullCount: 5000, ShapePairHullHeightfieldIndexCount: 10000, ShapePairBatchCount: 1000, MeshCount: 2000, TemporaryDirectionalDriveCount: 750, FixedShapeCount: 200000, CullingGroupPairCount: 128, ResultsPerImmediateQuery: 10, ChangedRegionQueryCount: 1000, VirtualShapeCount: 100000, FixedPartitionCount: 40, AngularJointCount: 500 } in Talladega.<br/>
		/// </remarks>
		IFBPhysicsWorldSize Capacity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'Realm' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 2 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxSolveIterations: 'UInt32' in Beyond, Contact, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 20 in Beyond, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus, 5 in Contact.<br/>
		/// </remarks>
		uint MaxSolveIterations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SleepVelocityThreshold: 'Float32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0.1 in Beyond, 0.2 in Dingo, Dingo_1.0.32.5, Glacier, 0.3 in Excalibur, FC25, FC26, Kingston, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		float SleepVelocityThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DynamicPartitionCount: 'UInt32' in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 6 in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		uint DynamicPartitionCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebrisMaxSolveIterations: 'UInt32' in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 5 in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		uint DebrisMaxSolveIterations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxHeightfieldSpacing: 'Float32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 1.5 in Beyond, Excalibur, Kingston, Morrison, -1.0 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		float MaxHeightfieldSpacing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxHeightfieldCellsCovered: 'Float32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 4.0 in Beyond, Excalibur, Kingston, Morrison, -1.0 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		float MaxHeightfieldCellsCovered
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxGJKIterations: 'UInt32' in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 15 in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		uint MaxGJKIterations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SleepMinFrames: 'UInt32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 30 in Beyond, 3 in Dingo, Dingo_1.0.32.5, Glacier, 7 in Excalibur, FC25, FC26, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		uint SleepMinFrames
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebrisPenetrationResolutionEnabled: 'Boolean' in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		bool DebrisPenetrationResolutionEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableKeyframedContacts: 'Boolean' in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		bool EnableKeyframedContacts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxBodyCount: 'UInt32' in Contact, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Walrus.<br/>
		/// Default: 4000 in Contact, Incom, Walrus.<br/>
		/// </remarks>
		uint MaxBodyCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxActiveBodyCount: 'UInt32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 2400 in Contact.<br/>
		/// </remarks>
		uint MaxActiveBodyCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxHeightfieldCount: 'UInt32' in Contact, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Walrus.<br/>
		/// Default: 4096 in Contact, 16384 in Incom, Walrus.<br/>
		/// </remarks>
		uint MaxHeightfieldCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxShapeCount: 'UInt32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 10000 in Contact.<br/>
		/// </remarks>
		uint MaxShapeCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxShapePairs: 'UInt32' in Contact, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Walrus.<br/>
		/// Default: 5000 in Contact, Incom, Walrus.<br/>
		/// </remarks>
		uint MaxShapePairs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShapePairIndexCount: 'UInt32' in Contact, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Walrus.<br/>
		/// Default: 10000 in Contact, Incom, Walrus.<br/>
		/// </remarks>
		uint ShapePairIndexCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxContactCount: 'UInt32' in Contact, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Walrus.<br/>
		/// Default: 10000 in Contact, Incom, Walrus.<br/>
		/// </remarks>
		uint MaxContactCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxRayQueryCount: 'UInt32' in Contact, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Walrus.<br/>
		/// Default: 1000 in Contact, Incom, Walrus.<br/>
		/// </remarks>
		uint MaxRayQueryCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxRayQueryResultCount: 'UInt32' in Contact, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Walrus.<br/>
		/// Default: 1000 in Contact, Incom, Walrus.<br/>
		/// </remarks>
		uint MaxRayQueryResultCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxDirectionalDriveCount: 'UInt32' in Contact, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Walrus.<br/>
		/// Default: 500 in Contact, Incom, Walrus.<br/>
		/// </remarks>
		uint MaxDirectionalDriveCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxTemporaryDirectionalDriveCount: 'UInt32' in Contact, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Walrus.<br/>
		/// Default: 750 in Contact, Incom, Walrus.<br/>
		/// </remarks>
		uint MaxTemporaryDirectionalDriveCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxLockedLinearJointCount: 'UInt32' in Contact, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Walrus.<br/>
		/// Default: 500 in Contact, Incom, Walrus.<br/>
		/// </remarks>
		uint MaxLockedLinearJointCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxTemporaryLockedLinearJointCount: 'UInt32' in Contact, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Walrus.<br/>
		/// Default: 750 in Contact, Incom, Walrus.<br/>
		/// </remarks>
		uint MaxTemporaryLockedLinearJointCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxAngularJointCount: 'UInt32' in Contact, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Walrus.<br/>
		/// Default: 500 in Contact, Incom, Walrus.<br/>
		/// </remarks>
		uint MaxAngularJointCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxTemporaryAngularJointCount: 'UInt32' in Contact, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Walrus.<br/>
		/// Default: 750 in Contact, Incom, Walrus.<br/>
		/// </remarks>
		uint MaxTemporaryAngularJointCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxVertexCount: 'UInt32' in Contact, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Walrus.<br/>
		/// Default: 100000 in Contact, 500000 in Incom, Walrus.<br/>
		/// </remarks>
		uint MaxVertexCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxEdgeCount: 'UInt32' in Contact, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Walrus.<br/>
		/// Default: 100000 in Contact, 1000000 in Incom, Walrus.<br/>
		/// </remarks>
		uint MaxEdgeCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxFixedPartitionCount: 'UInt32' in Contact, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Walrus.<br/>
		/// Default: 10 in Contact, 40 in Incom, Walrus.<br/>
		/// </remarks>
		uint MaxFixedPartitionCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxCollisionReportCount: 'UInt32' in Contact, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Walrus.<br/>
		/// Default: 1000 in Contact, 20000 in Incom, Walrus.<br/>
		/// </remarks>
		uint MaxCollisionReportCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxImmediateQueryCount: 'UInt32' in Contact, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Walrus.<br/>
		/// Default: 1000 in Contact, Incom, Walrus.<br/>
		/// </remarks>
		uint MaxImmediateQueryCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxResultsPerImmediateQuery: 'UInt32' in Contact, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Walrus.<br/>
		/// Default: 10 in Contact, Incom, Walrus.<br/>
		/// </remarks>
		uint MaxResultsPerImmediateQuery
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxCullingTables: 'UInt32' in Contact, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Walrus.<br/>
		/// Default: 128 in Contact, Incom, Walrus.<br/>
		/// </remarks>
		uint MaxCullingTables
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxCullingGroupPairs: 'UInt32' in Contact, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Walrus.<br/>
		/// Default: 128 in Contact, Incom, Walrus.<br/>
		/// </remarks>
		uint MaxCullingGroupPairs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxCullingTableSize: 'UInt32' in Contact, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Walrus.<br/>
		/// Default: 256 in Contact, Incom, Walrus.<br/>
		/// </remarks>
		uint MaxCullingTableSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxLinearSpeed: 'Float32' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: -1.0 in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		float MaxLinearSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SleepAccelerationThreshold: 'Float32' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 0.1 in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		float SleepAccelerationThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SleepMinTime: 'Float32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0.0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		float SleepMinTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxAngularSpeed: 'Float32' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: -1.0 in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		float MaxAngularSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x4be69b5f: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x4be69b5f
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x845688a7: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x845688a7
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x6a86e9a1: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x6a86e9a1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xdd604077: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0xdd604077
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideSleepMinFrames: 'Boolean' in Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, Glacier.<br/>
		/// Default: false in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		bool OverrideSleepMinFrames
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideSleepAccelerationThreshold: 'Boolean' in Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, Glacier.<br/>
		/// Default: false in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		bool OverrideSleepAccelerationThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideSleepVelocityThreshold: 'Boolean' in Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, Glacier.<br/>
		/// Default: false in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		bool OverrideSleepVelocityThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideSleepMinTime: 'Boolean' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: false in Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool OverrideSleepMinTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxNonFixedShapeCount: 'UInt32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 10000 in Incom, Walrus.<br/>
		/// </remarks>
		uint MaxNonFixedShapeCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxFixedShapeCount: 'UInt32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 200000 in Incom, Walrus.<br/>
		/// </remarks>
		uint MaxFixedShapeCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxShapePairBatches: 'UInt32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 1000 in Incom, Walrus.<br/>
		/// </remarks>
		uint MaxShapePairBatches
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
