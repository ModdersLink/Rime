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

/// <summary>LaserDesignatorData, in Venice, Warsaw.</summary>
public interface ILaserDesignatorData : ILockingWeaponData
{
	/// <summary>In Venice, Warsaw.</summary>
	float BombWarnTime { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<ISoundAsset> BomberSound { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float BomberTime { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float PostLockTime { get; set; }
}
