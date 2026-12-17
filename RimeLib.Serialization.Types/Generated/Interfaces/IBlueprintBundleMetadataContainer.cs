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

/// <summary>BlueprintBundleMetadataContainer, in Venice.</summary>
public interface IBlueprintBundleMetadataContainer : IAsset
{
	/// <summary>In Venice.</summary>
	RefArray<IBlueprintContainerItem> Items { get; set; }
}
