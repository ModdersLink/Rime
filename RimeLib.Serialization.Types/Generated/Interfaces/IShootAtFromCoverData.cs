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

/// <summary>ShootAtFromCoverData, in Venice.</summary>
public interface IShootAtFromCoverData : IEntityData
{
	/// <summary>In Venice.</summary>
	bool CycleTargets { get; set; }
	/// <summary>In Venice.</summary>
	bool PreferAlternativeWeapon { get; set; }
	/// <summary>In Venice.</summary>
	bool RandomTargetOrder { get; set; }
	/// <summary>In Venice.</summary>
	ShootType ShootType { get; set; }
	/// <summary>In Venice.</summary>
	StrengthType StrengthType { get; set; }
}
