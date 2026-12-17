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

/// <summary>BlazeInventoryAsset, in Havana.</summary>
public interface IBlazeInventoryAsset : IInventoryAsset
{
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> TalliedConsumables { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> TemporalConsumables { get; set; }
}
