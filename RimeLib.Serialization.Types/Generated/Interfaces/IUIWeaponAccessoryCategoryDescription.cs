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

/// <summary>UIWeaponAccessoryCategoryDescription, in Havana.</summary>
public interface IUIWeaponAccessoryCategoryDescription : IUIWeaponAccessoryDescription, IUICommonItemDescription
{
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new string Category { get; set; }
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new string Description { get; set; }
	/// <summary>In Havana.</summary>
	string FormatSid { get; set; }
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new string IconTexturePath { get; set; }
	/// <summary>In Havana.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new bool MPOnly { get; set; }
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new string Name { get; set; }
	/// <summary>In Havana.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new bool PreorderItem { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new RarenessLevel RarenessLevel { get; set; }
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new string TexturePath { get; set; }
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new string UnlockTexturePath { get; set; }
}
