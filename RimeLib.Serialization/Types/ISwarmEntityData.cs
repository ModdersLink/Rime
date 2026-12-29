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
	/// SwarmEntityData, declared in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Pamplona, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Pamplona, Roboto, Talladega.<br/>
	/// </remarks>
	public interface ISwarmEntityData :
		IGameComponentEntityData
	{
		/// <summary>
		/// The type of SwarmEntityData.PositionJitter, which differs between games.
		/// </summary>
		/// <remarks>
		/// IVec2: 'Vec2' from Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// float: 'Float32' from Roboto.<br/>
		/// </remarks>
		public union PositionJitterUnion(IVec2, float);

		/// <summary>
		/// The type of SwarmEntityData.MinCascadeForBlobShadows, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Roboto, Talladega.<br/>
		/// IQualityScalableInt: 'QualityScalableInt' from Madden26.<br/>
		/// </remarks>
		public union MinCascadeForBlobShadowsUnion(int, IQualityScalableInt);

		/// <summary>
		/// The type of SwarmEntityData.MinCascadeForSharedShadows, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from FC25, FC26, Glacier, Madden25.<br/>
		/// IQualityScalableInt: 'QualityScalableInt' from Madden26.<br/>
		/// </remarks>
		public union MinCascadeForSharedShadowsUnion(int, IQualityScalableInt);

		/// <remarks>
		/// PlanarShadowLodGroups: 'CrowdMeshLodGroup' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: none in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Default: { LodGroup: null, CrowdMeshLodType: 48512847 } in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Talladega.<br/>
		/// </remarks>
		ICrowdMeshLodGroup PlanarShadowLodGroups
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LodGroups: 'CrowdMeshLodGroup[]' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: none in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		IList<ICrowdMeshLodGroup> LodGroups
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PositionJitter: 'Vec2' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega, 'Float32' in Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Talladega, Blittable in FC26, Glacier, Madden26, Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Excalibur, FC25, FC26, Madden25, Morrison, Talladega, { X: 0.0, Y: 0.0 } in Glacier, 0.0 in Roboto.<br/>
		/// </remarks>
		PositionJitterUnion PositionJitter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransferAgentId: 'UInt32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Talladega.<br/>
		/// </remarks>
		uint TransferAgentId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VisibilityHeightOffset: 'Float32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0.0 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Talladega.<br/>
		/// </remarks>
		float VisibilityHeightOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxDataStoreTypes: 'UInt32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Pamplona, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Pamplona, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 16 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Pamplona, Roboto, Talladega.<br/>
		/// </remarks>
		uint MaxDataStoreTypes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransferAgentDestinationRegionId: 'UInt32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Talladega.<br/>
		/// </remarks>
		uint TransferAgentDestinationRegionId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxDynamicSpawnAgentCount: 'UInt32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 5000 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		uint MaxDynamicSpawnAgentCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GlobalIlluminationProbeEncoding: 'SwarmGIProbeEncoding' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Talladega.<br/>
		/// </remarks>
		SwarmGIProbeEncoding GlobalIlluminationProbeEncoding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransferAgentSourceRegionId: 'UInt32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Talladega.<br/>
		/// </remarks>
		uint TransferAgentSourceRegionId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultLodGroupType: 'CrowdMeshLodGroupType' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 48512847 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		CrowdMeshLodGroupType DefaultLodGroupType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlobShadowHeight: 'Float32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 2.0 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Roboto.<br/>
		/// </remarks>
		float BlobShadowHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinimumLod: 'UInt32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		uint MinimumLod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LodScale: 'Float32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 1.0 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		float LodScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderOrderTweak: 'UInt32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		uint RenderOrderTweak
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlobShadowWidth: 'Float32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0.8 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Roboto.<br/>
		/// </remarks>
		float BlobShadowWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderOrder: 'ShaderDrawOrder' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 31 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		ShaderDrawOrder RenderOrder
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RNGSeed: 'UInt32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		uint RNGSeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LodTransitionLineStaggerAmount: 'Float32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: -1.0 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Talladega.<br/>
		/// </remarks>
		float LodTransitionLineStaggerAmount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlanarShadowsLod: 'Int32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: -1 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Talladega.<br/>
		/// </remarks>
		int PlanarShadowsLod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PopulationPercentage: 'Float32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 100.0 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		float PopulationPercentage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinCascadeForBlobShadows: 'Int32' in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Roboto, Talladega, 'QualityScalableInt' in Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 1 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		MinCascadeForBlobShadowsUnion MinCascadeForBlobShadows
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxAgentCount: 'UInt32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Pamplona, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Pamplona, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 10000 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Roboto, Talladega, 1024 in Pamplona.<br/>
		/// </remarks>
		uint MaxAgentCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxLodLevelForOcclusionCulling: 'UInt32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 5 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		uint MaxLodLevelForOcclusionCulling
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlanarShadowsCullingVolumeSizeMultiplier: 'Float32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 1.0 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Talladega.<br/>
		/// </remarks>
		float PlanarShadowsCullingVolumeSizeMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxLodLevelForMotionVectors: 'UInt32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 3 in Excalibur, FC25, FC26, Glacier, Madden25, Talladega, 5 in Morrison.<br/>
		/// </remarks>
		uint MaxLodLevelForMotionVectors
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GlobalIlluminationMode: 'SwarmGIMode' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 1 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		SwarmGIMode GlobalIlluminationMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AgentVolumeExtendFactor: 'Float32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 1.0 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Talladega.<br/>
		/// </remarks>
		float AgentVolumeExtendFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CullingMode: 'SwarmCullingMode' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		SwarmCullingMode CullingMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SortMode: 'SwarmSortMode' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		SwarmSortMode SortMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UsePerAgentBoundingVolume: 'Boolean' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Talladega.<br/>
		/// </remarks>
		bool UsePerAgentBoundingVolume
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableOcclusionCulling: 'Boolean' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		bool EnableOcclusionCulling
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MotionVectorsEnabled: 'Boolean' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in Excalibur, FC25, FC26, Glacier, Madden25, Talladega, true in Morrison.<br/>
		/// </remarks>
		bool MotionVectorsEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlanarShadowsUseBlobShadows: 'Boolean' in Excalibur, FC25, FC26, Glacier, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier.<br/>
		/// Default: false in Excalibur, FC25, FC26, Glacier, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		bool PlanarShadowsUseBlobShadows
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseVisibilityBuffer: 'Boolean' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		bool UseVisibilityBuffer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BakeBlobShadowsEnable: 'Boolean' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: true in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		bool BakeBlobShadowsEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeterministicRNG: 'Boolean' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		bool DeterministicRNG
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ApplyPositionJitter: 'Boolean' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		bool ApplyPositionJitter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClampMaximumLod: 'Boolean' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: true in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		bool ClampMaximumLod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CastSpotLightShadowEnable: 'Boolean' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in Excalibur, FC25, FC26, Glacier, Madden25, Roboto, Talladega, true in Morrison.<br/>
		/// </remarks>
		bool CastSpotLightShadowEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DynamicObjectStencilId: 'UInt32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		uint DynamicObjectStencilId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinCascadeForSharedShadows: 'Int32' in FC25, FC26, Glacier, Madden25, 'QualityScalableInt' in Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: -1 in FC25, FC26, Glacier, Madden25.<br/>
		/// </remarks>
		MinCascadeForSharedShadowsUnion MinCascadeForSharedShadows
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxVariationPartSlots: 'UInt32' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 8 in FC25, FC26, Glacier, Madden25.<br/>
		/// </remarks>
		uint MaxVariationPartSlots
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseBakedShadowSample: 'Boolean' in FC25, FC26, Madden25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26, Madden25.<br/>
		/// </remarks>
		bool UseBakedShadowSample
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GibsModeOverride: 'GibsModeOverride' in FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in FC26, Glacier, Madden26, Blittable | LayoutImmutable in Madden25.<br/>
		/// Default: 6 in FC26, Glacier, Madden25.<br/>
		/// </remarks>
		GibsModeOverride GibsModeOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MorphTargetsLodsCount: 'UInt32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		uint MorphTargetsLodsCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseDynamicLoading: 'Boolean' in FC26, Glacier.<br/>
		/// Flags: Blittable in FC26, Glacier.<br/>
		/// Default: false in FC26, Glacier.<br/>
		/// </remarks>
		bool UseDynamicLoading
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlanarShadowsUseBlobShadowsThreshold: 'QualityScalableEnabled' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 4 in Madden25.<br/>
		/// </remarks>
		QualityScalableEnabled PlanarShadowsUseBlobShadowsThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExcludeFromScreenSpaceContactShadows: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: false in Madden25.<br/>
		/// </remarks>
		bool ExcludeFromScreenSpaceContactShadows
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WriteGameDynamic0StencilBit: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: false in Madden25.<br/>
		/// </remarks>
		bool WriteGameDynamic0StencilBit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinCascadeForSharedPartShadows: 'Int32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: -1 in Talladega.<br/>
		/// </remarks>
		int MinCascadeForSharedPartShadows
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
