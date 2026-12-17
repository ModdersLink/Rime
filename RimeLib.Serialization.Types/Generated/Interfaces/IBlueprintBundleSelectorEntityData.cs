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

/// <summary>BlueprintBundleSelectorEntityData, in Venice.</summary>
public interface IBlueprintBundleSelectorEntityData : IGameEntityData
{
	/// <summary>In Venice.</summary>
	CtrRef<ISpawnEntitySelector> BlueprintSelector { get; set; }
}
