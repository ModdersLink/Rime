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

/// <summary>CuratedUnlocksAsset, in Havana.</summary>
public interface ICuratedUnlocksAsset : IDataContainerPolicyAsset
{
	/// <summary>In Havana.</summary>
	List<ICuratedUnlockList> CuratedLists { get; set; }
}
