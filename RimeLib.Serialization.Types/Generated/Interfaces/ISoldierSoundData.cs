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

/// <summary>SoldierSoundData, in Havana, Venice, Warsaw.</summary>
public interface ISoldierSoundData : IDataContainer
{
	CtrRef<ISoundAsset> BreathControl { get; set; }
	CtrRef<ISoundAsset> BulletImpact { get; set; }
	CtrRef<ISoundAsset> Death { get; set; }
	CtrRef<ISoundAsset> Healing { get; set; }
	CtrRef<ISoundAsset> HitIndicator { get; set; }
	float MinHealSoundTime { get; set; }
	CtrRef<ISoundAsset> Movement { get; set; }
	float MovementThreshold { get; set; }
	CtrRef<ISoundAsset> PickupAmmo { get; set; }
	CtrRef<ISoundAsset> PickupKit { get; set; }
	float SprintTimeForRecovery { get; set; }
}
