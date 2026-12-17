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

/// <summary>AssetListEntry, in Havana.</summary>
public interface IAssetListEntry : IDataContainer
{
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> Asset { get; set; }
	/// <summary>In Havana.</summary>
	uint NameHash { get; set; }
	/// <summary>In Havana.</summary>
	List<uint> Outputs { get; set; }
}
