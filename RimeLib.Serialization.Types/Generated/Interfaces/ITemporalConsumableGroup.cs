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

/// <summary>TemporalConsumableGroup, in Havana.</summary>
public interface ITemporalConsumableGroup : IConsumableGroupAsset
{
	/// <summary>In Havana.</summary>
	RefArray<IDataContainer> TemporalConsumables { get; set; }
}
