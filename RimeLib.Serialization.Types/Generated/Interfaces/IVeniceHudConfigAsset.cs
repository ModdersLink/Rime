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

/// <summary>VeniceHudConfigAsset, in Venice.</summary>
public interface IVeniceHudConfigAsset : IDataContainer
{
	/// <summary>In Venice.</summary>
	CtrRef<ISoundWaveAsset> AmmoPickupSound { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<ISoundWaveAsset> ArtilleryAiming { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<ISoundWaveAsset> ArtilleryAimingOOA { get; set; }
	/// <summary>In Venice.</summary>
	float CriticalHealthThreshold { get; set; }
	/// <summary>In Venice.</summary>
	float InnerNametagRadius { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<ISoundWaveAsset> LaserDesignatorLocked { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<ISoundWaveAsset> LaserDesignatorLocking { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<ISoundWaveAsset> MPDefeatSoundMec { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<ISoundWaveAsset> MPDefeatSoundRu { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<ISoundWaveAsset> MPDefeatSoundUs { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<ISoundWaveAsset> MPVictorySoundMec { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<ISoundWaveAsset> MPVictorySoundRu { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<ISoundWaveAsset> MPVictorySoundUs { get; set; }
	/// <summary>In Venice.</summary>
	float MaxOrderIconDistance { get; set; }
	/// <summary>In Venice.</summary>
	IUIMinimapConfig Minimap { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<ISoundWaveAsset> MortarStrikeLocking { get; set; }
	/// <summary>In Venice.</summary>
	bool NametagHealthVisibleForAll { get; set; }
	/// <summary>In Venice.</summary>
	RefArray<IUINametag> Nametags { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<ISoundWaveAsset> NewObjectiveSound { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<ISoundWaveAsset> ObjectiveCompletedSound { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<ISoundWaveAsset> ObjectiveUpdatedSound { get; set; }
	/// <summary>In Venice.</summary>
	float OuterNametagRadius { get; set; }
	/// <summary>In Venice.</summary>
	bool ShowSpawnPointsOnMinimap { get; set; }
	/// <summary>In Venice.</summary>
	List<ISpawnScreenWeaponData> SpawnScreenWeapons { get; set; }
	/// <summary>In Venice.</summary>
	IUITaggedVehicleCrosshair TaggedVehicleCrosshair { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<ISoundWaveAsset> WeaponPickupSound { get; set; }
}
