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

/// <summary>TalliedConsumableGroup, in Havana.</summary>
public interface ITalliedConsumableGroup : IConsumableGroupAsset
{
	/// <summary>In Havana.</summary>
	RefArray<IDataContainer> TalliedConsumables { get; set; }
}
