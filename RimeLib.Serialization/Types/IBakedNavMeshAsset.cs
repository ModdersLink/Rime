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
	/// BakedNavMeshAsset, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IBakedNavMeshAsset :
		IAsset
	{
		/// <remarks>
		/// BuildParams: 'NavMeshBuildParams' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { LinkGenerationSettings: { LinkTypes: null, MinPolygonOverlap: 0.1, InterCastDistance: 0.5, Enable: false }, _field_0x352c0c2a: null, StanceAreas: null, _field_0xe690ce3c: null, _field_0x39e1bdfe: null, _field_0x998d4bb4: 0, WaterDepths: null, AgentMaxClimb: 0.5, _field_0x5e56b6dc: 0, WaterDefaultUserFlags: 0, AgentMaxSlope: 45.0, _field_0xba956235: 0.0, CellSize: 0.2, RegionMergeSize: 16.0, RegionMinSize: 4.0, AgentHeight: 2.0, Version: 2, EdgeMaxLen: 12.0, AgentRadius: 0.3, _field_0xa22d0939: 0.0, DetailSampleError: 4.0, CellHeight: 0.2, WaterDefaultArea: -1, DefaultUserFlags: 0, EdgeMaxError: 1.3, VertsPerPoly: 3, DetailSampleDist: 6.0, NavPartitionType: 1, _field_0xe2400faf: true, ErodeByAgentRadius: true, EnableNavVolumeGeneration: false, FilterHeightField: true, FilterWaterNavMeshUnderTerrain: true, IsWaterOnly: false, IncludeWater: false } in Glacier.<br/>
		/// </remarks>
		INavMeshBuildParams? BuildParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TileSizes: 'UInt32[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<uint> TileSizes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChunkGuid: 'Guid' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Glacier.<br/>
		/// </remarks>
		Guid ChunkGuid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LayerGuid: 'Guid' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Glacier.<br/>
		/// </remarks>
		Guid LayerGuid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NavMeshDataSize: 'UInt32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		uint NavMeshDataSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
