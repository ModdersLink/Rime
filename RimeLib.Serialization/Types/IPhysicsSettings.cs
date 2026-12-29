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
	/// PhysicsSettings, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IPhysicsSettings :
		ISystemSettings,
		IDataContainer
	{
		/// <summary>
		/// The type of PhysicsSettings.ContactType, which differs between games.
		/// </summary>
		/// <remarks>
		/// PhysicsContactType: 'PhysicsContactType' from Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// uint: 'UInt32' from PVZGW3, Roboto.<br/>
		/// </remarks>
		public union ContactTypeUnion(PhysicsContactType, uint);

		/// <remarks>
		/// DefaultClientWorldCapacity: 'FBPhysicsWorldSize' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega, Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { ConvexHullCount: 250000, BreakableJointCount: 100, CullingGroupPairCount: 128, GeometryCount: 5000, AggregateShapeCount: 10000, BodyCount: 4000, LinearJointCount: 500, ShapeCount: 10000, TemporaryAngularJointCount: 752, DirectionalDriveCount: 500, OverlapQueryResultCount: 5000, ShapePairHullHullCount: 5000, OverlapQueryCount: 1000, ShapePairHullHeightfieldCount: 10000, ContactCount: 10000, EntriesPerCullingTable: 4096, ShapePairHullMeshFaceCount: 10000, CastQueryCount: 1000, HeightfieldCount: 16384, PersistentSpatialIndexCount: 100, ShapePairHullHeightfieldIndexCount: 10000, BodiesWithHistoryCount: 4000, ChangedRegionQueryResultCount: 1000, ShapePairHullHullIndexCount: 10000, AngularJointCount: 500, FixedPartitionCount: 40, OwnerCount: 20000, CastQueryResultCount: 10000, ShapePairHullMeshCount: 5000, ShapePairHullMeshFaceIndexCount: 10000, ResultsPerImmediateQuery: 10, TemporaryBreakableJointCount: 256, TemporaryDirectionalDriveCount: 752, FixedShapeCount: 200000, MeshCount: 5000, CullingTableCount: 128, ChangedRegionQueryCount: 1000, VirtualShapeCount: 100000, ShapePairBatchCount: 1000, TemporaryLinearJointCount: 752 } in Beyond, FC25, Kingston, Madden25, { ShapePairHullHeightfieldCount: 10000, EntriesPerCullingTable: 4096, FixedShapeCount: 200000, AngularJointCount: 500, CullingTableCount: 128, TemporaryBreakableJointCount: 256, HeightfieldCount: 16384, OverlapQueryResultCount: 5000, TemporaryLinearJointCount: 752, CastQueryResultCount: 10000, BreakableJointCount: 100, CastQueryCount: 1000, BodiesWithHistoryCount: 4000, BodyCount: 4000, GridChangeQueryCount: 10, ContactCount: 5000, ShapeCount: 10000, DirectionalDriveCount: 500, ShapePairHullHullIndexCount: 10000, SpatialMapPairCount: 512, ShapePairHullHeightfieldIndexCount: 10000, VirtualShapeCount: 100000, TemporaryDirectionalDriveCount: 752, TriggerSpatialMapPairCount: 512, GeometryCount: 5000, ShapePairHullHullCount: 5000, ShapePairHullMeshFaceIndexCount: 10000, ResultsPerImmediateQuery: 10, LinearJointCount: 500, AggregateShapeCount: 10000, OwnerCount: 20000, PersistentSpatialIndexCount: 100, CullingGroupPairCount: 128, FixedPartitionCount: 40, TemporaryContactCount: 10000, ShapePairHullMeshFaceCount: 10000, TemporaryAngularJointCount: 752, ShapePairHullMeshCount: 5000, HullAndMeshCount: 255000, OverlapQueryCount: 1000, MaterialCount: 1024 } in Dingo, { BodiesWithHistoryCount: 4000, TemporaryDirectionalDriveCount: 752, GeometryCount: 5000, TemporaryContactCount: 10000, ShapePairHullHullIndexCount: 10000, FixedPartitionCount: 40, ShapePairHullMeshFaceIndexCount: 10000, OverlapQueryResultCount: 5000, TemporaryLinearJointCount: 752, OverlapQueryCount: 1000, AngularJointCount: 500, ShapePairHullMeshFaceCount: 10000, ShapeCount: 10000, TriggerSpatialMapPairCount: 512, TemporaryBreakableJointCount: 256, ShapePairBatchCount: 0, CastQueryResultCount: 10000, ShapePairHullMeshCount: 5000, OwnerCount: 20000, HeightfieldCount: 16384, FixedShapeCount: 200000, CastQueryCount: 1000, DirectionalDriveCount: 500, LinearJointCount: 500, PersistentSpatialIndexCount: 100, CullingGroupPairCount: 128, CullingTableCount: 128, TemporaryAngularJointCount: 752, BodyCount: 4000, VirtualShapeCount: 100000, BreakableJointCount: 100, ShapePairHullHeightfieldIndexCount: 10000, MaterialCount: 1024, GridChangeQueryCount: 10, ContactCount: 5000, AggregateShapeCount: 10000, EntriesPerCullingTable: 4096, SpatialMapPairCount: 512, HullAndMeshCount: 255000, ShapePairHullHeightfieldCount: 10000, ShapePairHullHullCount: 5000, ResultsPerImmediateQuery: 10 } in Dingo_1.0.32.5, { ConvexHullCount: 2048, BreakableJointCount: 16, CullingGroupPairCount: 128, GeometryCount: 1024, AggregateShapeCount: 1024, BodyCount: 4096, LinearJointCount: 16, ShapeCount: 4096, TemporaryAngularJointCount: 16, DirectionalDriveCount: 64, OverlapQueryResultCount: 1024, ShapePairHullHullCount: 2048, OverlapQueryCount: 1, ShapePairHullHeightfieldCount: 2048, ContactCount: 2048, EntriesPerCullingTable: 1024, ShapePairHullMeshFaceCount: 2048, CastQueryCount: 1024, HeightfieldCount: 8192, PersistentSpatialIndexCount: 64, ShapePairHullHeightfieldIndexCount: 2048, BodiesWithHistoryCount: 0, ChangedRegionQueryResultCount: 0, ShapePairHullHullIndexCount: 2048, AngularJointCount: 16, FixedPartitionCount: 128, OwnerCount: 4096, CastQueryResultCount: 1024, ShapePairHullMeshCount: 2048, ShapePairHullMeshFaceIndexCount: 2048, ResultsPerImmediateQuery: 8, TemporaryBreakableJointCount: 16, TemporaryDirectionalDriveCount: 64, FixedShapeCount: 98304, MeshCount: 8192, CullingTableCount: 128, ChangedRegionQueryCount: 0, VirtualShapeCount: 0, ShapePairBatchCount: 512, TemporaryLinearJointCount: 16 } in Excalibur, { TemporaryContactCount: 10000, ShapeCount: 10000, CastQueryCount: 1000, AggregateShapeCount: 10000, PersistentSpatialIndexCount: 100, ShapePairHullHullCount: 5000, GeometryCount: 5000, ShapePairHullMeshCount: 5000, TemporaryDirectionalDriveCount: 752, TemporaryBreakableJointCount: 256, FixedShapeCount: 200000, TemporaryAngularJointCount: 752, EntriesPerCullingTable: 4096, BodyCount: 4000, TriggerSpatialMapPairCount: 512, ShapePairHullMeshFaceIndexCount: 10000, OverlapQueryResultCount: 5000, ResultsPerImmediateQuery: 10, HeightfieldCount: 16384, ShapePairBatchCount: 1000, ShapePairHullHeightfieldCount: 10000, ConvexHullCount: 250000, TemporaryLinearJointCount: 752, ContactCount: 5000, BodiesWithHistoryCount: 4000, ChangedRegionQueryResultCount: 1000, ShapePairHullHeightfieldIndexCount: 10000, AngularJointCount: 500, OverlapQueryCount: 1000, OwnerCount: 20000, CastQueryResultCount: 10000, ShapePairHullMeshFaceCount: 10000, SpatialMapPairCount: 512, ShapePairHullHullIndexCount: 10000, BreakableJointCount: 100, DirectionalDriveCount: 500, CullingGroupPairCount: 128, MeshCount: 5000, CullingTableCount: 128, ChangedRegionQueryCount: 1000, VirtualShapeCount: 100000, FixedPartitionCount: 40, LinearJointCount: 500 } in FC26, { CastQueryCount: 1000, PersistentSpatialIndexCount: 100, TemporaryDirectionalDriveCount: 752, GridChangeQueryCount: 10, ShapePairHullMeshCount: 5000, TemporaryLinearJointCount: 752, LinearJointCount: 500, SpatialMapPairCount: 512, CullingTableCount: 128, ShapePairHullHullCount: 5000, ConvexHullCount: 250000, ShapePairHullMeshFaceIndexCount: 10000, MeshCount: 5000, BodiesWithHistoryCount: 4000, AggregateShapeCount: 10000, ShapePairHullHeightfieldCount: 10000, HeightfieldCount: 16384, EntriesPerCullingTable: 4096, AngularJointCount: 500, BodyCount: 4000, TemporaryAngularJointCount: 752, ResultsPerImmediateQuery: 10, OverlapQueryResultCount: 5000, OverlapQueryCount: 1000, OwnerCount: 20000, GeometryCount: 5000, ShapePairHullHeightfieldIndexCount: 10000, ShapePairHullHullIndexCount: 10000, ShapeCount: 10000, DirectionalDriveCount: 500, TemporaryContactCount: 10000, BreakableJointCount: 100, ShapePairBatchCount: 1000, TemporaryBreakableJointCount: 256, VirtualShapeCount: 100000, ChangedRegionQueryResultCount: 1000, FixedShapeCount: 200000, FixedPartitionCount: 40, CullingGroupPairCount: 128, CastQueryResultCount: 10000, TriggerSpatialMapPairCount: 512, ChangedRegionQueryCount: 1000, ShapePairHullMeshFaceCount: 10000, ContactCount: 5000 } in Glacier, { GeometryCount: 5000, OwnerCount: 20000, BodyCount: 4000, BodiesWithHistoryCount: 4000, HeightfieldCount: 16384, ConvexHullCount: 250000, ShapeCount: 10000, AggregateShapeCount: 10000, FaceCount: 2560000, FixedShapeCount: 200000, VirtualShapeCount: 100000, ShapePairHullHullCount: 5000, ShapePairHullMeshCount: 5000, ShapePairHullMeshFaceCount: 10000, ShapePairHullHeightfieldCount: 10000, ShapePairBatchCount: 1000, FixedPartitionCount: 40, ShapePairHullHullIndexCount: 10000, ShapePairHullMeshFaceIndexCount: 10000, ShapePairHullHeightfieldIndexCount: 10000, ContactCount: 10000, DirectionalDriveCount: 500, TemporaryDirectionalDriveCount: 752, LinearJointCount: 500, TemporaryLinearJointCount: 752, AngularJointCount: 500, BreakableJointCount: 100, TemporaryBreakableJointCount: 256, TemporaryAngularJointCount: 752, CastQueryCount: 1000, Win64CastQueryCount: 3000, CastQueryResultCount: 10000, Win64CastQueryResultCount: 36000, OverlapQueryCount: 1000, OverlapQueryResultCount: 5000, ChangedRegionQueryCount: 1000, ChangedRegionQueryResultCount: 1000, ResultsPerImmediateQuery: 10, CullingTableCount: 128, EntriesPerCullingTable: 4096, CullingGroupPairCount: 128, MeshCount: 5000, PersistentSpatialIndexCount: 100 } in Morrison, { ShapePairCount: 5000, CastQueryCount: 1000, HalfEdgeCount: 1000000, CullingTableCount: 128, CastQueryResultCount: 1000, TemporaryDirectionalDriveCount: 750, FaceCount: 2560000, CollisionReportCount: 20000, ContactCount: 10000, ShapePairIndexCount: 10000, ShapePairBatchCount: 1000, TemporaryAngularJointCount: 750, ShapeCount: 10000, EntriesPerCullingTable: 512, FixedShapeCount: 200000, DirectionalDriveCount: 500, FixedPartitionCount: 80, VertexCount: 500000, HeightfieldCount: 16384, GeometryCount: 5000, BodyCount: 4000, LockedLinearJointCount: 500, AngularJointCount: 500, TemporaryLockedLinearJointCount: 750, ResultsPerImmediateQuery: 10, CullingGroupPairCount: 128 } in PVZGW3, { ShapePairIndexCount: 10000, CullingTableCount: 128, GeometryCount: 5000, AngularJointCount: 500, FixedShapeCount: 2000000, HalfEdgeCount: 10000000, CastQueryCount: 1000, CullingGroupPairCount: 128, LockedLinearJointCount: 500, FixedPartitionCount: 40, HeightfieldCount: 16384, TemporaryDirectionalDriveCount: 750, CastQueryResultCount: 1000, EntriesPerCullingTable: 256, CollisionReportCount: 20000, ShapePairBatchCount: 1000, TemporaryLockedLinearJointCount: 750, ShapePairCount: 5000, DirectionalDriveCount: 500, ShapeCount: 10000, TemporaryAngularJointCount: 750, VertexCount: 5000000, ContactCount: 10000, ResultsPerImmediateQuery: 10, BodyCount: 4000 } in Roboto, { EntriesPerCullingTable: 4096, DirectionalDriveCount: 500, GeometryCount: 5000, HeightfieldCount: 16384, ConvexHullCount: 250000, TemporaryAngularJointCount: 750, ContactCount: 10000, CastQueryCount: 1000, OverlapQueryCount: 1000, CullingTableCount: 128, BodyCount: 4000, ShapePairHullHeightfieldCount: 10000, ChangedRegionQueryResultCount: 1000, TemporaryLinearJointCount: 750, ShapeCount: 10000, LinearJointCount: 500, OverlapQueryResultCount: 5000, CastQueryResultCount: 10000, OwnerCount: 20000, ShapePairHullHullIndexCount: 10000, ShapePairHullHullCount: 5000, ShapePairHullHeightfieldIndexCount: 10000, ShapePairBatchCount: 1000, MeshCount: 2000, TemporaryDirectionalDriveCount: 750, FixedShapeCount: 200000, CullingGroupPairCount: 128, ResultsPerImmediateQuery: 10, ChangedRegionQueryCount: 1000, VirtualShapeCount: 100000, FixedPartitionCount: 40, AngularJointCount: 500 } in Talladega.<br/>
		/// </remarks>
		IFBPhysicsWorldSize DefaultClientWorldCapacity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultServerWorldCapacity: 'FBPhysicsWorldSize' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega, Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { ConvexHullCount: 250000, BreakableJointCount: 100, CullingGroupPairCount: 128, GeometryCount: 5000, AggregateShapeCount: 10000, BodyCount: 4000, LinearJointCount: 500, ShapeCount: 10000, TemporaryAngularJointCount: 752, DirectionalDriveCount: 500, OverlapQueryResultCount: 5000, ShapePairHullHullCount: 5000, OverlapQueryCount: 1000, ShapePairHullHeightfieldCount: 10000, ContactCount: 10000, EntriesPerCullingTable: 4096, ShapePairHullMeshFaceCount: 10000, CastQueryCount: 1000, HeightfieldCount: 16384, PersistentSpatialIndexCount: 100, ShapePairHullHeightfieldIndexCount: 10000, BodiesWithHistoryCount: 4000, ChangedRegionQueryResultCount: 1000, ShapePairHullHullIndexCount: 10000, AngularJointCount: 500, FixedPartitionCount: 40, OwnerCount: 20000, CastQueryResultCount: 10000, ShapePairHullMeshCount: 5000, ShapePairHullMeshFaceIndexCount: 10000, ResultsPerImmediateQuery: 10, TemporaryBreakableJointCount: 256, TemporaryDirectionalDriveCount: 752, FixedShapeCount: 200000, MeshCount: 5000, CullingTableCount: 128, ChangedRegionQueryCount: 1000, VirtualShapeCount: 100000, ShapePairBatchCount: 1000, TemporaryLinearJointCount: 752 } in Beyond, FC25, Kingston, Madden25, { ShapePairHullHeightfieldCount: 10000, EntriesPerCullingTable: 4096, FixedShapeCount: 200000, AngularJointCount: 500, CullingTableCount: 128, TemporaryBreakableJointCount: 256, HeightfieldCount: 16384, OverlapQueryResultCount: 5000, TemporaryLinearJointCount: 752, CastQueryResultCount: 10000, BreakableJointCount: 100, CastQueryCount: 1000, BodiesWithHistoryCount: 4000, BodyCount: 4000, GridChangeQueryCount: 10, ContactCount: 5000, ShapeCount: 10000, DirectionalDriveCount: 500, ShapePairHullHullIndexCount: 10000, SpatialMapPairCount: 512, ShapePairHullHeightfieldIndexCount: 10000, VirtualShapeCount: 100000, TemporaryDirectionalDriveCount: 752, TriggerSpatialMapPairCount: 512, GeometryCount: 5000, ShapePairHullHullCount: 5000, ShapePairHullMeshFaceIndexCount: 10000, ResultsPerImmediateQuery: 10, LinearJointCount: 500, AggregateShapeCount: 10000, OwnerCount: 20000, PersistentSpatialIndexCount: 100, CullingGroupPairCount: 128, FixedPartitionCount: 40, TemporaryContactCount: 10000, ShapePairHullMeshFaceCount: 10000, TemporaryAngularJointCount: 752, ShapePairHullMeshCount: 5000, HullAndMeshCount: 255000, OverlapQueryCount: 1000, MaterialCount: 1024 } in Dingo, { BodiesWithHistoryCount: 4000, TemporaryDirectionalDriveCount: 752, GeometryCount: 5000, TemporaryContactCount: 10000, ShapePairHullHullIndexCount: 10000, FixedPartitionCount: 40, ShapePairHullMeshFaceIndexCount: 10000, OverlapQueryResultCount: 5000, TemporaryLinearJointCount: 752, OverlapQueryCount: 1000, AngularJointCount: 500, ShapePairHullMeshFaceCount: 10000, ShapeCount: 10000, TriggerSpatialMapPairCount: 512, TemporaryBreakableJointCount: 256, ShapePairBatchCount: 0, CastQueryResultCount: 10000, ShapePairHullMeshCount: 5000, OwnerCount: 20000, HeightfieldCount: 16384, FixedShapeCount: 200000, CastQueryCount: 1000, DirectionalDriveCount: 500, LinearJointCount: 500, PersistentSpatialIndexCount: 100, CullingGroupPairCount: 128, CullingTableCount: 128, TemporaryAngularJointCount: 752, BodyCount: 4000, VirtualShapeCount: 100000, BreakableJointCount: 100, ShapePairHullHeightfieldIndexCount: 10000, MaterialCount: 1024, GridChangeQueryCount: 10, ContactCount: 5000, AggregateShapeCount: 10000, EntriesPerCullingTable: 4096, SpatialMapPairCount: 512, HullAndMeshCount: 255000, ShapePairHullHeightfieldCount: 10000, ShapePairHullHullCount: 5000, ResultsPerImmediateQuery: 10 } in Dingo_1.0.32.5, { ConvexHullCount: 2048, BreakableJointCount: 16, CullingGroupPairCount: 128, GeometryCount: 1024, AggregateShapeCount: 1024, BodyCount: 4096, LinearJointCount: 16, ShapeCount: 4096, TemporaryAngularJointCount: 16, DirectionalDriveCount: 64, OverlapQueryResultCount: 1024, ShapePairHullHullCount: 2048, OverlapQueryCount: 1, ShapePairHullHeightfieldCount: 2048, ContactCount: 2048, EntriesPerCullingTable: 1024, ShapePairHullMeshFaceCount: 2048, CastQueryCount: 1024, HeightfieldCount: 8192, PersistentSpatialIndexCount: 64, ShapePairHullHeightfieldIndexCount: 2048, BodiesWithHistoryCount: 0, ChangedRegionQueryResultCount: 0, ShapePairHullHullIndexCount: 2048, AngularJointCount: 16, FixedPartitionCount: 128, OwnerCount: 4096, CastQueryResultCount: 1024, ShapePairHullMeshCount: 2048, ShapePairHullMeshFaceIndexCount: 2048, ResultsPerImmediateQuery: 8, TemporaryBreakableJointCount: 16, TemporaryDirectionalDriveCount: 64, FixedShapeCount: 98304, MeshCount: 8192, CullingTableCount: 128, ChangedRegionQueryCount: 0, VirtualShapeCount: 0, ShapePairBatchCount: 512, TemporaryLinearJointCount: 16 } in Excalibur, { TemporaryContactCount: 10000, ShapeCount: 10000, CastQueryCount: 1000, AggregateShapeCount: 10000, PersistentSpatialIndexCount: 100, ShapePairHullHullCount: 5000, GeometryCount: 5000, ShapePairHullMeshCount: 5000, TemporaryDirectionalDriveCount: 752, TemporaryBreakableJointCount: 256, FixedShapeCount: 200000, TemporaryAngularJointCount: 752, EntriesPerCullingTable: 4096, BodyCount: 4000, TriggerSpatialMapPairCount: 512, ShapePairHullMeshFaceIndexCount: 10000, OverlapQueryResultCount: 5000, ResultsPerImmediateQuery: 10, HeightfieldCount: 16384, ShapePairBatchCount: 1000, ShapePairHullHeightfieldCount: 10000, ConvexHullCount: 250000, TemporaryLinearJointCount: 752, ContactCount: 5000, BodiesWithHistoryCount: 4000, ChangedRegionQueryResultCount: 1000, ShapePairHullHeightfieldIndexCount: 10000, AngularJointCount: 500, OverlapQueryCount: 1000, OwnerCount: 20000, CastQueryResultCount: 10000, ShapePairHullMeshFaceCount: 10000, SpatialMapPairCount: 512, ShapePairHullHullIndexCount: 10000, BreakableJointCount: 100, DirectionalDriveCount: 500, CullingGroupPairCount: 128, MeshCount: 5000, CullingTableCount: 128, ChangedRegionQueryCount: 1000, VirtualShapeCount: 100000, FixedPartitionCount: 40, LinearJointCount: 500 } in FC26, { CastQueryCount: 1000, PersistentSpatialIndexCount: 100, TemporaryDirectionalDriveCount: 752, GridChangeQueryCount: 10, ShapePairHullMeshCount: 5000, TemporaryLinearJointCount: 752, LinearJointCount: 500, SpatialMapPairCount: 512, CullingTableCount: 128, ShapePairHullHullCount: 5000, ConvexHullCount: 250000, ShapePairHullMeshFaceIndexCount: 10000, MeshCount: 5000, BodiesWithHistoryCount: 4000, AggregateShapeCount: 10000, ShapePairHullHeightfieldCount: 10000, HeightfieldCount: 16384, EntriesPerCullingTable: 4096, AngularJointCount: 500, BodyCount: 4000, TemporaryAngularJointCount: 752, ResultsPerImmediateQuery: 10, OverlapQueryResultCount: 5000, OverlapQueryCount: 1000, OwnerCount: 20000, GeometryCount: 5000, ShapePairHullHeightfieldIndexCount: 10000, ShapePairHullHullIndexCount: 10000, ShapeCount: 10000, DirectionalDriveCount: 500, TemporaryContactCount: 10000, BreakableJointCount: 100, ShapePairBatchCount: 1000, TemporaryBreakableJointCount: 256, VirtualShapeCount: 100000, ChangedRegionQueryResultCount: 1000, FixedShapeCount: 200000, FixedPartitionCount: 40, CullingGroupPairCount: 128, CastQueryResultCount: 10000, TriggerSpatialMapPairCount: 512, ChangedRegionQueryCount: 1000, ShapePairHullMeshFaceCount: 10000, ContactCount: 5000 } in Glacier, { GeometryCount: 5000, OwnerCount: 20000, BodyCount: 4000, BodiesWithHistoryCount: 4000, HeightfieldCount: 16384, ConvexHullCount: 250000, ShapeCount: 10000, AggregateShapeCount: 10000, FaceCount: 2560000, FixedShapeCount: 200000, VirtualShapeCount: 100000, ShapePairHullHullCount: 5000, ShapePairHullMeshCount: 5000, ShapePairHullMeshFaceCount: 10000, ShapePairHullHeightfieldCount: 10000, ShapePairBatchCount: 1000, FixedPartitionCount: 40, ShapePairHullHullIndexCount: 10000, ShapePairHullMeshFaceIndexCount: 10000, ShapePairHullHeightfieldIndexCount: 10000, ContactCount: 10000, DirectionalDriveCount: 500, TemporaryDirectionalDriveCount: 752, LinearJointCount: 500, TemporaryLinearJointCount: 752, AngularJointCount: 500, BreakableJointCount: 100, TemporaryBreakableJointCount: 256, TemporaryAngularJointCount: 752, CastQueryCount: 1000, Win64CastQueryCount: 3000, CastQueryResultCount: 10000, Win64CastQueryResultCount: 36000, OverlapQueryCount: 1000, OverlapQueryResultCount: 5000, ChangedRegionQueryCount: 1000, ChangedRegionQueryResultCount: 1000, ResultsPerImmediateQuery: 10, CullingTableCount: 128, EntriesPerCullingTable: 4096, CullingGroupPairCount: 128, MeshCount: 5000, PersistentSpatialIndexCount: 100 } in Morrison, { ShapePairCount: 5000, CastQueryCount: 1000, HalfEdgeCount: 1000000, CullingTableCount: 128, CastQueryResultCount: 1000, TemporaryDirectionalDriveCount: 750, FaceCount: 2560000, CollisionReportCount: 20000, ContactCount: 10000, ShapePairIndexCount: 10000, ShapePairBatchCount: 1000, TemporaryAngularJointCount: 750, ShapeCount: 10000, EntriesPerCullingTable: 512, FixedShapeCount: 200000, DirectionalDriveCount: 500, FixedPartitionCount: 80, VertexCount: 500000, HeightfieldCount: 16384, GeometryCount: 5000, BodyCount: 4000, LockedLinearJointCount: 500, AngularJointCount: 500, TemporaryLockedLinearJointCount: 750, ResultsPerImmediateQuery: 10, CullingGroupPairCount: 128 } in PVZGW3, { ShapePairIndexCount: 10000, CullingTableCount: 128, GeometryCount: 5000, AngularJointCount: 500, FixedShapeCount: 2000000, HalfEdgeCount: 10000000, CastQueryCount: 1000, CullingGroupPairCount: 128, LockedLinearJointCount: 500, FixedPartitionCount: 40, HeightfieldCount: 16384, TemporaryDirectionalDriveCount: 750, CastQueryResultCount: 1000, EntriesPerCullingTable: 256, CollisionReportCount: 20000, ShapePairBatchCount: 1000, TemporaryLockedLinearJointCount: 750, ShapePairCount: 5000, DirectionalDriveCount: 500, ShapeCount: 10000, TemporaryAngularJointCount: 750, VertexCount: 5000000, ContactCount: 10000, ResultsPerImmediateQuery: 10, BodyCount: 4000 } in Roboto, { EntriesPerCullingTable: 4096, DirectionalDriveCount: 500, GeometryCount: 5000, HeightfieldCount: 16384, ConvexHullCount: 250000, TemporaryAngularJointCount: 750, ContactCount: 10000, CastQueryCount: 1000, OverlapQueryCount: 1000, CullingTableCount: 128, BodyCount: 4000, ShapePairHullHeightfieldCount: 10000, ChangedRegionQueryResultCount: 1000, TemporaryLinearJointCount: 750, ShapeCount: 10000, LinearJointCount: 500, OverlapQueryResultCount: 5000, CastQueryResultCount: 10000, OwnerCount: 20000, ShapePairHullHullIndexCount: 10000, ShapePairHullHullCount: 5000, ShapePairHullHeightfieldIndexCount: 10000, ShapePairBatchCount: 1000, MeshCount: 2000, TemporaryDirectionalDriveCount: 750, FixedShapeCount: 200000, CullingGroupPairCount: 128, ResultsPerImmediateQuery: 10, ChangedRegionQueryCount: 1000, VirtualShapeCount: 100000, FixedPartitionCount: 40, AngularJointCount: 500 } in Talladega.<br/>
		/// </remarks>
		IFBPhysicsWorldSize DefaultServerWorldCapacity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxHeightfieldCellsCovered: 'Float32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Madden25, Morrison, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 4.0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Morrison.<br/>
		/// </remarks>
		float MaxHeightfieldCellsCovered
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxLinearSpeed: 'Float32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 100000.0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison.<br/>
		/// </remarks>
		float MaxLinearSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxAngularSpeed: 'Float32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 1000.0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison.<br/>
		/// </remarks>
		float MaxAngularSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxHeightfieldSpacing: 'Float32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Madden25, Morrison, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 1.5 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Morrison.<br/>
		/// </remarks>
		float MaxHeightfieldSpacing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContactType: 'PhysicsContactType' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega, 'UInt32' in PVZGW3, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 2 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		ContactTypeUnion ContactType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DynamicPartitionCount: 'UInt32' in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 1 in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		uint DynamicPartitionCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IglooSimStartBatchCount: 'Int32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 2 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, Talladega.<br/>
		/// </remarks>
		int IglooSimStartBatchCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WindManagerAwakeningRadius: 'Float32' in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Kingston, Madden25, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Kingston, Madden25, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 20.0 in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Kingston, Madden25, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float WindManagerAwakeningRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxSolveIterations: 'UInt32' in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 20 in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, Talladega.<br/>
		/// </remarks>
		uint MaxSolveIterations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UniformScaleErrorThreshold: 'Float32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0.0001 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		float UniformScaleErrorThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableClientWheelRaycasts: 'Boolean' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Kingston, Madden25, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool EnableClientWheelRaycasts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enable: 'Boolean' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Kingston, Madden25, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool Enable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableASyncWheelRaycasts: 'Boolean' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Kingston, Madden25, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool EnableASyncWheelRaycasts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SingleStepCharacterSP: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, Talladega.<br/>
		/// </remarks>
		bool SingleStepCharacterSP
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SingleStepCharacterMP: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, Talladega.<br/>
		/// </remarks>
		bool SingleStepCharacterMP
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HavokDisableFreeListAllocator: 'Boolean' in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Default: false in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		bool HavokDisableFreeListAllocator
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableKeyframedContacts: 'Boolean' in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, Talladega.<br/>
		/// </remarks>
		bool EnableKeyframedContacts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableFollowWheelRaycasts: 'Boolean' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Kingston, Madden25, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool EnableFollowWheelRaycasts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientClothWorldThreadCount: 'UInt32' in Casablanca, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: 6 in Casablanca, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		uint ClientClothWorldThreadCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockStreamAllocatorMemory: 'UInt32' in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 5242880 in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		uint BlockStreamAllocatorMemory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StepLocalStreamAllocator: 'UInt32' in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 2097152 in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		uint StepLocalStreamAllocator
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BodyBufferCapacity: 'UInt32' in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 8192 in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		uint BodyBufferCapacity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MotionBufferCapacity: 'UInt32' in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 8192 in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		uint MotionBufferCapacity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConstraintBufferCapacity: 'UInt32' in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 512 in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		uint ConstraintBufferCapacity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SDFThickness: 'Float32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 0.5 in Casablanca, Tunguska.<br/>
		/// </remarks>
		float SDFThickness
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BrokenBodiesProcessedPerFrame: 'UInt32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 1 in Casablanca.<br/>
		/// </remarks>
		uint BrokenBodiesProcessedPerFrame
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FXSolverType: 'UInt32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 5 in Casablanca.<br/>
		/// </remarks>
		uint FXSolverType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableClothInterpolationJobs: 'Boolean' in Casablanca, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: true in Casablanca, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool EnableClothInterpolationJobs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableClothUpdateJob: 'Boolean' in Casablanca, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: true in Casablanca, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool EnableClothUpdateJob
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClothVelocityVectorEnable: 'Boolean' in Casablanca, Genesis, Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Genesis, Pamplona, Tunguska, Whiteshark.<br/>
		/// Default: true in Casablanca, Tunguska, false in Genesis, Pamplona, Whiteshark.<br/>
		/// </remarks>
		bool ClothVelocityVectorEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClothDrawUpdateParallelEnable: 'Boolean' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: true in Casablanca, Tunguska.<br/>
		/// </remarks>
		bool ClothDrawUpdateParallelEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RunClientSimulationSingleThreaded: 'Boolean' in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: false in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool RunClientSimulationSingleThreaded
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RunEffectSimulationSingleThreaded: 'Boolean' in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: false in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool RunEffectSimulationSingleThreaded
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RunServerSimulationSingleThreaded: 'Boolean' in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: true in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool RunServerSimulationSingleThreaded
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RunClientPhysicsActionsSingleThreaded: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: true in Casablanca.<br/>
		/// </remarks>
		bool RunClientPhysicsActionsSingleThreaded
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RunServerPhysicsActionsSingleThreaded: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: true in Casablanca.<br/>
		/// </remarks>
		bool RunServerPhysicsActionsSingleThreaded
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableAIRigidBody: 'Boolean' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: true in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool EnableAIRigidBody
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForestEnable: 'Boolean' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: true in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool ForestEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableJobs: 'Boolean' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: true in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool EnableJobs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RemoveRagdollWhenWoken: 'Boolean' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: true in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool RemoveRagdollWhenWoken
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RemoveFromWorldOnCollisionOverflow: 'Boolean' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: true in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool RemoveFromWorldOnCollisionOverflow
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SingleStepCharacter: 'Boolean' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: true in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool SingleStepCharacter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceSingleStepCharacterInSP: 'Boolean' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: false in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool ForceSingleStepCharacterInSP
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdateVehicleTerrainLevel: 'Boolean' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: false in Casablanca, Tunguska.<br/>
		/// </remarks>
		bool UpdateVehicleTerrainLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseDelayedWakeUpClient: 'Boolean' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: true in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool UseDelayedWakeUpClient
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseDelayedWakeUpServer: 'Boolean' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: false in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool UseDelayedWakeUpServer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SuppressDebrisSpawnUntilReady: 'Boolean' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: true in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool SuppressDebrisSpawnUntilReady
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnablePlayerVSAICollisions: 'Boolean' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: true in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool EnablePlayerVSAICollisions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableClientKeyframedCollisions: 'Boolean' in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: true in Casablanca, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark, false in Contact, Incom, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		bool EnableClientKeyframedCollisions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableFXKeyframedCollisions: 'Boolean' in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: true in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool EnableFXKeyframedCollisions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableRemoveFromWorldKeepActive: 'Boolean' in Casablanca, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Tunguska, Walrus, true in Pamplona.<br/>
		/// </remarks>
		bool EnableRemoveFromWorldKeepActive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseDynamicBlockStreamAllocator: 'Boolean' in Casablanca, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska, Whiteshark.<br/>
		/// Default: true in Casablanca, Tunguska, Whiteshark.<br/>
		/// </remarks>
		bool UseDynamicBlockStreamAllocator
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowClientAuthoritativeSurfaceVelocity: 'Boolean' in Contact, Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// Default: false in Contact, Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// </remarks>
		bool AllowClientAuthoritativeSurfaceVelocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientEffectWorldThreadCount: 'UInt32' in DAI, Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// Default: 3 in DAI, Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		uint ClientEffectWorldThreadCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientWorldThreadCount: 'UInt32' in DAI, Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// Default: 1 in DAI, Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		uint ClientWorldThreadCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerWorldThreadCount: 'UInt32' in DAI, Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// Default: 2 in DAI, Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		uint ServerWorldThreadCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IntegrateJobCount: 'UInt32' in DAI, Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// Default: 2 in DAI, Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		uint IntegrateJobCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollideJobCount: 'UInt32' in DAI, Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// Default: 4 in DAI, Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		uint CollideJobCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClothJobCount: 'UInt32' in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// Default: 2 in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// </remarks>
		uint ClothJobCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientWorldWorkerThreadCount: 'UInt32' in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// Default: 0 in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// </remarks>
		uint ClientWorldWorkerThreadCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerWorldWorkerThreadCount: 'UInt32' in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// Default: 0 in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// </remarks>
		uint ServerWorldWorkerThreadCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EffectWorldWorkerThreadCount: 'UInt32' in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// Default: 4294967295 in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// </remarks>
		uint EffectWorldWorkerThreadCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SleepVelocityThreshold: 'Float32' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 0.2 in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		float SleepVelocityThreshold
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
		/// MinHistoryLengthServer: 'Int32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		int MinHistoryLengthServer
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
		/// MinHistoryLengthClient: 'Int32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 1 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		int MinHistoryLengthClient
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubstepCount: 'UInt32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 1 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		uint SubstepCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SleepMinFrames: 'Int32' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 3 in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		int SleepMinFrames
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxWorkThreadCount: 'Int32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 4 in Dingo.<br/>
		/// </remarks>
		int MaxWorkThreadCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContactCachingEnabled: 'Boolean' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool ContactCachingEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Temporary_UseFixedInertiaLinearJointSolve: 'Boolean' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: true in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool Temporary_UseFixedInertiaLinearJointSolve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableLodsForHeightfieldsWithHoles: 'Boolean' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// </remarks>
		bool EnableLodsForHeightfieldsWithHoles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxEffectsCollision: 'UInt32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 32 in Havana.<br/>
		/// </remarks>
		uint MaxEffectsCollision
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxRagdollStuckFrames: 'UInt32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 2 in Havana.<br/>
		/// </remarks>
		uint MaxRagdollStuckFrames
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnablePhysicsStateStream: 'Boolean' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: false in Incom, Walrus.<br/>
		/// </remarks>
		bool EnablePhysicsStateStream
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableMassDisplacementForTOIContacts: 'Boolean' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: false in Jupiter.<br/>
		/// </remarks>
		bool EnableMassDisplacementForTOIContacts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerMaxBodies: 'UInt32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 35000 in Morrison.<br/>
		/// </remarks>
		uint ServerMaxBodies
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientMaxBodies: 'UInt32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 10000 in Morrison.<br/>
		/// </remarks>
		uint ClientMaxBodies
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeightfieldRSXStreaming: 'Boolean' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: true in NFS12.<br/>
		/// </remarks>
		bool HeightfieldRSXStreaming
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableClothMotionBlur: 'Boolean' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2.<br/>
		/// Default: false in PVZGW2.<br/>
		/// </remarks>
		bool EnableClothMotionBlur
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
