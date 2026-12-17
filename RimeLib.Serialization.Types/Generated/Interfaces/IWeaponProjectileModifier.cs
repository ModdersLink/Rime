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

/// <summary>WeaponProjectileModifier, in Havana, Venice, Warsaw.</summary>
public interface IWeaponProjectileModifier : IWeaponModifierBase
{
	/// <summary>In Havana, Warsaw.</summary>
	int MaxCount { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> Projectile { get; set; }
	CtrRef<IProjectileEntityData> ProjectileData { get; set; }
}
