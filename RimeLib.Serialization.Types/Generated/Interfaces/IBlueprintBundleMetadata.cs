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

/// <summary>BlueprintBundleMetadata, in Venice.</summary>
public interface IBlueprintBundleMetadata : IDataContainer
{
	/// <summary>In Venice.</summary>
	string BlueprintName { get; set; }
	/// <summary>In Venice.</summary>
	string BundleName { get; set; }
	/// <summary>In Venice.</summary>
	string BundlePathName { get; set; }
}
