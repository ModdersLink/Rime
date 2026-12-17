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

/// <summary>WeaponOverrideData, in Venice, Warsaw.</summary>
public interface IWeaponOverrideData : IDataContainer
{
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<IDataContainer> Data { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	List<IWeaponOverrideValue> Values { get; set; }
}
