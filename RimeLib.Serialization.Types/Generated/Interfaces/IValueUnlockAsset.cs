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

/// <summary>ValueUnlockAsset, in Havana, Venice, Warsaw.</summary>
public interface IValueUnlockAsset : IUnlockAssetBase
{
	/// <summary>In Havana.</summary>
	bool DropWithKit { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> PurchaseGate { get; set; }
	RefArray<IUnlockValuePair> UnlockValues { get; set; }
}
