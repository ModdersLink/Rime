///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System.Collections.Generic;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.Serialization.Types;

/// <summary>TerrainStreamingSettings, in Venice, Warsaw.</summary>
public interface ITerrainStreamingSettings : IDataContainer
{
	/// <summary>In Venice, Warsaw.</summary>
	uint ActiveFreeStreamingDataLoadJobCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint AdditionalBlurriness { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint ColorAdditionalBlurriness { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint ColorAtlasSampleCountXFactor { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint ColorAtlasSampleCountYFactor { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint DataLoadJobCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint HeightfieldAtlasSampleCountXFactor { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint HeightfieldAtlasSampleCountYFactor { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float InvisibleDetailReductionFactor { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool KeepPoolFullEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool LoadOccluderDataEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint MaskAdditionalBlurriness { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint MaskAtlasSampleCountXFactor { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint MaskAtlasSampleCountYFactor { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float OccludedDetailReductionFactor { get; set; }
}
