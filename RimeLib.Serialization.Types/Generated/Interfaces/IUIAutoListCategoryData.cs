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

/// <summary>UIAutoListCategoryData, in Havana, Warsaw.</summary>
public interface IUIAutoListCategoryData : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	string EmptyListDescription { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string displayTitle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string idString { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	UIAutoListType listtype { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool showEmptyCategory { get; set; }
}
