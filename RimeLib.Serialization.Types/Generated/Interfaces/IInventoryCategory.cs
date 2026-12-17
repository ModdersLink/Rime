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

/// <summary>InventoryCategory, in Havana.</summary>
public interface IInventoryCategory : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	string CategoryDescription { get; set; }
	/// <summary>In Havana.</summary>
	string CategoryEmptyName { get; set; }
	/// <summary>In Havana.</summary>
	string CategoryName { get; set; }
	/// <summary>In Havana.</summary>
	List<string> ConnectedCategories { get; set; }
}
