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

/// <summary>UICustomizationDisplayAsset, in Havana, Warsaw.</summary>
public interface IUICustomizationDisplayAsset : IAsset
{
	/// <summary>In Havana, Warsaw.</summary>
	IUICustomizationDisplay Driver { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUICustomizationDisplay Gunner { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUICustomizationDisplay SoldierWeapon { get; set; }
}
