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

/// <summary>CamoUnlockAsset, in Havana, Warsaw.</summary>
public interface ICamoUnlockAsset : IUnlockAssetBase, IDataContainerPolicyAsset
{
	/// <summary>In Havana, Warsaw.</summary>
	bool AdaptiveColors { get; set; }
	/// <summary>In Havana.</summary>
	bool AllowColor1 { get; set; }
	/// <summary>In Havana.</summary>
	bool AllowColor2 { get; set; }
	/// <summary>In Havana.</summary>
	bool AllowColor3 { get; set; }
	/// <summary>In Havana.</summary>
	bool AllowColor4 { get; set; }
	/// <summary>In Havana.</summary>
	bool AllowGunBenchEditing { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ITextureAsset> CamoTexture { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec4 Color1 { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec4 Color2 { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec4 Color3 { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec4 Color4 { get; set; }
	/// <summary>In Havana.</summary>
	float CustomMetalColor { get; set; }
	/// <summary>In Havana.</summary>
	float CustomMetalEnable { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> PurchaseGate { get; set; }
}
