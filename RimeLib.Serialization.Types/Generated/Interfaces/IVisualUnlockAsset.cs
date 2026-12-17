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

/// <summary>VisualUnlockAsset, in Havana, Warsaw.</summary>
public interface IVisualUnlockAsset : IUnlockAsset, IDataContainerPolicyAsset
{
	/// <summary>In Havana, Warsaw.</summary>
	IBlueprintBundleReference BlueprintBundleReference { get; set; }
	/// <summary>In Havana.</summary>
	List<IConditionalVisualUnlock> ConditionalVisualUnlocks { get; set; }
	/// <summary>In Havana.</summary>
	List<string> ExclusionGroups { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int FaceposerLibraryIndex { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IBlueprintBundleReference FirstPersonBundle { get; set; }
	/// <summary>In Havana.</summary>
	string GroupName { get; set; }
	/// <summary>In Havana.</summary>
	bool HasCamoColors { get; set; }
	/// <summary>In Havana.</summary>
	bool HasClothColors { get; set; }
	/// <summary>In Havana.</summary>
	bool HasLeatherColors { get; set; }
	/// <summary>In Havana.</summary>
	bool HasNylonColors { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool OnDemandLoaded { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IObjectBlueprint> OutObjectBlueprint { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> OutOverlayEffectBlueprint { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool RenderIn1p { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool VisualIsNetworkedResource { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IVisualUnlockAsset> VisualUnlockAssets { get; set; }
	/// <summary>In Havana.</summary>
	RefArray<IDataContainer> VisualUnlockExclusionAssets { get; set; }
}
