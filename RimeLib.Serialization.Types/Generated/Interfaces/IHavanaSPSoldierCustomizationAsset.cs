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

/// <summary>HavanaSPSoldierCustomizationAsset, in Havana.</summary>
public interface IHavanaSPSoldierCustomizationAsset : IVeniceSoldierCustomizationAsset, IDataContainerPolicyAsset
{
	/// <summary>In Havana.</summary>
	bool ExcludeBlackMarketCustomization { get; set; }
}
