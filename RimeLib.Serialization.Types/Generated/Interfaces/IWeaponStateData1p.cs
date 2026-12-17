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

/// <summary>WeaponStateData1p, in Havana, Warsaw.</summary>
public interface IWeaponStateData1p : IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	List<IWeaponMesh1p> WeaponMesh1p { get; set; }
}
