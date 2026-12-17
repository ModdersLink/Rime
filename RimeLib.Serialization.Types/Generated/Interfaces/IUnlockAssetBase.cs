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

/// <summary>UnlockAssetBase, in Havana, Venice, Warsaw.</summary>
public interface IUnlockAssetBase : IAsset
{
	bool AutoAvailable { get; set; }
	UnlockAvailability AvailableForPlayer { get; set; }
	/// <summary>In Warsaw.</summary>
	bool BypassLicenseCheckAllUnlocked { get; set; }
	string DebugUnlockId { get; set; }
	/// <summary>In Havana.</summary>
	uint ExclusionCategoryHash { get; set; }
	bool HiddenInProgression { get; set; }
	uint Identifier { get; set; }
	/// <summary>In Warsaw.</summary>
	bool IgnoreAllUnlocked { get; set; }
	/// <summary>In Havana.</summary>
	MoralityType Morality { get; set; }
	CtrRef<IUnlockAssetBase> NextLevelUnlockAsset { get; set; }
	/// <summary>In Warsaw.</summary>
	string PersistentStorageCode { get; set; }
	/// <summary>In Havana.</summary>
	uint SPSubCategoryIdentifier { get; set; }
	/// <summary>In Havana.</summary>
	uint SubCategoryIdentifier { get; set; }
	uint UnlockScore { get; set; }
	CtrRef<IUnlockUserDataBase> UnlockUserData { get; set; }
}
