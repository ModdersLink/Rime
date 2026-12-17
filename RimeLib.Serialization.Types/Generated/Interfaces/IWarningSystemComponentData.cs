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

/// <summary>WarningSystemComponentData, in Havana, Venice, Warsaw.</summary>
public interface IWarningSystemComponentData : IComponentData
{
	CtrRef<ISoundAsset> AimWarnSoundEffect { get; set; }
	CtrRef<ISoundAsset> LockedWarnSoundEffect { get; set; }
	CtrRef<ISoundAsset> LockingWarnSoundEffect { get; set; }
	CtrRef<ISoundAsset> LowHealthWarnSoundEffect { get; set; }
	CtrRef<ISoundAsset> MissileWarnSoundEffect { get; set; }
	WarningPlayerType PlayerType { get; set; }
}
