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

/// <summary>BlueprintBundleCollection, in Havana, Warsaw.</summary>
public interface IBlueprintBundleCollection : IAsset
{
	/// <summary>In Havana, Warsaw.</summary>
	List<IBlueprintBundleReference> Bundles { get; set; }
}
