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
	/// NavMeshLayerAsset, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, Talladega.<br/>
	/// </remarks>
	public interface INavMeshLayerAsset :
		IAsset
	{
		/// <remarks>
		/// BuildParams: 'NavMeshBuildParams' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, Talladega.<br/>
		/// Default: { LinkGenerationSettings: { LinkTypes: null, InterCastDistance: 0.5, MinPolygonOverlap: 0.1, Enable: false }, _field_0xd830eef2: null, WaterDepths: null, _field_0x871c0cda: null, _field_0xfb6cc568: 0, _field_0x3f0a584e: null, StanceAreas: null, _field_0x63177517: 45.0, _field_0x4abe3c37: 1.3, _field_0x65f8a185: 0.5, _field_0x391b16bd: 3, _field_0x095b4e18: 0.2, AgentHeight: 2.0, WaterDefaultArea: -1, NavPartitionType: 1, _field_0xe352dfa9: 4.0, _field_0x80f5bd5e: 0, CellSize: 0.2, _field_0xf05f2f6a: 16.0, _field_0x172ce8e8: 0.0, _field_0x90b76a48: 0.0, _field_0x895e958a: 0, Version: 2, _field_0xa47056b4: 0, _field_0xd424bf3f: 12.0, _field_0xa108622d: 4.0, _field_0xa5da2876: 6.0, AgentRadius: 0.3, _field_0xc10a805e: true, _field_0xc57c0efa: true, _field_0x5b108c14: true, _field_0x4fb7b24b: true, EnableNavVolumeGeneration: false, _field_0x88d2d824: false, _field_0xf7a2c7eb: false } in Dingo, { LinkGenerationSettings: { LinkTypes: null, InterCastDistance: 0.5, MinPolygonOverlap: 0.1, Enable: false }, _field_0x126df055: null, StanceAreas: null, _field_0xd72e2ac2: null, _field_0xdb3e9e15: 0, _field_0xe4190e57: null, NavPartitionType: 1, AgentHeight: 2.0, VertsPerPoly: 3, DetailSampleError: 4.0, RegionMinSize: 4.0, AgentRadius: 0.3, Version: 1, RegionMergeSize: 16.0, DetailSampleDist: 6.0, _field_0x455407dc: 0.0, EdgeMaxLen: 12.0, AgentMaxSlope: 45.0, EdgeMaxError: 1.3, AgentMaxClimb: 0.5, CellSize: 0.2, CellHeight: 0.2, EnableNavVolumeGeneration: false, ErodeByAgentRadius: true, FilterHeightField: true } in Dingo_1.0.32.5, { LinkGenerationSettings: { LinkTypes: null, MinPolygonOverlap: 0.1, InterCastDistance: 0.5, Enable: false }, _field_0x352c0c2a: null, StanceAreas: null, _field_0xe690ce3c: null, _field_0x39e1bdfe: null, _field_0x998d4bb4: 0, WaterDepths: null, AgentMaxClimb: 0.5, _field_0x5e56b6dc: 0, WaterDefaultUserFlags: 0, AgentMaxSlope: 45.0, _field_0xba956235: 0.0, CellSize: 0.2, RegionMergeSize: 16.0, RegionMinSize: 4.0, AgentHeight: 2.0, Version: 2, EdgeMaxLen: 12.0, AgentRadius: 0.3, _field_0xa22d0939: 0.0, DetailSampleError: 4.0, CellHeight: 0.2, WaterDefaultArea: -1, DefaultUserFlags: 0, EdgeMaxError: 1.3, VertsPerPoly: 3, DetailSampleDist: 6.0, NavPartitionType: 1, _field_0xe2400faf: true, ErodeByAgentRadius: true, EnableNavVolumeGeneration: false, FilterHeightField: true, FilterWaterNavMeshUnderTerrain: true, IsWaterOnly: false, IncludeWater: false } in Glacier.<br/>
		/// </remarks>
		INavMeshBuildParams? BuildParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugLabel: 'CString' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, Talladega.<br/>
		/// Flags: LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, Talladega, none in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: "default" in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison.<br/>
		/// </remarks>
		string DebugLabel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LayerIndex: 'UInt32' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		uint LayerIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BakeSettings: 'BakeSettings' in Dingo, Glacier.<br/>
		/// Flags: Blittable in Dingo, Glacier.<br/>
		/// Default: { SkipLoadingFilteredNavAreas: true, _field_0x3c0d281f: false } in Dingo, { _field_0x15350e03: false, SkipLoadingFilteredNavAreas: true } in Glacier.<br/>
		/// </remarks>
		IBakeSettings BakeSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IncludeWater: 'Boolean' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool IncludeWater
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WaterDefaultArea: 'Int32' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: -1 in Dingo_1.0.32.5.<br/>
		/// </remarks>
		int WaterDefaultArea
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WaterDefaultUserFlags: 'UInt32' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo_1.0.32.5.<br/>
		/// </remarks>
		uint WaterDefaultUserFlags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StaticNavmesh: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool StaticNavmesh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
