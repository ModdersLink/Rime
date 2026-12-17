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

/// <summary>SoldierWeaponSocketObjectData, in Warsaw.</summary>
public interface ISoldierWeaponSocketObjectData : ISocketObjectDataBase
{
	/// <summary>In Warsaw.</summary>
	GUID SoldierWeaponGuid { get; set; }
	/// <summary>In Warsaw.</summary>
	LinearTransform Transform { get; set; }
}
