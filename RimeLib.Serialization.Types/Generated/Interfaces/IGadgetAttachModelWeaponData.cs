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

/// <summary>GadgetAttachModelWeaponData, in Havana.</summary>
public interface IGadgetAttachModelWeaponData : IMeleeWeaponData
{
	/// <summary>In Havana.</summary>
	bool AllowSelectionInProne { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> ModelBlueprint { get; set; }
	/// <summary>In Havana.</summary>
	bool SpawnOnRestrainTarget { get; set; }
}
