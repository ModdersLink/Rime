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

/// <summary>CellFX, in Warsaw.</summary>
public interface ICellFX : IDataContainer
{
	/// <summary>In Warsaw.</summary>
	bool AlignToTerrainNormal { get; set; }
	/// <summary>In Warsaw.</summary>
	float BurnTimeMultiplier { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IObjectBlueprint> EffectMesh { get; set; }
	/// <summary>In Warsaw.</summary>
	IQualityScalableBool Enabled { get; set; }
	/// <summary>In Warsaw.</summary>
	float GrowthOffset { get; set; }
	/// <summary>In Warsaw.</summary>
	float MaxFlickerAmplitude { get; set; }
	/// <summary>In Warsaw.</summary>
	float MaxFlickerFreq { get; set; }
	/// <summary>In Warsaw.</summary>
	float MaxPeakFlickerPercent { get; set; }
	/// <summary>In Warsaw.</summary>
	IQualityScalableInt MaxSpawnCount { get; set; }
	/// <summary>In Warsaw.</summary>
	Vec3 MaxSpawnScale { get; set; }
	/// <summary>In Warsaw.</summary>
	float MinFlickerAmplitude { get; set; }
	/// <summary>In Warsaw.</summary>
	float MinFlickerFreq { get; set; }
	/// <summary>In Warsaw.</summary>
	float MinPeakFlickerPercent { get; set; }
	/// <summary>In Warsaw.</summary>
	IQualityScalableInt MinSpawnCount { get; set; }
	/// <summary>In Warsaw.</summary>
	Vec3 MinSpawnScale { get; set; }
	/// <summary>In Warsaw.</summary>
	float PeakBurnPercent { get; set; }
	/// <summary>In Warsaw.</summary>
	float PeakGrowthPercent { get; set; }
	/// <summary>In Warsaw.</summary>
	IQualityScalableFloat SpawnProbability { get; set; }
	/// <summary>In Warsaw.</summary>
	float SpawnScaleMultiplierX { get; set; }
	/// <summary>In Warsaw.</summary>
	float SpawnScaleMultiplierY { get; set; }
	/// <summary>In Warsaw.</summary>
	float SpawnScaleMultiplierZ { get; set; }
}
