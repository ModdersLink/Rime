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
	/// AmbientDataAsset, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface IAmbientDataAsset :
		IAsset
	{
		/// <remarks>
		/// LocalMaximas: 'LocalMaximaData[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<ILocalMaximaData?> LocalMaximas
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Biomes: 'BiomeDefinitionData[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<IBiomeDefinitionData> Biomes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Coastline: 'CoastlineData_Struct' in Casablanca.<br/>
		/// Flags: Blittable in Casablanca.<br/>
		/// Default: { IslandCount: 0, AreaWidth: 0, AreaHeight: 0, ChunkId: "00000000-0000-0000-0000-000000000000", ChunkSize: 0 } in Casablanca.<br/>
		/// </remarks>
		ICoastlineData_Struct Coastline
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Coastlines: 'CoastlineData[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<ICoastlineData?> Coastlines
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WaterShapeScan: 'WaterShapeScanData' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IWaterShapeScanData? WaterShapeScan
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PointClouds: 'PointCloudData[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<IPointCloudData?> PointClouds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Exposure: 'ExposureData' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IExposureData? Exposure
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
