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

/// <summary>UnlockToBlueprintBundle, in Havana, Warsaw.</summary>
public interface IUnlockToBlueprintBundle : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	IBlueprintBundleReference BlueprintBundleReference { get; set; }
	/// <summary>In Warsaw.</summary>
	string BundleName { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsFirstPersonOnly { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	GUID UnlockAssetGuid { get; set; }
}
