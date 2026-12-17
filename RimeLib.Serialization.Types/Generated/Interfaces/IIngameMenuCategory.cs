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

/// <summary>IngameMenuCategory, in Havana, Warsaw.</summary>
public interface IIngameMenuCategory : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	IngameMenuCategoryType CategoryType { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<IIngameMenuElementData> Elements { get; set; }
}
