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

/// <summary>CustomizeCharacterData, in Havana, Venice, Warsaw.</summary>
public interface ICustomizeCharacterData : IAsset
{
	bool ClearVisualState { get; set; }
	float OverrideCriticalHealthThreshold { get; set; }
	float OverrideMaxHealth { get; set; }
	/// <summary>In Havana.</summary>
	bool RememberVisualState { get; set; }
	bool RestoreToOriginalVisualState { get; set; }
	RefArray<IUnlockAssetBase> Unlocks { get; set; }
	List<ICustomizeVisual> VisualGroups { get; set; }
}
