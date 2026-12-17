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

/// <summary>WarrantData, in Havana.</summary>
public interface IWarrantData : IDataContainerPolicyAsset
{
	/// <summary>In Havana.</summary>
	int Episode { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> StatsCategory { get; set; }
	/// <summary>In Havana.</summary>
	string UpdatedTextureId { get; set; }
	/// <summary>In Havana.</summary>
	string WarrantName { get; set; }
	/// <summary>In Havana.</summary>
	string WarrantTextureId { get; set; }
}
