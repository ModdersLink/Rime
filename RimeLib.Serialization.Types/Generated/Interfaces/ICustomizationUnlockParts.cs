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

/// <summary>CustomizationUnlockParts, in Havana, Venice, Warsaw.</summary>
public interface ICustomizationUnlockParts : IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	uint DefaultSelectionIndex { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> PurchaseGate { get; set; }
	RefArray<IUnlockAssetBase> SelectableUnlocks { get; set; }
	string UICategorySid { get; set; }
}
