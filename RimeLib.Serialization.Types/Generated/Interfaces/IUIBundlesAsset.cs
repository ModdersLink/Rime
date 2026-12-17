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

/// <summary>UIBundlesAsset, in Havana, Venice, Warsaw.</summary>
public interface IUIBundlesAsset : IAsset
{
	/// <summary>In Havana, Warsaw.</summary>
	List<IFontCollectionLookupEntry> FontCollectionLookups { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string RootMovieClipPath { get; set; }
	List<IUIBundleAssetState> UIBundleAssetStateList { get; set; }
}
