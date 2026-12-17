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

/// <summary>BFUnlockAsset, in Havana, Warsaw.</summary>
public interface IBFUnlockAsset : IUnlockAssetBase, IDataContainerPolicyAsset
{
	/// <summary>In Havana, Warsaw.</summary>
	List<uint> CompatibilityIdentifiers { get; set; }
	/// <summary>In Havana.</summary>
	Vec4 GunBenchReticleOffset { get; set; }
	/// <summary>In Havana.</summary>
	Vec4 GunBenchReticleScale { get; set; }
	/// <summary>In Havana.</summary>
	float GunBenchScalingMagicNumberMax { get; set; }
	/// <summary>In Havana.</summary>
	float GunBenchScalingMagicNumberMin { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	InventoryType InventoryType { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> PurchaseGate { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> ReticleCustomization { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UseListAsExclusion { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint ZoomLevelStandard { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint ZoomLevelToggled { get; set; }
}
