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

/// <summary>UnlockableProjectile, in Venice.</summary>
public interface IUnlockableProjectile : IEbxSerializable
{
	/// <summary>In Venice.</summary>
	Vec3 InitialSpeed { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IProjectileBlueprint> Projectile { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IProjectileEntityData> ProjectileData { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IUnlockAssetBase> Unlock { get; set; }
}
