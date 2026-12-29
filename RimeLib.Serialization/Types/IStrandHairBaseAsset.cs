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
	/// StrandHairBaseAsset, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
	/// </remarks>
	public interface IStrandHairBaseAsset :
		IAsset
	{
		/// <summary>
		/// The type of StrandHairBaseAsset.GridResolution, which differs between games.
		/// </summary>
		/// <remarks>
		/// GridResolutionType: 'GridResolutionType' from Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega.<br/>
		/// uint: 'UInt32' from Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		public union GridResolutionUnion(GridResolutionType, uint);

		/// <remarks>
		/// ParentBindTM: 'LinearTransform' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Beyond, Excalibur, FC26, Madden25, Madden26, Morrison, Talladega, { Right: { x: 1.0, y: 0.0, z: 0.0 }, Up: { x: 0.0, y: 1.0, z: 0.0 }, Forward: { x: 0.0, y: 0.0, z: 1.0 }, Trans: { x: 0.0, y: 0.0, z: 0.0 } } in Dingo, { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		ILinearTransform ParentBindTM
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkinOnlyGridSize: 'Vec3' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Beyond, Excalibur, FC26, Madden25, Madden26, Morrison, Talladega, { X: 0.0, Y: 0.0, Z: 0.0 } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 SkinOnlyGridSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisplacementGridCenter: 'Vec3' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Beyond, Excalibur, FC26, Madden25, Madden26, Morrison, Talladega, { X: 0.0, Y: 0.0, Z: 0.0 } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 DisplacementGridCenter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FirstRenderPoint: 'Vec3' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Beyond, Excalibur, FC26, Madden25, Madden26, Morrison, Talladega, { X: 0.0, Y: 0.0, Z: 0.0 } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 FirstRenderPoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkinOnlyGridCenter: 'Vec3' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Beyond, Excalibur, FC26, Madden25, Madden26, Morrison, Talladega, { X: 0.0, Y: 0.0, Z: 0.0 } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 SkinOnlyGridCenter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StrandHairAssetResource: 'ResourceRef' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		ResourceRef StrandHairAssetResource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisplayGroups: 'HairDisplayGroup[]' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		IList<IHairDisplayGroup?> DisplayGroups
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExternalCollisionLayers: 'StrandHairExternalCollisionLayersAsset' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		IStrandHairExternalCollisionLayersAsset? ExternalCollisionLayers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StrandGroups: 'StrandHairGroup[]' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		IList<IStrandHairGroup?> StrandGroups
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LOD: 'LODInfo[]' in Beyond, Excalibur, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, Excalibur, Morrison, Talladega.<br/>
		/// </remarks>
		IList<ILODInfo> LOD
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CullingMesh: 'MeshBaseAsset' in Beyond, Excalibur, FC25, Madden25, Morrison.<br/>
		/// Flags: none in Beyond, Excalibur, FC25, Madden25, Morrison.<br/>
		/// </remarks>
		IMeshBaseAsset? CullingMesh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SimThreadGroupInfo: 'ThreadGroupInfo[]' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		IList<IThreadGroupInfo> SimThreadGroupInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StrandHairColliderSet: 'StrandHairColliderSetAsset' in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// </remarks>
		IStrandHairColliderSetAsset? StrandHairColliderSet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StrandHairSetResource: 'ResourceRef' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: LayoutImmutable in Beyond, Excalibur, FC25, Madden25, Morrison, Talladega, none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		ResourceRef StrandHairSetResource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttachmentMesh: 'MeshBaseAsset' in Beyond, Excalibur, Talladega.<br/>
		/// Flags: none in Beyond, Excalibur, Talladega.<br/>
		/// </remarks>
		IMeshBaseAsset? AttachmentMesh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StreamingLOD: 'StreamingLODRatios[]' in Beyond, Excalibur, Morrison.<br/>
		/// Flags: none in Beyond, Excalibur, Morrison.<br/>
		/// </remarks>
		IList<IStreamingLODRatios> StreamingLOD
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoneCount: 'UInt32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0 in Beyond.<br/>
		/// </remarks>
		uint BoneCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VolumePreservationMaximumHairDensity: 'Float32' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0.0 in Beyond, Dingo_1.0.32.5, Excalibur, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		float VolumePreservationMaximumHairDensity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SimToRenderStrandRatio: 'Float32' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0.1 in Beyond, Dingo_1.0.32.5, Excalibur, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		float SimToRenderStrandRatio
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RodRenderPointCount: 'UInt32' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Dingo_1.0.32.5, Excalibur, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		uint RodRenderPointCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkinOnlyGridResolution: 'UInt32' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 16 in Beyond, Dingo_1.0.32.5, Excalibur, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		uint SkinOnlyGridResolution
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisplacementGridLength: 'Float32' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 1.0 in Beyond, Dingo_1.0.32.5, Excalibur, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		float DisplacementGridLength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeshDrivenTriangleLerpFactor: 'Float32' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Madden25, Morrison, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 1.0 in Beyond, Dingo_1.0.32.5, Excalibur, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		float MeshDrivenTriangleLerpFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttachmentMeshCount: 'UInt32' in Beyond, Excalibur, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Talladega.<br/>
		/// Default: 0 in Beyond, Excalibur, Talladega.<br/>
		/// </remarks>
		uint AttachmentMeshCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkinOnlyRenderStrandCount: 'UInt32' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Dingo_1.0.32.5, Excalibur, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		uint SkinOnlyRenderStrandCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TotalRenderSegmentCount: 'UInt32' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Dingo_1.0.32.5, Excalibur, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		uint TotalRenderSegmentCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderStrandTriangleCount: 'UInt32' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Dingo_1.0.32.5, Excalibur, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		uint RenderStrandTriangleCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisplacementGridParentJointIndex: 'UInt32' in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// Default: 0 in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// </remarks>
		uint DisplacementGridParentJointIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkinOnlyRenderPointCount: 'UInt32' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Dingo_1.0.32.5, Excalibur, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		uint SkinOnlyRenderPointCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InitialRenderPointCount: 'UInt32' in Beyond, Excalibur, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Morrison.<br/>
		/// Default: 0 in Beyond, Excalibur, Morrison.<br/>
		/// </remarks>
		uint InitialRenderPointCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GridResolution: 'GridResolutionType' in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, 'UInt32' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 16 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		GridResolutionUnion GridResolution
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderStrandsDecimationBlockSize: 'UInt32' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Madden25, Morrison, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Dingo_1.0.32.5, Excalibur, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		uint RenderStrandsDecimationBlockSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceToBaseMeshTolerance: 'Float32' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0.02 in Beyond, Dingo_1.0.32.5, Excalibur, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		float DistanceToBaseMeshTolerance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InterpolatedRenderPointCount: 'UInt32' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Dingo_1.0.32.5, Excalibur, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		uint InterpolatedRenderPointCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParentJointIndex: 'UInt32' in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// Default: 0 in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// </remarks>
		uint ParentJointIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InterpolationOffsetCount: 'UInt32' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Madden25, Morrison, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Dingo_1.0.32.5, Excalibur, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		uint InterpolationOffsetCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxSimPointRadius: 'Float32' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0.0 in Beyond, Dingo_1.0.32.5, Excalibur, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		float MaxSimPointRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RodSimPointCount: 'UInt32' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Dingo_1.0.32.5, Excalibur, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		uint RodSimPointCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SimStrandsTotalCount: 'UInt32' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Dingo_1.0.32.5, Excalibur, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		uint SimStrandsTotalCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeltaTime: 'Float32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0.0166666 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		float DeltaTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TotalRenderStrandCount: 'UInt32' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Dingo_1.0.32.5, Excalibur, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		uint TotalRenderStrandCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseProcSegmentGeneration: 'Boolean' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Madden25, Morrison, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Dingo_1.0.32.5, Excalibur, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		bool UseProcSegmentGeneration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseSkinEndPoints: 'Boolean' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Dingo_1.0.32.5, Excalibur, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		bool UseSkinEndPoints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DoGravityCompensation: 'Boolean' in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// Default: false in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// </remarks>
		bool DoGravityCompensation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseComplexHairStructures: 'Boolean' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Madden25, Morrison, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Dingo_1.0.32.5, Excalibur, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		bool UseComplexHairStructures
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DoSimulation: 'Boolean' in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega.<br/>
		/// Default: false in Beyond, Excalibur, Kingston, Madden25, Morrison, Talladega.<br/>
		/// </remarks>
		bool DoSimulation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Offset: 'Vec3' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | Homogeneous | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Dingo, FC26, Madden25, Madden26, Morrison, { X: 0.0, Y: 0.0, Z: 0.0 } in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IVec3 Offset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x27330375: 'Vec3' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Dingo.<br/>
		/// </remarks>
		IVec3 _field_0x27330375
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x6c752329: 'Vec3' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Dingo.<br/>
		/// </remarks>
		IVec3 _field_0x6c752329
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xa5a27754: 'Vec3' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Dingo.<br/>
		/// </remarks>
		IVec3 _field_0xa5a27754
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugNameGraph: 'DebugGroupName' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { SubGroups: null, Hash: 0, GroupId: 4294967295 } in Dingo, Glacier, Madden25, { SubGroups: null, GroupId: 4294967295, Hash: 0 } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IDebugGroupName DebugNameGraph
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StreamingLod: 'StrandHairStreamingLodGroup' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IStrandHairStreamingLodGroup? StreamingLod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Attachments: 'StrandHairAttachment[]' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IList<IStrandHairAttachment?> Attachments
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x1da8250e: 'CString' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: "initialSimPoints.dat" in Dingo.<br/>
		/// </remarks>
		string _field_0x1da8250e
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xfdc1480e: 'CString' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: "wetInitialSimPoints.dat" in Dingo.<br/>
		/// </remarks>
		string _field_0xfdc1480e
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x04a0dfc4: 'CString' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: "wetRefOrientations.dat" in Dingo.<br/>
		/// </remarks>
		string _field_0x04a0dfc4
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SimLod: 'StrandHairSimLodGroup' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IStrandHairSimLodGroup? SimLod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xae4ff1e0: 'CString' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: "hash" in Dingo.<br/>
		/// </remarks>
		string _field_0xae4ff1e0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xd815a4bb: 'CString' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: "hair" in Dingo.<br/>
		/// </remarks>
		string _field_0xd815a4bb
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xf400514d: 'CString' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: "refOrientations.dat" in Dingo.<br/>
		/// </remarks>
		string _field_0xf400514d
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x13fb8218: 'CString' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: "strands.hair" in Dingo.<br/>
		/// </remarks>
		string _field_0x13fb8218
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Initialization: 'InitializationSettings' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { SettlingIterationCount: 0, CoolDownFrameCount: 3 } in Dingo, Dingo_1.0.32.5, FC26, Madden25, Madden26, { CoolDownFrameCount: 3, SettlingIterationCount: 0 } in Glacier.<br/>
		/// </remarks>
		IInitializationSettings Initialization
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xe7033bce: 'UInt32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		uint _field_0xe7033bce
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x9a8e16fc: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0.02 in Dingo.<br/>
		/// </remarks>
		float _field_0x9a8e16fc
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x29e782b2: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 1.0 in Dingo.<br/>
		/// </remarks>
		float _field_0x29e782b2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xfd2901e3: 'UInt32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		uint _field_0xfd2901e3
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x7fd7764f: 'UInt32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		uint _field_0x7fd7764f
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x1b860bcc: 'UInt32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		uint _field_0x1b860bcc
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x7985c01b: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0.0 in Dingo.<br/>
		/// </remarks>
		float _field_0x7985c01b
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xf0b7a2fc: 'UInt32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		uint _field_0xf0b7a2fc
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xa032f4d9: 'UInt32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 16 in Dingo.<br/>
		/// </remarks>
		uint _field_0xa032f4d9
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WindTags: 'UInt32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 4294967295 in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		uint WindTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x2e8cd210: 'UInt32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		uint _field_0x2e8cd210
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x4182146d: 'UInt32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		uint _field_0x4182146d
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x9ce08189: 'UInt32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		uint _field_0x9ce08189
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x2aa4ee75: 'UInt32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		uint _field_0x2aa4ee75
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xb88d171c: 'UInt32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		uint _field_0xb88d171c
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x89c2a514: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0.1 in Dingo.<br/>
		/// </remarks>
		float _field_0x89c2a514
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x8faa7ab2: 'UInt32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		uint _field_0x8faa7ab2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xf2e3cd13: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0.0 in Dingo.<br/>
		/// </remarks>
		float _field_0xf2e3cd13
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x9dcd49d1: 'UInt32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		uint _field_0x9dcd49d1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xf0734c94: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0.0 in Dingo.<br/>
		/// </remarks>
		float _field_0xf0734c94
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xdd9aa34b: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 1.0 in Dingo.<br/>
		/// </remarks>
		float _field_0xdd9aa34b
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x5cd89b56: 'UInt32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		uint _field_0x5cd89b56
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x61d686ff: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x61d686ff
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x51d97954: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x51d97954
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x12e03be4: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x12e03be4
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xd8dcaa56: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0xd8dcaa56
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x78c8a0d2: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x78c8a0d2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x8873c51e: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x8873c51e
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x8c7c192e: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x8c7c192e
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x976a328e: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x976a328e
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xbae99f83: 'CString' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// Default: "wetInitialSimPoints.dat" in Dingo_1.0.32.5.<br/>
		/// </remarks>
		string _field_0xbae99f83
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HairStrandsSandboxFile: 'CString' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo_1.0.32.5, FC26, Glacier, Madden26, LayoutImmutable in FC25, Madden25.<br/>
		/// Default: "strands.hair" in Dingo_1.0.32.5, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		string HairStrandsSandboxFile
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ModifiedPointsHashFile: 'CString' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo_1.0.32.5, FC26, Glacier, Madden26, LayoutImmutable in FC25, Madden25.<br/>
		/// Default: "hash" in Dingo_1.0.32.5, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		string ModifiedPointsHashFile
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xdc2dd412: 'CString' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// Default: "wetRefOrientations.dat" in Dingo_1.0.32.5.<br/>
		/// </remarks>
		string _field_0xdc2dd412
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ModifiedRefOrientationsSandboxFile: 'CString' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo_1.0.32.5, FC26, Glacier, Madden26, LayoutImmutable in FC25, Madden25.<br/>
		/// Default: "refOrientations.dat" in Dingo_1.0.32.5, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		string ModifiedRefOrientationsSandboxFile
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HairSandboxDirectory: 'CString' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo_1.0.32.5, FC26, Glacier, Madden26, LayoutImmutable in FC25, Madden25.<br/>
		/// Default: "hair" in Dingo_1.0.32.5, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		string HairSandboxDirectory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ModifiedInitialSimPointsSandboxFile: 'CString' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo_1.0.32.5, FC26, Glacier, Madden26, LayoutImmutable in FC25, Madden25.<br/>
		/// Default: "initialSimPoints.dat" in Dingo_1.0.32.5, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		string ModifiedInitialSimPointsSandboxFile
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xe966ab39: 'UInt32' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo_1.0.32.5.<br/>
		/// </remarks>
		uint _field_0xe966ab39
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ModifiedPointsHash: 'UInt32' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: 0 in Dingo_1.0.32.5, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		uint ModifiedPointsHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AverageRenderVertexBitCount: 'Float32' in Dingo_1.0.32.5, FC26, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Madden26.<br/>
		/// Default: 0.0 in Dingo_1.0.32.5, FC26, Madden26.<br/>
		/// </remarks>
		float AverageRenderVertexBitCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x0679433b: 'Boolean' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: false in Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool _field_0x0679433b
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x6f9b1708: 'Boolean' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: false in Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool _field_0x6f9b1708
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x3fd0d19f: 'Boolean' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: false in Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool _field_0x3fd0d19f
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseProcSegmentLerp: 'Boolean' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: false in Dingo_1.0.32.5, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		bool UseProcSegmentLerp
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseAnchorConstraints: 'Boolean' in Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// Default: false in Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// </remarks>
		bool UseAnchorConstraints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkinnedAttachmentPointCount: 'UInt32' in FC25, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 0 in Madden25, Morrison.<br/>
		/// </remarks>
		uint SkinnedAttachmentPointCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SimParams: 'StrandSimParams' in Kingston.<br/>
		/// Flags: Blittable in Kingston.<br/>
		/// Default: { Gravity: { X: 0.0, Y: -9.81, Z: 0.0 }, LocalShapeFactor: { StrandParameterEnd: 1.0, StrandParameter: 1.0, TwistFactorBegin: 0.5, BeginConstraintFactor: 0.5, EndConstraintFactor: 0.5, TwistFactorEnd: 0.5 }, ShapeDragForceCoefficient: 1.0, VolumePreservationFactor: 0.0, StrandScaling: 1.0, WindFactor: 0.0, IterationCount: 5, LongRangeStrandLengthConstraintFactor: 0.0, ColliderFrictionFactor: 0.5, TessellationPointCount: 8, LiftForceCoefficient: 1.0, Damping: 0.0, InternalFrictionFactor: 0.1, HairMassMultiplier: 1.0, SpecifyIterationCount: false } in Kingston.<br/>
		/// </remarks>
		IStrandSimParams SimParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Lod: 'LODInfo[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<ILODInfo> Lod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderStrandLineCount: 'UInt32' in Kingston, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston, Talladega.<br/>
		/// Default: 0 in Kingston, Talladega.<br/>
		/// </remarks>
		uint RenderStrandLineCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SettledInitialization: 'Boolean' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: false in Talladega.<br/>
		/// </remarks>
		bool SettledInitialization
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
