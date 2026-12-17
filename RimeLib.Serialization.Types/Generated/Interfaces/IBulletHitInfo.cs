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

/// <summary>BulletHitInfo, in Venice, Warsaw.</summary>
public interface IBulletHitInfo : IEbxSerializable
{
	/// <summary>In Venice, Warsaw.</summary>
	int BoneType { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec3 Direction { get; set; }
	/// <summary>In Warsaw.</summary>
	Vec3 HitPosition { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ShooterIsAIPlayer { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int ShooterPlayerId { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec3 SpawnPosition { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	AntHitReactionWeaponType WeaponType { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<IUnlockAssetBase> WeaponUnlockAsset { get; set; }
}
