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

/// <summary>SoldierWeaponOverrideData, in Venice, Warsaw.</summary>
public interface ISoldierWeaponOverrideData : IDataContainer
{
	/// <summary>In Venice, Warsaw.</summary>
	RefArray<IWeaponOverrideData> Overrides { get; set; }
}
