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
	/// BakedLayer, declared in Dingo, Dingo_1.0.32.5, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Dingo, Dingo_1.0.32.5, Glacier.<br/>
	/// </remarks>
	public interface IBakedLayer
	{
		/// <remarks>
		/// buildsignature: 'BakedNavMeshBuildSignature' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: none in Dingo, Glacier, Blittable in Dingo_1.0.32.5.<br/>
		/// Default: { WaterDepths: null, TileSize: 0.0, _field_0x63177517: 0.0, AgentRadius: 0.0, Version: 0, _field_0x095b4e18: 0.0, _field_0x80f5bd5e: 0, CellSize: 0.0, _field_0x895e958a: 0, _field_0x65f8a185: 0.0, AgentHeight: 0.0, WaterDefaultArea: -1, _field_0x88d2d824: false, _field_0x5b108c14: true, _field_0xc10a805e: true } in Dingo, { CellSize: 0.0, AgentMaxClimb: 0.0, AgentMaxSlope: 0.0, AgentRadius: 0.0, Version: 0, TileSize: 0.0, AgentHeight: 0.0, CellHeight: 0.0 } in Dingo_1.0.32.5, { WaterDepths: null, Version: 0, DefaultUserFlags: 0, AgentRadius: 0.0, WaterDefaultUserFlags: 0, AgentMaxSlope: 0.0, CellHeight: 0.0, AgentHeight: 0.0, CellSize: 0.0, WaterDefaultArea: -1, AgentMaxClimb: 0.0, TileSize: 0.0, _field_0xe2400faf: true, FilterWaterNavMeshUnderTerrain: true, IncludeWater: false } in Glacier.<br/>
		/// </remarks>
		IBakedNavMeshBuildSignature buildsignature
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TileIds: 'UInt32[]' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IList<uint> TileIds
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
	}
}
