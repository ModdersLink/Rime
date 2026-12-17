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

/// <summary>MeshVariationDatabase, in Havana, Venice, Warsaw.</summary>
public interface IMeshVariationDatabase : IAsset
{
	/// <summary>In Havana, Warsaw.</summary>
	List<IMeshVariationDatabaseEntry> Entries { get; set; }
	/// <summary>In Venice.</summary>
	RefArray<IMeshVariationDatabaseEntry> EntryInstances { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<IMeshVariationDatabaseRedirectEntry> RedirectEntries { get; set; }
	/// <summary>In Venice.</summary>
	RefArray<IMeshVariationDatabaseEntry> RedirectEntryInstances { get; set; }
}
