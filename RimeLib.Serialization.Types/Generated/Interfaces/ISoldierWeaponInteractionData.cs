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

/// <summary>SoldierWeaponInteractionData, in Warsaw.</summary>
public interface ISoldierWeaponInteractionData : ISoldierInteractionData
{
	/// <summary>In Warsaw.</summary>
	List<IWeaponInteractionData> WeaponInteractions { get; set; }
}
