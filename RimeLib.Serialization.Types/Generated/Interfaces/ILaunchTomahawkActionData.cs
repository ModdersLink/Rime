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

/// <summary>LaunchTomahawkActionData, in Warsaw.</summary>
public interface ILaunchTomahawkActionData : ICommanderActionBaseData
{
	/// <summary>In Warsaw.</summary>
	float InitialSpeed { get; set; }
	/// <summary>In Warsaw.</summary>
	LinearTransform LaunchTransform { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IProjectileBlueprint> Projectile { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<ISoldierWeaponUnlockAsset> Weapon { get; set; }
}
