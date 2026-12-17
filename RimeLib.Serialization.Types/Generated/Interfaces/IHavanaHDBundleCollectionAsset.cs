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

/// <summary>HavanaHDBundleCollectionAsset, in Havana.</summary>
public interface IHavanaHDBundleCollectionAsset : IDataContainerPolicyAsset
{
	/// <summary>In Havana.</summary>
	RefArray<IDataContainer> BundleAssets { get; set; }
}
