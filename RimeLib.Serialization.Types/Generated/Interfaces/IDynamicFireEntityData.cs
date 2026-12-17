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

/// <summary>DynamicFireEntityData, in Warsaw.</summary>
public interface IDynamicFireEntityData : IGameComponentEntityData
{
	/// <summary>In Warsaw.</summary>
	CtrRef<IDynamicFireCellFXAsset> CellFXAsset { get; set; }
	/// <summary>In Warsaw.</summary>
	float DamagePerSecond { get; set; }
	/// <summary>In Warsaw.</summary>
	float EndDamageThreshold { get; set; }
	/// <summary>In Warsaw.</summary>
	float FireCellDamagePerSecond { get; set; }
	/// <summary>In Warsaw.</summary>
	uint FireCellDamageRadius { get; set; }
	/// <summary>In Warsaw.</summary>
	float FireTileSize { get; set; }
	/// <summary>In Warsaw.</summary>
	float Height { get; set; }
	/// <summary>In Warsaw.</summary>
	float LargeFireSortFactor { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<ISoundAsset> LargeFireSound { get; set; }
	/// <summary>In Warsaw.</summary>
	uint LargeFireThreshold { get; set; }
	/// <summary>In Warsaw.</summary>
	float LargeFireWeight { get; set; }
	/// <summary>In Warsaw.</summary>
	float LargeInThreshold { get; set; }
	/// <summary>In Warsaw.</summary>
	float LargeOutThreshold { get; set; }
	/// <summary>In Warsaw.</summary>
	float Length { get; set; }
	/// <summary>In Warsaw.</summary>
	IMaterialDecl MaterialPair { get; set; }
	/// <summary>In Warsaw.</summary>
	float MaxBurnTime { get; set; }
	/// <summary>In Warsaw.</summary>
	uint MaxBurningCells { get; set; }
	/// <summary>In Warsaw.</summary>
	uint MaxDamagingCells { get; set; }
	/// <summary>In Warsaw.</summary>
	uint MaxFireStarters { get; set; }
	/// <summary>In Warsaw.</summary>
	uint MaxFiresPerFrame { get; set; }
	/// <summary>In Warsaw.</summary>
	float MaxHealth { get; set; }
	/// <summary>In Warsaw.</summary>
	uint MaxQuadrantSounds { get; set; }
	/// <summary>In Warsaw.</summary>
	float MediumFireSortFactor { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<ISoundAsset> MediumFireSound { get; set; }
	/// <summary>In Warsaw.</summary>
	uint MediumFireThreshold { get; set; }
	/// <summary>In Warsaw.</summary>
	float MediumFireWeight { get; set; }
	/// <summary>In Warsaw.</summary>
	float MediumInThreshold { get; set; }
	/// <summary>In Warsaw.</summary>
	float MediumOutThreshold { get; set; }
	/// <summary>In Warsaw.</summary>
	float MinFireStarterRadius { get; set; }
	/// <summary>In Warsaw.</summary>
	uint QuadrantCellSize { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<ISoundAsset> SmallFireSound { get; set; }
	/// <summary>In Warsaw.</summary>
	float SmallFireWeight { get; set; }
	/// <summary>In Warsaw.</summary>
	float StartDamageThreshold { get; set; }
	/// <summary>In Warsaw.</summary>
	float Width { get; set; }
}
