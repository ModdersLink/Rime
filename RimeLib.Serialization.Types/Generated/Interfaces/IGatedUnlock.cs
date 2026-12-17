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

/// <summary>GatedUnlock, in Havana.</summary>
public interface IGatedUnlock : IUnlockAssetBase, IDataContainerPolicyAsset
{
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> PurchaseGate { get; set; }
}
